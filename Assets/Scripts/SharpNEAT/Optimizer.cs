using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using SharpNeat.Phenomes;
using System.Collections.Generic;
using SharpNeat.EvolutionAlgorithms;
using SharpNeat.Genomes.Neat;
using System;
using System.Xml;
using System.IO;
using System.Linq;
using UnityEngine.SceneManagement;
using SharpNeat.Domains;
using static CreatureSerializer;
using TMPro;

public class Optimizer : MonoBehaviour {

    public int Trials = 1;
    public int StoppingFitness = 100;
    //const int NUM_INPUTS = 5;
    //const int NUM_OUTPUTS = 2;
    bool EARunning;
    public TMP_Text speedText;
    public TMP_Text fpsText;
    //public TMP_Text mutationRate, stepTime;
    public CameraController CameraController;
    public GameObject[] ProhibitedOnKilling;

    [HideInInspector]
    public int RunningDudes = 0;
    public float TopSpeed { get { return bestStep != null ? bestStep.AverageSpeed : 0; } }

    SimpleExperiment experiment;
    static NeatEvolutionAlgorithm<NeatGenome> _ea;

    public bool QueueEmpty { get; set; }

    Dictionary<IBlackBox, AgentController> ControllerMap = new Dictionary<IBlackBox, AgentController>();
    //HashSet<AgentController> InvisibleFuckers = new HashSet<AgentController>();
    private DateTime startTime;
    private float timeLeft;
    private float accum;
    private int frames;
    private float updateInterval = 1;

    private uint Generation;
    private double Fitness;
    //private StreamWriter statsLog;

    private CreatureData agentData;

    private int failedAgents;
    private int succeededAgents;
    private int semiSucceededAgents;

    //private int currentlyVisibleAgents = 0;

    private bool updTimeScale = true;

    private double[] desiredEndPose;

    private RecordedMovement bestStep;
    private float bestStepScore = -1;
    private int bestStepSpecie = -1;
    private TrainingType trainingType;

    private int visibleAgents;

    private Dictionary<int, float> _topFitnesses = new Dictionary<int, float>();
    private Dictionary<int, (float, RecordedMovement)> topFitnesses = new Dictionary<int, (float, RecordedMovement)>();
    private RecordedAgentController mainRec;
    private AgentController mainAgent;
    private ResourcePackage resources;
    private int fpsLog = 0;
    private float sceneStartTime;
    private int simulationsDone = 0;
    private TrainingStats stats;
    private (float, bool) awaitedKilling;

    // Use this for initialization
    void Start () 
    {
        awaitedKilling.Item1 = -1;

        sceneStartTime = Time.realtimeSinceStartup;

        //champFileSavePath = Application.persistentDataPath + string.Format("/{0}.champ.xml", "car");
        //popFileSavePath = Application.persistentDataPath + string.Format("/{0}.pop.xml", "car");       

        //print(champFileSavePath);


        StartEA();

        
    }

