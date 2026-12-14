using System.Collections;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using static CreatureSerializer;

public class CatchController : MonoBehaviour
{
    public float WalkExtent;
    public float SpawnExtent;
    public Range ItemSpawnHeight;
    public int StartDelay;

    public int ItemsHanging { get; set; }

    public Transform ItemParent;
    public GameObject ItemPrefab;
    public CameraController CameraController;
    public Collider2D GroundCollider;
    public PointInditicator Inditicator;
    public IngameMenu IngameMenu;
    public GameObject JumpController;
    public DeathTimer Timer;

    private float timeLeft;
    private float accum;
    private int frames;
    private RecordedMovement step;
    private RecordedMovement jump;
    private int horizontalInput = 0;
    private int verticalControlInput = 0;
    private float prevItemSpawn;
    private float _input;
    private AgentController agent;
    private RecordedAgentController recAgent;
    private CatchLevelData levelData;
    private int roundsLeft;
    private bool jumping;
    private bool triggeredWin = false;

    private const float updateInterval = 1;

    void Start()
    {
        levelData = (CatchLevelData)LevelDataHolder.LevelData;
        levelData.ResetGenerator();
        int slot = TrainingData.SaveSlot;

        Inditicator.ScoreToGet = levelData.FruitToCatch;
        roundsLeft = levelData.Rounds;

        CreatureData data = GameSaveLoader.CurrentSave.Creatures[slot].UsableCreature;
        step = GameSaveLoader.CurrentSave.Creatures[slot].WalkingBest;
        jump = GameSaveLoader.CurrentSave.Creatures[slot].JumpingBest;
        if (jump == null) JumpController.SetActive(false);

        //instantiate an agent just to check bounds
        GameObject obj = new GameObject("player");
        UnpackData(data, obj.transform, false);
        agent = obj.GetComponent<AgentController>();
        recAgent = obj.GetComponent<RecordedAgentController>();

        agent.CurState = AgentController.AIState.AnimationControlled;

        recAgent.Incline = 0;
        recAgent.GroundAtZero = -3.5f;
        recAgent.Initialize(step);

        agent.CameraController = CameraController;
        agent.Show();

        ReloadItems();
        Timer.Set(levelData.ItemFallTime.Max + 5, LevelDataHolder.Bundle);
    }

    private void Update()
    {
        //register fps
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

        //"XD; Ja kiedyœ chcia³em œrednik; Ale teraz nie; Bo; Chcê ju¿ koniec;" - The Mushroom 07/18/2022
        //player movement
        float input = horizontalInput;
        bool jumpInput = Input.GetButton("Jump");

        if (input == 0) input = horizontalInput;
        if (verticalControlInput == 1) jumpInput = true;

        if (jumping && recAgent.Finished) jumping = false;

        float disLeft = agent.MyBounds.min.x + WalkExtent;
        float disRight = WalkExtent - agent.MyBounds.max.x;

        if (!jumping)
        {
            if (jumpInput && jump != null)
            {
                bool wasWalking = _input >= -1 && _input <= 1;
                recAgent.StartAStep(jump, _input < 0, wasWalking);
                jumping = true;
                if (wasWalking) _input *= 2;
            }
            else
            {
                if (input == -1)
                {
                    if (recAgent.Finished)
                    {
                        recAgent.StartAStep(step, true, _input != input);
                        _input = -1;
                    }
                }
                else if (input == 1)
                {
                    if (recAgent.Finished)
                    {
                        recAgent.StartAStep(step, false, _input != input);
                        _input = 1;
                    }
                }

                if (input == 0 || _input != input)
                {
                    recAgent.Halt();
                }
            }
        }

        if (!triggeredWin)
        {
            if (Inditicator.Score >= Inditicator.ScoreToGet && !triggeredWin)
            {
                float maxTime = levelData.ItemFallTime.Max + 5;
                float time = maxTime - Time.timeSinceLevelLoad;
                if (time < 0) time = 0;

                var reward = RewardScaler.TimeReward(time, maxTime, LevelDataHolder.Bundle);
                levelData.LevelWon(reward.Item1);
                string messege = string.Format("Level done in {0}s, Reward:", Mathf.RoundToInt(time));
                IngameMenu.Win(reward, messege);

                triggeredWin = true;
            }
            else if (ItemsHanging == 0)
            {
                IngameMenu.Death();

                triggeredWin = true;
            }
        }
    }

    public void ChangeHorizontalInput(int change)
    {
        horizontalInput += change;
    }

    public void ChangeJumpInput(int change)
    {
        verticalControlInput += change;
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0, LoadSceneMode.Single);
    }

    public void CaughtGood()
    {
        Inditicator.ChangeScore(1);
    }

    public void GotHit()
    {
        Inditicator.ChangeScore(-1);
    }

    private void ReloadItems()
    {
        int goodItems = levelData.GoodItemsCount;
        for (int i = 0; i < goodItems; i++)
        {
            Vector3 pos = new Vector3(levelData.Random(-SpawnExtent, SpawnExtent), levelData.Random(ItemSpawnHeight.Min, ItemSpawnHeight.Max));
            FallingObjectController item = Instantiate(ItemPrefab, pos, Quaternion.identity, ItemParent).GetComponent<FallingObjectController>();
            item.Initialize(true, levelData.ItemFallSpeed, this, CameraController, agent.MainRigidBody, GroundCollider, levelData, Time.time + levelData.Random(levelData.ItemFallTime));
            ItemsHanging++;
        }

        int badItems = levelData.BadItemsCount;
        for (int i = 0; i < badItems; i++)
        {
            Vector3 pos = new Vector3(levelData.Random(-SpawnExtent, SpawnExtent), levelData.Random(ItemSpawnHeight.Min, ItemSpawnHeight.Max));
            FallingObjectController item = Instantiate(ItemPrefab, pos, Quaternion.identity, ItemParent).GetComponent<FallingObjectController>();
            item.Initialize(false, levelData.ItemFallSpeed, this, CameraController, agent.MainRigidBody, GroundCollider, levelData, Time.time + levelData.Random(levelData.ItemFallTime));
            ItemsHanging++;
        }
    }
}
