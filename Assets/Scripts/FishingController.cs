using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static CreatureSerializer;

public class FishingController : MonoBehaviour
{
    [System.Serializable]
    public class FishData
    {
        public Sprite Sprite;
        public Color Color;
        public float Speed;
        public float Size;
        public int Points;
        public Bounds Spawn;
    }

    public Vector2 WalkingExtents;
    public Vector2 BoatExtents;
    public FishData[] Fishes;
    public float RopePullSlack;
    public float RopePushSlack;
    public float RopeLength;
    public float RopeResizeSpeed;

    public PointInditicator Inditicator;
    public CameraController CameraController;
    public Transform Boat;
    public GameObject FishPrefab;
    public Rope RopeA;
    public Rope RopeB;
    public Transform RopeAHook;
    public Transform RopeBHook;
    public DeathTimer DeathTimer;
    public IngameMenu IngameMenu;

    public bool FishingControl { get { return fishingControlInput == 1; } }

    private RecordedMovement step;
    private AgentController[] agents;
    private RecordedAgentController[] recAgents;
    private RecordedAgentController fishingRecAgent;
    private float timeLeft;
    private float accum;
    private int frames;
    private Bounds startBounds;
    private float prevDir = 1;
    private float _input;
    private float posVal = 0.5f;
    private int horizControlInput;
    private int fishingControlInput;
    private FishingLevelData levelData;

    private const float updateInterval = 1;


    void Start()
    {
        int slot = TrainingData.SaveSlot;
        levelData = (FishingLevelData)LevelDataHolder.LevelData;
        levelData.ResetGenerator();

        Inditicator.ScoreToGet = levelData.ScoreToGet;
        DeathTimer.Set(levelData.TimeLimit, LevelDataHolder.Bundle);

        CreatureData data = GameSaveLoader.CurrentSave.Creatures[slot].UsableCreature;
        step = GameSaveLoader.CurrentSave.Creatures[slot].WalkingBest;

        agents = new AgentController[2];
        recAgents = new RecordedAgentController[2];

        GameObject fObj = new GameObject("player");
        UnpackData(data, fObj.transform, false);
        AgentController fContr = fObj.GetComponent<AgentController>();
        fishingRecAgent = fObj.GetComponent<RecordedAgentController>();
        fContr.CameraController = CameraController;
        fContr.CurState = AgentController.AIState.AnimationControlled;
        fContr.Show(cameraLog: false);

        fishingRecAgent.GroundAtZero = 0;
        fishingRecAgent.Incline = 0;
        fishingRecAgent.Initialize(step, 0);


        for (int i = 0; i < 2; i++)
        {
            GameObject obj = new GameObject("player");
            UnpackData(data, obj.transform, false);

            AgentController agentController = agents[i] = obj.GetComponent<AgentController>();
            RecordedAgentController recAgent = recAgents[i] = obj.GetComponent<RecordedAgentController>();

            agentController.CameraController = CameraController;
            agentController.CurState = AgentController.AIState.AnimationControlled;
            agentController.Show(cameraLog: false);

            recAgent.GroundAtZero = 0;
            recAgent.Incline = 0;

            float startX = (WalkingExtents.y + WalkingExtents.x) / 2;
            recAgent.Initialize(step, i == 0 ? -startX : startX);
        }

        RopeA.ConnectA = RopeAHook;  
        RopeA.ConnectB = agents[0].Body;
        RopeA.ConnectBPosition = 1;
        RopeA.TotalLength = RopeLength;

        RopeB.ConnectA = RopeBHook;
        RopeB.ConnectB = agents[1].Body;
        RopeB.ConnectBPosition = 1;
        RopeB.TotalLength = RopeLength;


        for (int i = 0; i < levelData.CommonFishCount; i++) SpawnFish(0);
        for (int i = 0; i < levelData.RareFishCount; i++) SpawnFish(1);
        for (int i = 0; i < levelData.LegendaryFishCount; i++) SpawnFish(2);
    }


