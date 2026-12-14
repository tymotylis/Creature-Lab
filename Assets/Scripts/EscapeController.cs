using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Linq;
using static CreatureSerializer;

[System.Serializable]
public struct Range
{
    public float Min;
    public float Max;

    public Range(float min, float max)
    {
        this.Min = min;
        this.Max = max;
    }
}

[System.Serializable]
public struct RangeInt
{
    public int MinInclusive;
    public int MaxExclusive;

    public RangeInt(int minInclusive, int maxExclusive)
    {
        this.MinInclusive = minInclusive;
        this.MaxExclusive = maxExclusive;
    }
}

public class EscapeController : MonoBehaviour
{
    public float MaxPlayerSpeed;

    public Mashmeter Mashmeter;
    public Snipemeter Snipemeter;
    public CameraController CameraController;
    public BallOfDeathController BallOfDeath;
    public GameObject GoalPrefab;
    public Transform MapParent;
    public DeathTimer DeathTimer;
    public IngameMenu IngameMenu;

    public GameObject SegmentPrefab;

    public bool DisableFrame { get { return disableFrame; } }

    private readonly List<float> segmentEnds = new List<float>();
    private readonly List<float> segmentHeights = new List<float>();
    private float timeLeft;
    private float accum;
    private int frames;
    private RecordedAgentController recAgent;
    private AgentController agentController;
    private RecordedMovement step;
    private bool falling = false;
    private int currentSegment;
    private float fallVelocity;
    private bool firstFrame;
    private EscapeLevelData levelData;

    private float flagPos;
    private const float updateInterval = 1;
    private const float incline = -10;
    private const float grav = 9.807f;
    private bool disableFrame;
    private bool triggeredWin = false;

    void Start()
    {
        levelData = (EscapeLevelData)LevelDataHolder.LevelData;
        levelData.ResetGenerator();

        CameraController.Margin = new Vector2(3, 2 * levelData.DropRange.Max);

        //generate the player
        int slot = TrainingData.SaveSlot;

        CreatureData data = GameSaveLoader.CurrentSave.Creatures[slot].UsableCreature;
        step = GameSaveLoader.CurrentSave.Creatures[slot].WalkingBest;

        GameObject obj = new GameObject("player");
        UnpackData(data, obj.transform, false);
        agentController = obj.GetComponent<AgentController>();
        recAgent = obj.GetComponent<RecordedAgentController>();
        BallOfDeath.Agent = agentController.Body;

        agentController.CameraController = CameraController;
        agentController.CurState = AgentController.AIState.AnimationControlled;
        agentController.Show();

        recAgent.GroundAtZero = 0;
        recAgent.Incline = incline;

        recAgent.Initialize(step);

        GenerateAndStartLevel();

        float maxTime = (flagPos + 18) / levelData.BallSpeed;
        DeathTimer.Set(maxTime, LevelDataHolder.Bundle);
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

        recAgent.PlayerSpeed = 1 + Snipemeter.Val * (MaxPlayerSpeed - 1);


        //calculate player movement
        if (disableFrame)
        {
            disableFrame = false;
            return;
        }

        if (!falling)
        {
            if (recAgent.Finished) recAgent.StartAStep(step, false);

            if (currentSegment == segmentEnds.Count) //aproaching the goal
            {
                if (agentController.MyBounds.min.x > segmentEnds.Last() + 10 && !triggeredWin)
                {
                    float maxTime = (flagPos + 18) / levelData.BallSpeed;
                    float time = maxTime - Time.timeSinceLevelLoad;
                    if (time < 0) time = 0;

                    var reward = RewardScaler.TimeReward(time, maxTime, LevelDataHolder.Bundle);
                    levelData.LevelWon(reward.Item1);
                    string messege = string.Format("Level done in {0}s, Reward:", Mathf.RoundToInt(time));
                    IngameMenu.Win(reward, messege);

                    triggeredWin = true;
                }
            }
            else if (agentController.MyBounds.min.x > segmentEnds[currentSegment] && !firstFrame)  //approaching a fall
            {
                currentSegment++;
                falling = true;
                fallVelocity = 0;
            }
        }
        else
        {
            fallVelocity += grav * Time.deltaTime;

            recAgent.GroundAtZero -= recAgent.PlayerSpeed * fallVelocity * Time.deltaTime;
            if (recAgent.GroundAtZero <= segmentHeights[currentSegment - 1])
            {
                if (currentSegment == segmentEnds.Count)
                {
                    recAgent.Incline = 0;
                    recAgent.GroundAtZero = Mathf.Tan(Mathf.Deg2Rad * incline) * segmentEnds.Last() + segmentHeights.Last() + 0.5f;
                }
                else
                {
                    recAgent.GroundAtZero = segmentHeights[currentSegment - 1];
                }

                falling = false;

            }
        }
    }

    private void FixedUpdate()
    {
        firstFrame = false;
    }

    private void GenerateAndStartLevel()
    {
        //clear the map
        foreach (var trans in MapParent.GetComponentsInChildren<Transform>())
            if (trans != MapParent.transform) Destroy(trans.gameObject);
        segmentEnds.Clear();
        segmentHeights.Clear();

        //randomize segment values
        for (int i = 0; i < levelData.PlatformCount; i++)
        {
            //generate normally
            float length = levelData.Random(levelData.SegmentLengthRange);
            float drop = levelData.Random(levelData.DropRange);

            segmentEnds.Add((segmentEnds.Count == 0 ? 0 : segmentEnds.Last()) + length);
            segmentHeights.Add((segmentHeights.Count == 0 ? 0 : segmentHeights.Last()) - drop);
        }

        //instantiate segments' prefabs
        float terrainStart = -20;
        for (int i = 0; i < segmentEnds.Count; i++)
        {
            Vector3 position = Vector3.zero;
            position.x = ((i == 0 ? terrainStart : segmentEnds[i - 1]) + segmentEnds[i]) / 2;
            position.y = Mathf.Tan(Mathf.Deg2Rad * incline) * position.x + (i == 0 ? 0 : segmentHeights[i - 1]) - 0.51f;

            Quaternion rotation = Quaternion.Euler(0, 0, incline);

            Transform platform = Instantiate(SegmentPrefab, position, rotation, MapParent).transform;

            float xSize = (segmentEnds[i] - (i == 0 ? terrainStart : segmentEnds[i - 1])) / platform.localScale.x;
            BoxCollider2D coll = platform.gameObject.GetComponent<BoxCollider2D>();
            coll.size = new Vector2(xSize, coll.size.y);
            platform.gameObject.GetComponent<SpriteRenderer>().size = new Vector2(xSize, 1);
        }
        currentSegment = 0;

        //instantiate the goal
        Vector3 pos = Vector3.zero;
        pos.x = segmentEnds.Last() + 25;
        pos.y = Mathf.Tan(Mathf.Deg2Rad * incline) * segmentEnds.Last() + segmentHeights.Last();
        flagPos = pos.x;
        Instantiate(GoalPrefab, pos, Quaternion.identity, MapParent);


        //reset the ball
        BallOfDeath.transform.position = new Vector3(-18, 8.5f);
        BallOfDeath.xVelocity = levelData.BallSpeed;

        //rest the player
        recAgent.GroundAtZero = 0;
        recAgent.Incline = -10;
        recAgent.ResetPos(step, false, 0);
        falling = false;
        disableFrame = true;
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0, LoadSceneMode.Single);
    }
}
