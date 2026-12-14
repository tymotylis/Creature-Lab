using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using static CreatureSerializer;

public class DungeonController : MonoBehaviour
{
    public float TrapSpacing;
    public float leftWall;
    [Header("Mash Trap")]
    public float MashPadding;
    [Header("Spike Trap")]
    public float TriggerTime = 3;
    public float StablLength = 0.3f;
    public float FrameDuration = 0.05f;
    public float SpikePadding;
    [Header("Thwomp Trap")]
    public float TriggerDistance = 1.5f;
    public float ReturnSpeed = 2;
    public float ThwompPadding;
    [Header("Laser Trap")]
    public float LaserSpacing = 2;
    public float LaserPadding;
    [Header("References")]

    public CameraController CameraController;
    public GameObject MashTrapPrefab;
    public GameObject SpikeTrapPrefab;
    public GameObject LaserTrapPrefab;
    public MashIndicator MashIndicator;
    public GameObject ThwompTrapPrefab;
    public Collider2D GroundCollider;
    public HealthBar HealthBar;
    public IngameMenu IngameMenu;
    public GameObject JumpController;

    private float timeLeft;
    private float accum;
    private int frames;
    private RecordedAgentController recAgent;
    private AgentController agent;
    private RecordedMovement step;
    private RecordedMovement jump;
    private float _input = 1;
    private bool jumping;
    private int horizControlInput;
    private int verticalControlInput;
    private DungeonLevelData levelData;
    private bool won;

    private const float updateInterval = 1;

    void Start()
    {
        int slot = TrainingData.SaveSlot;
        levelData = (DungeonLevelData)LevelDataHolder.LevelData;
        levelData.ResetGenerator();

        CreatureData data = GameSaveLoader.CurrentSave.Creatures[slot].UsableCreature;

        step = GameSaveLoader.CurrentSave.Creatures[slot].WalkingBest;
        jump = GameSaveLoader.CurrentSave.Creatures[slot].JumpingBest;
        if (jump == null) JumpController.SetActive(false);

        GameObject obj = new GameObject("player");
        UnpackData(data, obj.transform, false);
        agent = obj.GetComponent<AgentController>();
        recAgent = obj.GetComponent<RecordedAgentController>();

        agent.CameraController = CameraController;
        agent.CurState = AgentController.AIState.AnimationControlled;
        agent.Show();
        HealthBar.Initialize(levelData.HP, agent, LevelDataHolder.Bundle);

        recAgent.Incline = 0;
        recAgent.GroundAtZero = -3.5f;
        recAgent.Initialize(step);


        float x = TrapSpacing;
        int prevTrap = -1;
        for (int i = 0; i < levelData.Traps; i++)
        {
            int trap = prevTrap;
            while (trap == prevTrap || (levelData.NoSpikes && trap == 1)) trap = levelData.Random(0, 4);

            x = SpawnTrap(x, trap);

            prevTrap = trap;
        }
        transform.position = new Vector3(x, transform.position.y);

    }

    private void Update()
    {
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

        float input = GetInput();
        bool jumpInput = Input.GetButton("Jump");

        if (verticalControlInput != 0) jumpInput = verticalControlInput == 1;

        if (jumping && recAgent.Finished) jumping = false;

        //"XD; Ja kiedyœ chcia³em œrednik; Ale teraz nie; Bo; Chcê ju¿ koniec;" - The Mushroom 07/18/2022
        if (!jumping)
        {
            if (jumpInput && jump != null)
            {
                if (agent.MyBounds.min.x > leftWall)
                {
                    bool wasWalking = _input >= -1 && _input <= 1;
                    recAgent.StartAStep(jump, _input < 0, wasWalking);
                    jumping = true;
                    if (wasWalking) _input *= 2;
                }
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

                if (input == 0 || _input != input || (agent.MyBounds.min.x <= leftWall && _input == -1))
                {
                    recAgent.Halt();
                }
            }
        }
    }

    public float GetInput()
    {
        float input = Input.GetAxisRaw("Horizontal");
        if (horizControlInput != 0) input = horizControlInput;

        return input;
    }

    public void HorizontalInput(int val)
    {
        horizControlInput += val;
    }

    public void JumpInput(int val)
    {
        verticalControlInput += val;
    }

    public void Hit()
    {
        HealthBar.Substract();
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0, LoadSceneMode.Single);
    }

    private float SpawnTrap(float x, int type)
    {
        if (type == 0)
        {
            x += MashPadding;

            GameObject trap = Instantiate(MashTrapPrefab);
            trap.transform.position = new Vector3(x, trap.transform.position.y);
            MashTrap mashTrap = trap.GetComponent<MashTrap>();
            mashTrap.Initialize(agent, recAgent, this, MashIndicator, levelData.MashTrapMashes);

            return x + MashPadding;
        }
        else if (type == 1)
        {
            x += SpikePadding;

            GameObject trap = Instantiate(SpikeTrapPrefab);
            trap.transform.position = new Vector3(x, trap.transform.position.y);
            SpikeTrap spikeTrap = trap.GetComponent<SpikeTrap>();
            spikeTrap.Initialize(agent, recAgent, this, levelData.SpikeWidth, TriggerTime, StablLength, FrameDuration, levelData.SpikeHangTime);

            return x + SpikePadding;
        }
        else if (type == 2)
        {
            x += ThwompPadding;

            GameObject trap = Instantiate(ThwompTrapPrefab);
            trap.transform.position = new Vector3(x, trap.transform.position.y);
            ThwompTrap thwompTrap = trap.GetComponent<ThwompTrap>();
            thwompTrap.Initialize(agent, recAgent, this, GroundCollider, TriggerDistance, levelData.ThwompCrashSpeed, ReturnSpeed);

            return x + ThwompPadding;
        }
        else// if (type == 3)
        {
            x += LaserPadding;

            GameObject trap = Instantiate(LaserTrapPrefab);
            trap.transform.position = new Vector3(x, trap.transform.position.y);
            LaserTrap laserTrap = trap.GetComponent<LaserTrap>();
            laserTrap.Initialize(agent, recAgent, this, levelData.SawCount, LaserSpacing, levelData.SawSpeed);

            return x + LaserPadding;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.attachedRigidbody == agent.MainRigidBody && !won)
        {
            var reward = RewardScaler.HealthReward(HealthBar.CurrentHP, levelData.HP, LevelDataHolder.Bundle);
            levelData.LevelWon(reward.Item1);
            string messege = string.Format("{0} Health remaining, Reward:", HealthBar.CurrentHP);
            IngameMenu.Win(reward, messege);

            won = true;
        }
    }
}
