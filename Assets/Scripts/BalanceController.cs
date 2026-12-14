using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using static CreatureSerializer;

public class BalanceController : MonoBehaviour
{
    public float PlatformExtent;
    public float FruitSpawnExtent;
    public float FruitSpawnHeight;
    public float MaxWaveTime;
    public float WaveHeight;
    public float WaveExtent;
    public float WaveVelocity;
    public float PlayerHeight;
    public float WaveTimeDecrement;
    public float MinWaveTime;
    public PointInditicator Inditicator;

    public CameraController CameraController;
    public Rigidbody2D PlatformRb;
    public Transform WeightParent;
    public GameObject FruitPrefab;
    public Collider2D FruitDeathCollider;
    public Transform FruitParent;
    public GameObject WavePrefab;
    public Transform WaveParent;
    public Collider2D[] WaveCollisions;
    public HealthBar HealthBar;
    public IngameMenu IngameMenu;


    private RecordedMovement forwardStep;
    private AgentController agentController;
    private RecordedAgentController recAgent;
    private float timeLeft;
    private float accum;
    private int frames;
    private Bounds startBounds;
    private float nextFruit;
    private float nextWave;
    private int startFrameCount = 0;
    private float _input;
    private int horizControlInput;
    private BalanceLevelData levelData;
    private int fruitLeft;
    private int fruitSpawned;

    private const float updateInterval = 1;

    void Start()
    {
        CameraController.Margin = new Vector2(15, 5);

        //generate the player
        int slot = TrainingData.SaveSlot;
        levelData = (BalanceLevelData)LevelDataHolder.LevelData;
        levelData.ResetGenerator();

        fruitLeft = levelData.FruitSpawns;
        nextWave = Time.time + levelData.WaveSpawnTime;

        CreatureData data = GameSaveLoader.CurrentSave.Creatures[slot].UsableCreature;
        forwardStep = GameSaveLoader.CurrentSave.Creatures[slot].WalkingBest;

        GameObject obj = new GameObject("player");
        UnpackData(data, obj.transform , false);
        agentController = obj.GetComponent<AgentController>();
        recAgent = obj.GetComponent<RecordedAgentController>();

        HealthBar.Initialize(levelData.HP, agentController, LevelDataHolder.Bundle);

        agentController.CameraController = CameraController;
        agentController.CurState = AgentController.AIState.AnimationControlled;
        agentController.Show();


        recAgent.GroundAtZero = PlayerHeight;
        recAgent.Incline = 0;
        startFrameCount = Time.frameCount;

        recAgent.Initialize(forwardStep, 0);
        SpawnFruit();
    }

    void Update()
    {
        if (Time.frameCount == startFrameCount + 2)
        {
            agentController.RecalcBounds();
            startBounds = agentController.MyBounds;
        }
        else if (Time.frameCount < startFrameCount + 2)
        {
            return;
        }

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

        //register and act on player input
        float input = Input.GetAxisRaw("Horizontal");

        float leftDist = recAgent.X + startBounds.min.x + PlatformExtent;
        float rightDist = -recAgent.X - startBounds.max.x + PlatformExtent;

        if (horizControlInput != 0) input = horizControlInput;

        if (input == -1)
        {
            if (recAgent.Finished)
            {
                recAgent.StartAStep(forwardStep, true, _input != input);
                _input = -1;
            }
        }
        else if (input == 1)
        {
            if (recAgent.Finished)
            {
                recAgent.StartAStep(forwardStep, false, _input != input);
                _input = 1;
            }
        }

        if (input == 0 || (_input == -1 && leftDist <= 0) || (_input == 1 && rightDist <= 0) || _input != input)
        {
            recAgent.Halt();
        }

        recAgent.AdditionalTranslation = Quaternion.Euler(0, 0, PlatformRb.rotation);

        //spawn fruit
        if (Time.time >= nextFruit && fruitSpawned < levelData.FruitSpawns)
        {
            SpawnFruit();
        }

        //spawn waterwaves
        if (Time.time >= nextWave)
        {
            int dir = levelData.Random(0, 2);
            if (dir == 0) dir = -1;

            Vector3 pos = new Vector3(-1 * dir * WaveExtent, WaveHeight);
            WaterWave wave = Instantiate(WavePrefab, pos, Quaternion.identity, WaveParent).GetComponent<WaterWave>();

            wave.Hittable = WaveCollisions;
            wave.Ship = PlatformRb;
            wave.Velocity = WaveVelocity * dir;
            wave.Magnitude = levelData.WaveStrength;

            nextWave = Time.time + levelData.WaveSpawnTime;
        }
    }


    public void HorizontalInput(int val)
    {
        horizControlInput += val;
    }

    public void FruitCaught()
    {
        fruitLeft--;

        if (fruitLeft == 0)
        {
            var reward = RewardScaler.HealthReward(HealthBar.CurrentHP, levelData.HP, LevelDataHolder.Bundle);
            levelData.LevelWon(reward.Item1);
            string messege = string.Format("{0} Health remaining, Reward:", HealthBar.CurrentHP);
            IngameMenu.Win(reward, messege);
        }
        //Inditicator.ChangeScore(1);
    }

    public void FruitLost()
    {
        HealthBar.Substract();
        fruitLeft--;

        if (fruitLeft == 0 && HealthBar.CurrentHP != 0)
        {
            var reward = RewardScaler.HealthReward(HealthBar.CurrentHP, levelData.HP, LevelDataHolder.Bundle);
            levelData.LevelWon(reward.Item1);
            string messege = string.Format("{0} Health remaining, Reward:", HealthBar.CurrentHP);
            IngameMenu.Win(reward, messege);
        }
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0, LoadSceneMode.Single);
    }

    private void FixedUpdate()
    {
        foreach (var child in WeightParent.GetComponentsInChildren<Transform>()) if (child != WeightParent) Destroy(child.gameObject);

        foreach (var coll in agentController.Colliders)
        {
            if (coll.isActiveAndEnabled)
            {
                GameObject inst = Instantiate(coll.gameObject, coll.transform.position, coll.transform.rotation, WeightParent);
                BasicTorso torso = inst.GetComponent<BasicTorso>();
                if (torso != null)
                {
                    torso.enabled = false;
                    torso.GetComponent<SpriteRenderer>().enabled = false;
                }
                int childCount = inst.transform.childCount;

                for (int i = 0; i < childCount; i++)
                {
                    DestroyImmediate(inst.transform.GetChild(0).gameObject);
                }

                Collider2D newColl = inst.GetComponent<Collider2D>();
                newColl.isTrigger = false;
                newColl.gameObject.layer = 6;
            }
        }
    }
    private void SpawnFruit()
    {
        float xPos = 0;// levelData.Random(-FruitSpawnExtent, FruitSpawnExtent);
        Vector3 fruitPos = new Vector3(xPos, FruitSpawnHeight, 0);
        Fruit fruit = Instantiate(FruitPrefab, fruitPos, Quaternion.identity, FruitParent).GetComponent<Fruit>();
        fruit.Initialize(this, FruitDeathCollider, levelData.Random(0, 2), levelData.ItemFallSpeed);

        nextFruit = Time.time + levelData.FruitSpawnTime;

        fruitSpawned++;
    }
}