    // Update is called once per frame
    void Update()
    {

        int curTime = Mathf.RoundToInt(Time.realtimeSinceStartup - sceneStartTime);

        //_ea.Statistics
        fpsText.text = string.Format("FPS:{0} Time:{1} Gen:{2}\nSimulations done:{3}", fpsLog, Mathf.RoundToInt(stats.TotalTime + curTime), stats.Generation + _ea.Statistics._generation , stats.Simulations + simulationsDone);


        //debug data
        timeLeft -= Time.deltaTime;
        accum += Time.deltaTime;//accum += Time.timeScale / Time.deltaTime;
        ++frames;
        //scaleText.text = "x" + Time.timeScale;

        if (timeLeft <= 0.0)
        {
            var fps = frames / accum;//var fps = accum / frames;

            fpsLog = Mathf.RoundToInt(fps);

            timeLeft = updateInterval;
            accum = 0.0f;
            frames = 0;
            //   print("FPS: " + fps);

            if (updTimeScale && EARunning)
            {
                if (QueueEmpty)
                {
                    if (fps < PhysicsConfig.FPSFloor && Time.timeScale > 1)
                    {
                        Time.timeScale--;
                        //print("Lowering time scale to " + Time.timeScale);
                    }
                    if (fps > PhysicsConfig.FPSCeil && Time.timeScale < 100)
                    {
                        Time.timeScale++;
                    }
                }
            }
        }

        //launch previews
        if (bestStep != null)
        {
            if (mainRec.Finished)
            {
                mainRec.StartAStep(bestStep, false, false);

                if (trainingType == TrainingType.Walking)
                {
                    speedText.text = Mathf.Round(bestStep.AverageSpeed * 100) / 100 + "m/s";
                    GameSaveLoader.Manager.TopSpeed = bestStep.AverageSpeed;
                }
                else if (trainingType == TrainingType.Jumping)
                {
                    speedText.text = Mathf.Round(bestStep.MaxOffTheGround.Item2 * 100) / 100 + "m";
                    GameSaveLoader.Manager.TopJumpHeight = bestStep.MaxOffTheGround.Item2;
                }

                foreach (var elem in topFitnesses)
                {
                    if (!_topFitnesses.ContainsKey(elem.Key) || _topFitnesses[elem.Key] < elem.Value.Item1)
                    {
                        float x = bestStep == null ? 0 : mainAgent.Body.position.x;
                        StartCoroutine(ShowcaseAStep(elem.Value.Item2, x, elem.Value.Item1 > 10 ? 3 : 1));
                        _topFitnesses[elem.Key] = elem.Value.Item1;
                    }
                }
            }
        }
        else
        {
            foreach (var elem in topFitnesses)
            {
                if (!_topFitnesses.ContainsKey(elem.Key) || _topFitnesses[elem.Key] < elem.Value.Item1)
                {
                    float x = bestStep == null ? 0 : mainAgent.Body.position.x;
                    StartCoroutine(ShowcaseAStep(elem.Value.Item2, x, elem.Value.Item1 > 10 ? 3 : 1));
                    _topFitnesses[elem.Key] = elem.Value.Item1;
                }
            }
        }

        
    }
    
    private void StartEA() //endpose is only applicable if forward = false 
    {
        trainingType = TrainingData.TrainingType;
        agentData = TrainingData.CreatureData;

        GameObject obj = new GameObject("player");
        resources = GetResources(agentData);
        UnpackData(agentData, obj.transform, false, resources);
        mainAgent = obj.GetComponent<AgentController>();
        mainRec = obj.GetComponent<RecordedAgentController>();

        mainAgent.CameraController = CameraController;
        mainAgent.CurState = AgentController.AIState.AnimationControlled;

        mainRec.GroundAtZero = -3.5f;
        mainRec.Incline = 0;
        mainRec.NormalizedSpeed = true;

        speedText.text = "";

        Utility.DebugLog = true;

        //input params
        experiment = new SimpleExperiment();
        XmlDocument xmlConfig = new XmlDocument();
        TextAsset textAsset = (TextAsset)Resources.Load("experiment.config");
        xmlConfig.LoadXml(textAsset.text);
        experiment.SetOptimizer(this);

        visibleAgents = (int)XmlUtils.TryGetValueAsInt(xmlConfig.DocumentElement, "VisibleAgents");

        //evolution successs log
        //statsLog = new StreamWriter("Assets/stats.txt", false);
        //statsLog.WriteLine(System.DateTime.Now);
        //statsLog.WriteLine("generation time_elapsed fitness");
        //statsLog.Close();

        //initialize the experiment
        GameObject tempPlayer = new GameObject("player");
        UnpackData(agentData, tempPlayer.transform, false, resources);
        AgentController agent = tempPlayer.GetComponent<AgentController>();

        if (trainingType == TrainingType.Walking)
        {
            experiment.Initialize("Walking", xmlConfig.DocumentElement, agent.GetOutputCount() + 1, agent.GetInputCount(), agent.GetStaticInputCount() + 1);
        }
        else if (trainingType == TrainingType.Jumping)
        {
            experiment.Initialize("Jumping", xmlConfig.DocumentElement, agent.GetOutputCount() + 1, agent.GetInputCount(), agent.GetStaticInputCount() + 1);

        }

        /*else if (trainingType == TrainingType.BackwardWalk)
        {
            experiment.Initialize("Car Experiment", xmlConfig.DocumentElement, agent.GetOutputCount() + 1, agent.GetInputCount(), 1);
            desiredEndPose = TrainingData.EndPose;
        }*/

        if (TrainingData.BestStep != null && TrainingData.BestStep.Duration != 0)
        {
            bestStep = TrainingData.BestStep;
            stats = TrainingData.Stats;

            bestStepScore = bestStep.AverageSpeed + 10;

            mainRec.Initialize(bestStep);
            mainAgent.Show();
        }

        _ea = experiment.CreateEvolutionAlgorithm(TrainingData.SavedGenome);
        startTime = DateTime.Now;

        _ea.UpdateEvent += new EventHandler(ea_UpdateEvent);
        _ea.PausedEvent += new EventHandler(ea_PauseEvent);

        _ea.StartContinue(TrainingData.SavedGenome != null);
        EARunning = true;
    }

