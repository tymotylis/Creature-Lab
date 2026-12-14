using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEditor;
using static CreatureSerializer;
using SharpNeat.Genomes.Neat;
using TMPro;

public class AgentListController : MonoBehaviour
{
    public int Slots = 3;
    public Camera MainCamera;
    public float Multiplier;
    public RectTransform ScalePanel;
    public RectTransform canvas;
    public Transform ModelHolder;
    public TMP_Text WalkingSpeed;
    public TMP_Text JumpingHeight;
    public Button[] SlotInditicators;
    public GameObject Cage;
    public MoneyIndicator MoneyIndicator;
    public GameObject LoadingBarrier;

    //public Button NextButton;
    //public Button PrevButton;

    public bool Initialized { get { return initialized; } }
    public bool HasWalking { get { return agentDatas[currentSlot] != null && walkingRecords[currentSlot] != null; } }
    public bool HasJumping { get { return agentDatas[currentSlot] != null && jumpingRecords[currentSlot] != null; } }

    public bool HasCreature { get { return agentDatas[currentSlot] != null; } }

    private CreatureData[] agentDatas;
    private RecordedMovement[] walkingRecords;
    private RecordedMovement[] jumpingRecords;
    private int currentSlot = 0;
    private const int freeSlotLimit = 1;
    private bool initialized;

    private void Awake()
    {
        LoadingBarrier.SetActive(true);
    }

    void Initialize()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;

        Time.timeScale = 1;

        //save data from the training session
        if (TrainingData.ToSave)
        {
            if (TrainingData.TrainingType == TrainingType.Walking)
            {
                GameSaveLoader.CurrentSave.Creatures[TrainingData.SaveSlot].WalkingBest = TrainingData.BestStep;
                NeatGenomeCompressed[] compressedGenome = new NeatGenomeCompressed[TrainingData.SavedGenome.Count]; 
                for (int i = 0; i < TrainingData.SavedGenome.Count; i++)
                {
                    compressedGenome[i] = new NeatGenomeCompressed(TrainingData.SavedGenome[i]);
                }

                EvolutionData walkingData = new EvolutionData(TrainingData.GenomeFactory, compressedGenome, TrainingData.Stats);
                GameSaveLoader.SaveEvoData(walkingData, false, TrainingData.SaveSlot);
            }
            else if (TrainingData.TrainingType == TrainingType.Jumping)
            {
                GameSaveLoader.CurrentSave.Creatures[TrainingData.SaveSlot].JumpingBest = TrainingData.BestStep;

                NeatGenomeCompressed[] compressedGenome = new NeatGenomeCompressed[TrainingData.SavedGenome.Count];
                for (int i = 0; i < TrainingData.SavedGenome.Count; i++)
                {
                    compressedGenome[i] = new NeatGenomeCompressed(TrainingData.SavedGenome[i]);
                }

                EvolutionData walkingData = new EvolutionData(TrainingData.GenomeFactory, compressedGenome, TrainingData.Stats);
                GameSaveLoader.SaveEvoData(walkingData, true, TrainingData.SaveSlot);
            }

            currentSlot = TrainingData.SaveSlot;

            GameSaveLoader.CommitGameSave();
            TrainingData.ToSave = false;
        }
        else if (CharacterEditorData.SaveSlot != -1)
        {
            currentSlot = CharacterEditorData.SaveSlot;
            CharacterEditorData.SaveSlot = -1;
        }
        else
        {
            currentSlot = TrainingData.SaveSlot;
        }

        //load data for the menu
        agentDatas = new CreatureData[Slots];
        walkingRecords = new RecordedMovement[Slots];
        jumpingRecords = new RecordedMovement[Slots];

        for (int i = 0; i < Slots; i++)
        {
            agentDatas[i] = GameSaveLoader.CurrentSave.Creatures[i].UsableCreature;
            walkingRecords[i] = GameSaveLoader.CurrentSave.Creatures[i].WalkingBest;
            jumpingRecords[i] = GameSaveLoader.CurrentSave.Creatures[i].JumpingBest;
        }

