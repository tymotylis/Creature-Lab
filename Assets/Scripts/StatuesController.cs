using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Linq;
using static CreatureSerializer;

public class StatuesController : MonoBehaviour
{
    //public Text FpsText;
   // public Text ScaleText;
    public CameraController CameraController;
    public GameObject EndObject;
    public Collectible StartObject;
    public GameObject RedLight;
    public GameObject YellowLight;
    public GameObject GreenLight;
    public GameObject LeftButton;
    public GameObject RightButton;
    public DeathTimer DeathTimer;
    public IngameMenu IngameMenu;


    private float timeLeft;
    private float accum;
    private int frames;
    private RecordedAgentController recAgent;
    private AgentController agentController;
    private RecordedMovement forwardStep;
    private bool goingForward;
    private int level = 1;
    private float nextLightSwitch;
    private int lightState;
    private StatuesLevelData levelData;

    private const float updateInterval = 1;

    void Start()
    {

        //generate the player
        int slot = TrainingData.SaveSlot;
        levelData = (StatuesLevelData)LevelDataHolder.LevelData;
        levelData.ResetGenerator();

        CreatureData data = GameSaveLoader.CurrentSave.Creatures[slot].UsableCreature;
        forwardStep = GameSaveLoader.CurrentSave.Creatures[slot].WalkingBest;

        GameObject obj = new GameObject("player");
        UnpackData(data, obj.transform, false);
        agentController = obj.GetComponent<AgentController>();
        recAgent = obj.GetComponent<RecordedAgentController>();

        agentController.CameraController = CameraController;
        agentController.CurState = AgentController.AIState.AnimationControlled;
        agentController.Show();

        recAgent.GroundAtZero = 0;
        recAgent.Incline = 0;

        EndObject.transform.position = new Vector3(levelData.Distance, EndObject.transform.position.y);

        level = 0;
        GoForward(true);
    }

    void Update()
    {
        //debug data
        timeLeft -= Time.deltaTime;
        accum += Time.deltaTime;//accum += Time.timeScale / Time.deltaTime;
        ++frames;
        //ScaleText.text = "x" + Time.timeScale;

        if (timeLeft <= 0.0)
        {
            var fps = frames / accum;//var fps = accum / frames;

            //FpsText.text = Mathf.RoundToInt(fps).ToString();

            timeLeft = updateInterval;
            accum = 0.0f;
            frames = 0;
        }

        //player movement
        bool moving = Input.GetMouseButton(0);

        if (recAgent.Finished && moving)
        {
            recAgent.StartAStep(forwardStep, !goingForward, false);
        }
        else if (!recAgent.Finished && !moving)
        {
            recAgent.Halt();
        }

        //traffic light
        if (Time.time >= nextLightSwitch)
        {
            int light;
            if (lightState == 2) //green to yellow
            {
                nextLightSwitch = Time.time + levelData.YellowTime;
                light = 1;
            }
            else if (lightState == 1) //yellow to red
            {
                nextLightSwitch = Time.time + levelData.Random(levelData.RedTimeRange);
                light = 0;
            }
            else// if (lightState == 0) //red to green
            {
                ResetLights();
                light = 2;
            }

            UpdateLights(light);
        }

        //restart if it's red
        if (lightState == 0 && moving)
        {
            GoForward(false);
        }
    }

    public void Escaped()
    {
        if (goingForward) return;

        float maxTime = levelData.Time;
        float time = maxTime - Time.timeSinceLevelLoad;
        if (time < 0) time = 0;

        var reward = RewardScaler.TimeReward(time, maxTime, LevelDataHolder.Bundle);
        levelData.LevelWon(reward.Item1);
        string messege = string.Format("Level done in {0}s, Reward:", Mathf.RoundToInt(time));
        IngameMenu.Win(reward, messege);
    }

    public void GoBack()
    {
        if (!goingForward) return;

        StartObject.On = true;
        EndObject.SetActive(false);
        LeftButton.SetActive(true);
        RightButton.SetActive(false);

        goingForward = false;
    }

    public void GoForward(bool updateLevel)
    {
        if (goingForward && updateLevel) return;

        StartObject.On = false;
        EndObject.SetActive(true);
        LeftButton.SetActive(false);
        RightButton.SetActive(true);

        if (!updateLevel || level == 0) recAgent.Initialize(forwardStep);

        goingForward = true;

        if (updateLevel)
        {
            level++;
            DeathTimer.Set(levelData.Time, LevelDataHolder.Bundle);
        }
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0, LoadSceneMode.Single);
    }

    private void UpdateLights(int light) //0 - red; 1 - yellow; 2 - green
    {
        RedLight.SetActive(light == 0);
        YellowLight.SetActive(light == 1);
        GreenLight.SetActive(light == 2);

        lightState = light;
    }

    private void ResetLights()
    {
        nextLightSwitch = Time.time + levelData.Random(levelData.GreenTimeRange);
        UpdateLights(2);
    }
}