    void ea_UpdateEvent(object sender, EventArgs e)
    {
        //preform the killing
        if (awaitedKilling.Item1 != -1)
        {
            Kill(awaitedKilling.Item1, awaitedKilling.Item2);
            awaitedKilling.Item1 = -1;
            foreach (var obj in ProhibitedOnKilling) obj.SetActive(true);
        }


        if (succeededAgents != 0 || failedAgents != 0)
        {
            float successRate = (float)100.0f * succeededAgents / (succeededAgents + failedAgents + semiSucceededAgents);
            float progressRate = (float)100.0f * (succeededAgents + semiSucceededAgents) / (succeededAgents + failedAgents + semiSucceededAgents);

            Utility.Log(string.Format("Gen={0:N0} TopSpeed={1:N4}m/s SuccessRate={2:N0}% ProgressRate={3:N0}%",
                _ea.CurrentGeneration, _ea.Statistics._maxFitness > 10 ? _ea.Statistics._maxFitness - 10 : 0, successRate, progressRate));
        }
        
        /*if (_ea.CurrentGeneration != 1 || _ea.Statistics._maxFitness != 0)
        {
            statsLog = new StreamWriter("Assets/stats.txt", true);
            statsLog.WriteLine(_ea.CurrentGeneration + " " + System.Math.Round(Time.realtimeSinceStartup, 2) + " " + System.Math.Round(_ea.Statistics._maxFitness, 2));
            statsLog.Close();
        }*/

        //
        succeededAgents = 0;
        failedAgents = 0;
        semiSucceededAgents = 0;

        Fitness = _ea.Statistics._maxFitness;
        Generation = _ea.CurrentGeneration;
      

        
    //    Utility.Log(string.Format("Moving average: {0}, N: {1}", _ea.Statistics._bestFitnessMA.Mean, _ea.Statistics._bestFitnessMA.Length));

    
    }

    void ea_PauseEvent(object sender, EventArgs e)
    {
        Debug.LogError("WTF");
        return;

        Time.timeScale = 1;
        Utility.Log("Done ea'ing (and neat'ing)");

        /*XmlWriterSettings _xwSettings = new XmlWriterSettings();
        _xwSettings.Indent = true;
        // Save genomes to xml file.        
        DirectoryInfo dirInf = new DirectoryInfo(Application.persistentDataPath);
        if (!dirInf.Exists)
        {
            Debug.Log("Creating subdirectory");
            dirInf.Create();
        }*/
        /*using (XmlWriter xw = XmlWriter.Create(popFileSavePath, _xwSettings))
        {
            experiment.SavePopulation(xw, _ea.GenomeList);
        }*/
        // Also save the best genome

        /*using (XmlWriter xw = XmlWriter.Create(champFileSavePath, _xwSettings))
        {
            experiment.SavePopulation(xw, new NeatGenome[] { _ea.CurrentChampGenome });
        }*/

        //_ea.GenomeList
        //RecordedStep forwardStep;

        //new NeatGenome[] { _ea.CurrentChampGenome }


        DateTime endTime = DateTime.Now;
        Utility.Log("Total time elapsed: " + (endTime - startTime));

        //System.IO.StreamReader stream = new System.IO.StreamReader(popFileSavePath);
        EARunning = false;

        //end actions
        TrainingData.SavedGenome = _ea.GenomeList; //skim that
        TrainingData.BestStep = bestStep;
        ((NeatGenomeFactory)_ea.GenomeFactory).ClearBuffer();
        TrainingData.GenomeFactory = (NeatGenomeFactory)_ea.GenomeFactory;
        TrainingData.ToSave = true;

        SceneManager.LoadScene(0, LoadSceneMode.Single);
    }

