using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using static CreatureSerializer;

public class JumpRopeController : MonoBehaviour
{
    public Vector2 HazardSpawnPos;
    public float HazardSpeed;
    public float HazardSpawnTime;

    public float PlayerMinBounds { get; set; }

    public Transform OptimalLine;
    public CameraController CameraController;
    public GameObject HazardPrefab;
    public Transform HazardParent;
    public Collider2D GroundCollider;
    public HealthBar HealthBar;
    public PointInditicator PointInditicator;
    public IngameMenu IngameMenu;

    private float timeLeft;
    private float accum;
    private int frames;
    private RecordedAgentController recAgent;
    private RecordedMovement jump;
    private AgentController agent;
    private float _input = 1;
    private float prevHazard;
    private float xToChange;
    private float xChangeRate;
    private int verticalControlInput;
    private JumpRopeLevelData levelData;

    private const float updateInterval = 1;


    void Start()
    {
        int slot = TrainingData.SaveSlot;
        levelData = (JumpRopeLevelData)LevelDataHolder.LevelData;
        levelData.ResetGenerator();

        CreatureData data = GameSaveLoader.CurrentSave.Creatures[slot].UsableCreature;
        jump = GameSaveLoader.CurrentSave.Creatures[slot].JumpingBest;

        HazardSpawnTime = Mathf.Max(HazardSpawnTime, jump.Duration + 0.2f);

        GameObject obj = new GameObject("player");
        UnpackData(data, obj.transform, false);
        agent = obj.GetComponent<AgentController>();
        recAgent = obj.GetComponent<RecordedAgentController>();

        HealthBar.Initialize(levelData.Lives, agent, LevelDataHolder.Bundle);
        PointInditicator.ScoreToGet = levelData.PenguinCount;

        agent.CameraController = CameraController;
        agent.CurState = AgentController.AIState.AnimationControlled;
        agent.Show();

        recAgent.Incline = 0;
        recAgent.GroundAtZero = -3.5f;
        recAgent.Initialize(jump);

        xChangeRate = 2 * Mathf.Abs(jump.AverageSpeed) * recAgent.PlayerSpeed;

        //HazardSpeed = OptimalLine.position.x / (jump.MaxOffTheGround.Item1);
        HazardSpawnTime = Mathf.Max(HazardSpawnTime, jump.Duration + 0.2f);

        prevHazard = Time.time;

        float optimalDistance = jump.MaxOffTheGround.Item1 * HazardSpeed * recAgent.PlayerSpeed;
        //OptimalLine.gameObject.SetActive(false);
        OptimalLine.transform.position = new Vector3(optimalDistance, OptimalLine.transform.position.y);
    }

    private void Update()
    {
        //debug data
        timeLeft -= Time.deltaTime;
        accum += Time.deltaTime;//accum += Time.timeScale / Time.deltaTime;
        ++frames;
        //scaleText.text = "x" + Time.timeScale;

        if (timeLeft <= 0.0)
        {
            var fps = frames / accum;//var fps = accum / frames;

           // fpsText.text = Mathf.RoundToInt(fps).ToString();

            timeLeft = updateInterval;
            accum = 0.0f;
            frames = 0;
        }

        //player control
        bool jumpInput = Input.GetButton("Jump");
        if (verticalControlInput == 1) jumpInput = true;

        if (jumpInput && jump != null && recAgent.Finished)
        {
            recAgent.StartAStep(jump, false, false);
            xToChange -= jump.TotalHorizontalDistance;
        }

        agent.Body.position -= new Vector3(agent.Body.position.x, 0);

        //spawn hazards
        if (Time.time >= prevHazard + HazardSpawnTime)
        {
            var vertExtent = Camera.main.orthographicSize;
            var horzExtent = vertExtent * Screen.width / Screen.height;
            float cameraBound = Camera.main.transform.position.x + horzExtent;

            Instantiate(HazardPrefab, new Vector2(cameraBound, 0) + HazardSpawnPos, Quaternion.identity, HazardParent).GetComponent<RollingBarrel>().Initialize(HazardSpeed, levelData.Random(levelData.PenguinSize), this, GroundCollider, agent.MainRigidBody);
            prevHazard = Time.time;
        }

        //slide to the middle
        float change = Mathf.Clamp(xToChange, -xChangeRate * Time.deltaTime, xChangeRate * Time.deltaTime);
        recAgent.StartX += change;
        xToChange -= change;
    }

    public void JumpInput(int val)
    {
        verticalControlInput += val;
    }

    private void FixedUpdate()
    {
        if (agent.MyBounds.min.x < PlayerMinBounds) PlayerMinBounds = agent.MyBounds.min.x;
    }

    public void JumpedOver()
    {
        IncrementPenguins();
    }

    public void DidntJumpOver()
    {
        HealthBar.Substract();
       // IncrementPenguins();
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0, LoadSceneMode.Single);
    }

    private void IncrementPenguins()
    {
        PointInditicator.ChangeScore(1);

        if (PointInditicator.Score >= levelData.PenguinCount)
        {
            var reward = RewardScaler.HealthReward(HealthBar.CurrentHP, levelData.Lives, LevelDataHolder.Bundle);
            levelData.LevelWon(reward.Item1);
            string messege = string.Format("{0} Health remaining, Reward:", HealthBar.CurrentHP);
            IngameMenu.Win(reward, messege);
        }
    }
}