    void Update()
    {
        if (Time.frameCount == 2)
        {
            agents[0].RecalcBounds();
            startBounds = agents[0].MyBounds;
            startBounds.center -= agents[0].Body.position;
        }
        else if (Time.frameCount < 2)
        {
            return;
        }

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

        //player movement
        fishingRecAgent.ResetPos(step, false, Boat.position.x);

        float input = Input.GetAxisRaw("Horizontal");

        if (horizControlInput != 0) input = horizControlInput;

        float leftDist = (recAgents[1].X + startBounds.min.x) - WalkingExtents.x;
        float rightDist = WalkingExtents.y - (recAgents[1].X + startBounds.max.x);

        //if (horizontalInput != 0) input = horizontalInput;
        if (input == 1) prevDir = 1;
        else if (input == -1) prevDir = -1;

        //Debug.Log(leftDist + ":" + rightDist);
        if (input == -1 && leftDist > 0 && (recAgents[0].Finished || _input != input))
        {
            foreach (var recAgent in recAgents)
            {
                recAgent.StartAStep(step, true);
            }
        }
        else if (input == 1 && rightDist > 0 && (recAgents[0].Finished || _input != input))
        {
            foreach (var recAgent in recAgents)
            {
                recAgent.StartAStep(step, false);
            }
        }
        else if (input == 0 || (prevDir == 1 && rightDist <= 0) || (prevDir == -1 && leftDist <= 0))
        {
            foreach (var recAgent in recAgents)
            {
                recAgent.ResetPos(step, prevDir == -1);
            }
        }

        _input = input;

        posVal = (recAgents[1].X - WalkingExtents.x) / (WalkingExtents.y - WalkingExtents.x);
        Boat.position = new Vector3(BoatExtents.x + Mathf.Abs(BoatExtents.x - BoatExtents.y) * posVal, Boat.position.y);

        //calc rope lengths

        //float heldLength = Vector2.Distance(agents[0].Body.position, RopeAHook.position) + (prevDir == 1 ? RopePushSlack : RopePullSlack);
        //RopeA.ConnectBPosition = 1; Mathf.Clamp(heldLength / RopeLength, RopeA.ConnectBPosition - RopeResizeSpeed * Time.deltaTime, RopeA.ConnectBPosition + RopeResizeSpeed * Time.deltaTime);
        RopeA.TotalLength = Vector2.Distance(agents[0].Body.position, RopeAHook.position) + (prevDir == 1 ? RopePushSlack : RopePullSlack); ;

        //heldLength = Vector2.Distance(agents[1].Body.position, RopeBHook.position) + (prevDir == -1 ? RopePushSlack : RopePullSlack);
        //RopeB.ConnectBPosition = Mathf.Clamp(heldLength / RopeLength, RopeB.ConnectBPosition - RopeResizeSpeed * Time.deltaTime, RopeB.ConnectBPosition + RopeResizeSpeed * Time.deltaTime);
        RopeB.TotalLength = Vector2.Distance(agents[1].Body.position, RopeBHook.position) + (prevDir == -1 ? RopePushSlack : RopePullSlack); ;

    }

    public void HorizontalInput(int val)
    {
        horizControlInput += val;
    }

    public void FishingInput(int val)
    {
        fishingControlInput += val;
    }

    public void CaughtFish(Fish fish)
    {
        Inditicator.ChangeScore(fish.PointWorth);

        if (Inditicator.Score >= levelData.ScoreToGet)
        {
            float maxTime = levelData.TimeLimit;
            float time = maxTime - Time.timeSinceLevelLoad;
            if (time < 0) time = 0;

            var reward = RewardScaler.TimeReward(time, maxTime, LevelDataHolder.Bundle);
            levelData.LevelWon(reward.Item1);
            string messege = string.Format("Level done in {0}s, Reward:", Mathf.RoundToInt(time));
            IngameMenu.Win(reward, messege);
        }
    }

    public void CameEmptyHanded()
    {

    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0, LoadSceneMode.Single);
    }

    private void SpawnFish(int ind)
    {
        FishData data = Fishes[ind];
        Vector3 pos = new Vector3(levelData.Random(data.Spawn.min.x, data.Spawn.max.x), levelData.Random(data.Spawn.min.y, data.Spawn.max.y));
        Instantiate(FishPrefab, pos, Quaternion.identity, null).GetComponent<Fish>().Initialize(data.Speed * levelData.FishSpeedMultiplier, levelData.Random(0, 2) == 0, data.Size, data.Sprite, data.Color, data.Points);
    }
}