    public void ChangeMutationRates(float val)
    {
        val = Mathf.Clamp(val, 1, 10);
        //mutationRate.text = "(x" + (Mathf.Round(val * 10) / 10) + ")";
        PhysicsConfig.SigmaMultiplier = val;
    }

    public void ChangeMovementTime(float val)
    {
        val = Mathf.Clamp(val, 1, 10);
        //stepTime.text = "(x" + (Mathf.Round(val * 10) / 10) + ")";
        PhysicsConfig.MaxWalkTime = val;
        PhysicsConfig.MaxStabilizationTime = 5 * val;
    }

    public void KillAll()
    {
        TrainingData.SavedGenome = null; //skim that
        TrainingData.GenomeFactory = null;
        TrainingData.BestStep = null;
        stats = new TrainingStats();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
    }

    public void KillBottom(float percent)
    {
        awaitedKilling = (percent, false);
        foreach (var obj in ProhibitedOnKilling) obj.SetActive(false);
    }

    public void KillTop(float percent)
    {
        awaitedKilling = (1 - percent, true);
        foreach (var obj in ProhibitedOnKilling) obj.SetActive(false);
    }

    public void Kill(float proportion, bool aboveProportion)
    {
        List<NeatGenome> fitnesses = new List<NeatGenome>();
        foreach (var gen in _ea.GenomeList) fitnesses.Add(gen);
        fitnesses = fitnesses.OrderBy(o => o.EvaluationInfo.Fitness).ToList();

        int ind = Mathf.Clamp(Mathf.RoundToInt(fitnesses.Count * proportion), 0, fitnesses.Count - 1);

        if (aboveProportion) ind = Mathf.Max(ind, _ea.SpecieList.Count);
        else ind = Mathf.Min(ind, _ea.GenomeList.Count - _ea.SpecieList.Count);


        int i = 0;
        foreach (var elem in fitnesses)
        {
            if (aboveProportion && i >= ind) _ea.GenomeList.Remove(elem);
            else if (!aboveProportion && i < ind) _ea.GenomeList.Remove(elem);

            i++;
        }

        mainRec.Halt();
        bestStep = null;
        bestStepScore = 0;
        _topFitnesses.Clear();
        topFitnesses.Clear();
        /*keepGoingAfterPause = true;
        killProportion = 1 - proportion;
        killAbove = true;
        _ea.Stop();*/
    }

    public void StopEA()
    {
        DateTime endTime = DateTime.Now;
        Utility.Log("Total time elapsed: " + (endTime - startTime));

        EARunning = false;

        //end actions
        TrainingData.SavedGenome = _ea.GenomeList;
        TrainingData.BestStep = bestStep;

        var stats = TrainingData.Stats;
        stats.TotalTime += Time.realtimeSinceStartup - sceneStartTime;
        stats.Generation += (int)_ea.Statistics._generation;
        stats.Simulations += simulationsDone;
        TrainingData.Stats = stats;

        ((NeatGenomeFactory)_ea.GenomeFactory).ClearBuffer();
        TrainingData.GenomeFactory = (NeatGenomeFactory)_ea.GenomeFactory;
        TrainingData.ToSave = true;

        SceneManager.LoadScene(0, LoadSceneMode.Single);
        /*if (_ea != null && _ea.RunState == SharpNeat.Core.RunState.Running)
        {
            _ea.Stop();
        }*/
    }