        ListUpdate();
    }

    void Update()
    {
        if (!initialized)
        {
            if (GameSaveLoader.Manager.InitializationComplete)
            {
                Initialize();
                initialized = true;
                LoadingBarrier.SetActive(false);
            }
            else
            {
                return;
            }
        }

        MainCamera.orthographicSize = Multiplier / (ScalePanel.rect.height / canvas.rect.height);

        if (Cage != null && GameSaveLoader.BoughtPremium)
        {
            Destroy(Cage);
        }
    }

    public void TrainWalking()
    {
        CreatureData prefab = agentDatas[currentSlot];

        if (prefab == null)
        {
            GameSaveLoader.Pinger.Ping("No creature built!");
            return;
        }

        TrainingData.ToSave = false;
        TrainingData.SaveSlot = currentSlot;
        TrainingData.TrainingType = TrainingType.Walking;
        TrainingData.BestStep = GameSaveLoader.CurrentSave.Creatures[currentSlot].WalkingBest;

        EvolutionData walkingData = GameSaveLoader.LoadEvoData(false, TrainingData.SaveSlot);
        TrainingData.Stats = walkingData.Stats;
        TrainingData.GenomeFactory = walkingData.Factory;
        NeatGenomeCompressed[] compressedGenome = walkingData.PopCompressed;

        IList<NeatGenome> decompressedGenome = null;
        if (compressedGenome != null)
        {
            decompressedGenome = new List<NeatGenome>();
            foreach (var gene in compressedGenome) decompressedGenome.Add(new NeatGenome(gene, TrainingData.GenomeFactory));
        }
        TrainingData.SavedGenome = decompressedGenome;

       // Debug.Log(Time.realtimeSinceStartup - time + " for genome load");
       // time = Time.realtimeSinceStartup;

        TrainingData.EndPose = null;
        TrainingData.CreatureData = prefab;

        SceneManager.LoadScene(1, LoadSceneMode.Single);
    }

    public void TrainJumping()
    {
        CreatureData prefab = agentDatas[currentSlot];

        if (prefab == null)
        {
            GameSaveLoader.Pinger.Ping("No character built");
            return;
        }

        TrainingData.ToSave = false;
        TrainingData.SaveSlot = currentSlot;
        TrainingData.TrainingType = TrainingType.Jumping;
        TrainingData.BestStep = GameSaveLoader.CurrentSave.Creatures[currentSlot].JumpingBest;
        EvolutionData jumpingData = GameSaveLoader.LoadEvoData(true, TrainingData.SaveSlot);
        TrainingData.Stats = jumpingData.Stats;
        TrainingData.GenomeFactory = jumpingData.Factory;
        NeatGenomeCompressed[] compressedGenome = jumpingData.PopCompressed;

        IList<NeatGenome> decompressedGenome = null;
        if (compressedGenome != null)
        {
            decompressedGenome = new List<NeatGenome>();
            foreach (var gene in compressedGenome) decompressedGenome.Add(new NeatGenome(gene, TrainingData.GenomeFactory));
        }
        TrainingData.SavedGenome = decompressedGenome;

        TrainingData.EndPose = null;
        TrainingData.CreatureData = prefab;

        SceneManager.LoadScene(1, LoadSceneMode.Single);
    }

    public void EditCharacter()
    {
        CharacterEditorData.SaveSlot = currentSlot;
        SceneManager.LoadScene(3, LoadSceneMode.Single);
    }

    public void GoToPlayground()
    {
        if (agentDatas[currentSlot] != null && walkingRecords[currentSlot] != null)
        {
            SceneManager.LoadScene(2, LoadSceneMode.Single);
        }
        else
        {
            Debug.Log("Cant");
        }
    }

    public void ChangeElem(int slot)
    {
        if (slot >= freeSlotLimit && !GameSaveLoader.BoughtPremium)
        {
            MoneyIndicator.RemindOfOffer();
        }
        else
        {
            currentSlot = slot;
            ListUpdate();
        }
    }

    /*public void PrevElem()
    {
        if (currentSlot > 0)
        {
            currentSlot--;
            ListUpdate();
        }
    }

    public void NextElem()
    {
        if (currentSlot < Slots - 1)
        {
            currentSlot++;
            ListUpdate();
        }
    }*/

    private void ListUpdate()
    {
        //slot control
        currentSlot = Mathf.Clamp(currentSlot, 0, Slots - 1);
        TrainingData.SaveSlot = currentSlot;

        //NextButton.interactable = currentSlot != Slots - 1;
        //PrevButton.interactable = currentSlot != 0;
        //SlotNum.text = string.Format("Slot #{0}", currentSlot);

        //prefab showcase
        CreatureData data = agentDatas[currentSlot];

        bool empty = (data == null);


        int children = ModelHolder.childCount;
        for (int i = 0; i < children; i++)
        {
            Destroy(ModelHolder.GetChild(0).gameObject);
        }

        if (!empty)
        {
            GameObject instance = new GameObject("instance");
            CreatureSerializer.UnpackData(data, instance.transform, false);
            instance.transform.parent = ModelHolder;
            AgentController agent = instance.GetComponent<AgentController>();
            agent.CurState = AgentController.AIState.AnimationControlled;
            agent.Show(cameraLog: false);
            agent.MainRigidBody.bodyType = RigidbodyType2D.Static;

            foreach (var rb in agent.GetComponentsInChildren<Rigidbody2D>()) rb.bodyType = RigidbodyType2D.Static;
            instance.transform.position = -agent.StartBounds.center;

            foreach (var draggable in instance.GetComponentsInChildren<DraggablePart>())
                draggable.enabled = false;
            //controller.Show();
            //controller.HoldInPlace();
        }

        //current evolution info
        WalkingSpeed.text = walkingRecords[currentSlot] == null ? "not learned" : (Mathf.Round(walkingRecords[currentSlot].AverageSpeed * 10) / 10).ToString() + " m/s";
        JumpingHeight.text = jumpingRecords[currentSlot] == null ? "not learned" : (Mathf.Round(jumpingRecords[currentSlot].MaxOffTheGround.Item2 * 10) / 10).ToString() + " m";
        //BackwardSpeed.text = backwardSteps[currentSlot] == null ? "not learned" : (-Mathf.Round(backwardSteps[currentSlot].AverageSpeed * 100) / 100).ToString() + " m/s";

        //highlight slot
        foreach (var but in SlotInditicators) but.interactable = true;
        if (currentSlot < SlotInditicators.Length) SlotInditicators[currentSlot].interactable = !true;
    }
}