    public AgentController Evaluate(IBlackBox box)
    {
        Time.timeScale = 1;
        GameObject obj = new GameObject("player");
        UnpackData(agentData, obj.transform, false, resources);
        AgentController controller = obj.GetComponent<AgentController>();
        obj.transform.position = new Vector3(-controller.StartBounds.center.x, -controller.StartBounds.min.y - 2.5f, 0);

        ControllerMap.Add(box, controller);

        controller.CameraController = CameraController;
        controller.TrainingType = trainingType;

        /*if (trainingType == TrainingType.BackwardWalk)
        {
            controller.GoingBackwards = true;
            controller.PoseStatics = desiredEndPose;
        }
        else
        {
            controller.GoingBackwards = false;
        }*/

        controller.Activate(box);


        /*if (currentlyVisibleAgents < visibleAgents)
        {
            currentlyVisibleAgents++;
            //controller.Show();
        }
        else
        {
            InvisibleFuckers.Add(controller);
        }*/

        return controller;
    }

    public void StopEvaluation(IBlackBox box)
    {
        UnitController ct = ControllerMap[box];


        /*if (InvisibleFuckers.Contains((AgentController)ct))
        {
            InvisibleFuckers.Remove((AgentController)ct);
        }
        else
        {
            currentlyVisibleAgents--;

            if (InvisibleFuckers.Count != 0)
            {
                AgentController next = InvisibleFuckers.First();
                //next.Show();
                InvisibleFuckers.Remove(next);
                currentlyVisibleAgents++;
            }
        }*/

        simulationsDone++;

        Destroy(ct.gameObject);
    }

    public float GetFitness(IBlackBox box, int specieID, float complexity)
    {
        if (ControllerMap.ContainsKey(box))
        {
            float fitness = ControllerMap[box].GetFitness();

            //run if good
            if (topFitnesses.ContainsKey(specieID))
            {
                if (topFitnesses[specieID].Item1 < fitness)
                {
                    topFitnesses[specieID] = (fitness, ControllerMap[box].MyStep);

                    //float x = bestStep == null ? 0 : mainAgent.Body.position.x;
                    //StartCoroutine(ShowcaseAStep(ControllerMap[box].MyStep, specieID, x, fitness > 10 ? 3 : 1));
                    
                }
            }
            else
            {
                if (fitness > 0)
                {
                    topFitnesses[specieID] = (fitness, ControllerMap[box].MyStep);

                    //float x = bestStep == null ? 0 : mainAgent.Body.position.x;
                   // StartCoroutine(ShowcaseAStep(ControllerMap[box].MyStep, specieID, x, fitness > 10 ? 3 : 1));
                }
            }

            //
            if (fitness > 10) succeededAgents++;
            else if (fitness > 0) semiSucceededAgents++;
            else failedAgents++;

            if (fitness > bestStepScore && fitness > 10)
            {
                if (bestStep == null)
                {
                    mainRec.Initialize(ControllerMap[box].MyStep);
                    mainAgent.Show();
                }

                bestStepScore = fitness;
                bestStep = ControllerMap[box].MyStep;
                //brainComplexity = complexity;
                bestStepSpecie = specieID;

            }

            return fitness;
        }
        return 0;
    }

    private IEnumerator ShowcaseAStep(RecordedMovement step, float x, int steps = 1, GameObject obj = null)
    {
        if (obj == null)
        {
            obj = new GameObject("player");
            UnpackData(agentData, obj.transform, false, resources);
        }
        AgentController agentController = obj.GetComponent<AgentController>();
        RecordedAgentController recAgent = obj.GetComponent<RecordedAgentController>();

        agentController.CameraController = CameraController;
        agentController.CurState = AgentController.AIState.AnimationControlled;

        recAgent.GroundAtZero = -3.5f;
        recAgent.Incline = 0;
        recAgent.NormalizedSpeed = true;

        recAgent.Initialize(step, x);
        agentController.Show(0.5f, true);

        for (int i = 0; i < steps; i++)
        {
            recAgent.StartAStep(step, false, false);
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            yield return new WaitUntil(() => recAgent.Finished);
        }

        Destroy(obj);
    }
}
