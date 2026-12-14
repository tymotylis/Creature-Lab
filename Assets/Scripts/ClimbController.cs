using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Linq;
using static CreatureSerializer;

public class ClimbController : MonoBehaviour
{
    public float Extent;
    public float SegmentHeight;
    public RangeInt LadderSegments;
    public float ChanceForNextLadder;
    public Range PlatformMargin;
    public float ChanceForConnectingLadders;
    public float LadderWidth;
    public int StartLadders;
    public float WanderingEnemyChance;
    public float Gravity;

    public GameObject WanderingEnemyPrefab;
    public GameObject PlatformPrefab;
    public GameObject LadderPrefab;
    public Transform LadderParent;
    public Transform EnemyParent;
    public HealthBar HealthBar;
    public IngameMenu IngameMenu;


    public float WalkHeight { get { return recAgent.GroundAtZero; } } //(startGround + currentLevel * HeightPerSegment)
    public List<Collider2D> LaddersContacting { get; set; } = new List<Collider2D>();
    public List<GameObject> PlatformsContacting { get; set; } = new List<GameObject>();

    private bool won;
    private float timeLeft;
    private float accum;
    private int frames;
    private RecordedAgentController recAgent;
    private AgentController agent;
    private RecordedMovement step;
    private RecordedMovement jump;
    private float _input = 1;
    private bool jumping;
    private bool theresALadder = false;
    private float jumpStartGround;
    private float highestRise;
    private float highestPlatform = startGround;
    private bool onGround = false;
    private bool dropping;
    private float gravityAccum;
    private float topHeight;
    private int horizControlInput;
    private int verticalControlInput;
    private ClimbLevelData levelData;


    private const float startGround = 0;
    private const float updateInterval = 1;


    void Start()
    {
        int slot = TrainingData.SaveSlot;
        levelData = (ClimbLevelData)LevelDataHolder.LevelData;
        levelData.ResetGenerator();

        CreatureData data = GameSaveLoader.CurrentSave.Creatures[slot].UsableCreature;
        step = GameSaveLoader.CurrentSave.Creatures[slot].WalkingBest;
        jump = GameSaveLoader.CurrentSave.Creatures[slot].JumpingBest;

        GameObject obj = new GameObject("player");
        UnpackData(data, obj.transform, false);
        agent = obj.GetComponent<AgentController>();
        recAgent = obj.GetComponent<RecordedAgentController>();

        HealthBar.Initialize(levelData.Lives, agent, LevelDataHolder.Bundle);

        agent.CurState = AgentController.AIState.AnimationControlled;
        agent.Show(cameraLog: false);

        recAgent.Incline = 0;
        recAgent.GroundAtZero = startGround;
        jumpStartGround = startGround;
        recAgent.Initialize(step);

        transform.position = new Vector3(0, levelData.DistanceToClimb);

        //spawn platforms
        Generate();
        SpawnPlatform(0, 0, Extent * 2);
    }

    private void Update()
    {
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

        float input = Input.GetAxisRaw("Horizontal");
        bool jumpInput = Input.GetButton("Jump");
        dropping = Input.GetAxisRaw("Vertical") == -1;

        if (horizControlInput != 0 || verticalControlInput != 0)
        {
            input = horizControlInput;
            jumpInput = verticalControlInput == 1;
            dropping = verticalControlInput == -1;
        }

        if (jumping && recAgent.Finished) jumping = false;

        //"XD; Ja kiedyœ chcia³em œrednik; Ale teraz nie; Bo; Chcê ju¿ koniec;" - The Mushroom 07/18/2022
        //player movement
        float disLeft = agent.MyBounds.min.x + Extent;
        float disRight = Extent - agent.MyBounds.max.x;

        if (!jumping && onGround)
        {
            jumpStartGround = recAgent.GroundAtZero;
            highestRise = 0;

            float jumpDistance = (_input < 0 ? -1 : 1) * jump.TotalHorizontalDistance;
            if (jumpInput && jump != null && ((jumpDistance < 0 && -jumpDistance <= disLeft) || (jumpDistance > 0 && jumpDistance <= disRight)))
            {
                bool wasWalking = _input >= -1 && _input <= 1;
                recAgent.StartAStep(jump, _input < 0, wasWalking);
                jumping = true;
                if (wasWalking) _input *= 2;

                jumpStartGround = recAgent.GroundAtZero;
            }
            else
            {
                if (input == -1 && disLeft >= 0)
                {
                    if (recAgent.Finished)
                    {
                        recAgent.StartAStep(step, true, _input != input);
                        _input = -1;
                    }
                }
                else if (input == 1 && disRight >= 0)
                {
                    if (recAgent.Finished)
                    {
                        recAgent.StartAStep(step, false, _input != input);
                        _input = 1;
                    }
                }

                if (input == 0 || _input != input || (_input == -1 && disLeft <= 0) || (_input == 1 && disRight <= 0))
                {
                    recAgent.Halt();
                }
            }
        }

        
    }

    private void FixedUpdate()
    {
        //check for ladders
        theresALadder = false;
        
        foreach(var ladder in LaddersContacting)
        {
            if (ladder.bounds.min.y <= recAgent.GroundAtZero) theresALadder = true;
        }

        //check for platforms
        highestPlatform = startGround;

        foreach(var platform in PlatformsContacting)
        {
            if (recAgent.GroundAtZero >= platform.transform.position.y - 0.5f || agent.MyBounds.min.y >= platform.transform.position.y - 0.5f) highestPlatform = Mathf.Max(highestPlatform, platform.transform.position.y);
        }

        //
        //platform climbing
        if (agent.MyBounds != new Bounds())
        {
            topHeight = Mathf.Max(topHeight, recAgent.GroundAtZero);
            onGround = true;

            if (dropping)
            {
                gravityAccum += Gravity * Time.fixedDeltaTime;

                float change = Mathf.Clamp(gravityAccum * Time.fixedDeltaTime, float.MinValue, recAgent.GroundAtZero - startGround);

                recAgent.GroundAtZero -= change;
                jumpStartGround -= change;
                //highestRise -= change;
                onGround = false;

            }
            else if (theresALadder)
            {
                if (jumping)
                {
                    highestRise = Mathf.Max(agent.MyBounds.min.y - recAgent.GroundAtZero, highestRise);
                    float currentRise = agent.MyBounds.min.y - recAgent.GroundAtZero;

                    if (highestRise < 0) highestRise = 0;
                    if (currentRise < 0) currentRise = 0;

                    float underGround = highestRise - currentRise;

                    if (underGround > 0 && jumpStartGround + underGround > recAgent.GroundAtZero) recAgent.GroundAtZero = jumpStartGround + underGround;
                }

                gravityAccum = 0;
            }
            else if (recAgent.GroundAtZero > highestPlatform)
            {
                gravityAccum += Gravity * Time.fixedDeltaTime;
                float change = Mathf.Clamp(gravityAccum * Time.fixedDeltaTime, float.MinValue, recAgent.GroundAtZero - highestPlatform);

                recAgent.GroundAtZero -= change;
                jumpStartGround -= change;
                onGround = false;
            }
            else
            {
                gravityAccum = 0;
            }

            if (!dropping && agent.MyBounds.min.y < highestPlatform && recAgent.GroundAtZero < highestPlatform)
            {
                recAgent.GroundAtZero += highestPlatform - Mathf.Max(agent.MyBounds.min.y, recAgent.GroundAtZero);
                gravityAccum = 0;
            }

        }

        //clear for the next cycle
        LaddersContacting.Clear();
        PlatformsContacting.Clear();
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

    private void Generate()
    {
        SortedSet<(float, float)> ladderEnds = new SortedSet<(float, float)>();

        float from = -Extent + LadderWidth / 2;
        float to = Extent - LadderWidth / 2;
        for (int i = 0; i < StartLadders; i++)
        {
            float x = levelData.Random(from, to);
            float y = SegmentHeight * levelData.Random(LadderSegments.MinInclusive, LadderSegments.MaxExclusive);

            SpawnLadder(x, 0, y);
            ladderEnds.Add((y, x));

            if (Mathf.Abs(x - from) >= Mathf.Abs(x - to))
                to = x - LadderWidth - 0.5f;
            else
                from = x + LadderWidth + 0.5f;
        }

        bool endLevel = false;
        int bonusLadders = 0;
        for (int i = 0; i < 100; i++)
        {
            if (endLevel) return;

            //pop the level
            List<(float, float)> thisLevel = new List<(float, float)>();
            float level = -1;

            while (ladderEnds.Count != 0 && (level == -1 || ladderEnds.First().Item1 == level))
            {
                thisLevel.Add(ladderEnds.First());
                ladderEnds.Remove(ladderEnds.First());

                level = thisLevel.First().Item1;
            }

            if (level > levelData.DistanceToClimb) endLevel = true;
            //

            for (int ladder = 0; ladder < thisLevel.Count; ladder++)
            {
                //figure out where are the ladders blocking this level
                float prevBorder = -Extent;
                float nextBorder = Extent;

                foreach(var block in ladderEnds)
                {
                    float min = block.Item2 - LadderWidth / 2;
                    float max = block.Item2 + LadderWidth / 2;
                    if (max > prevBorder && max < thisLevel[ladder].Item2) prevBorder = max;
                    if (min < nextBorder && min > thisLevel[ladder].Item2) nextBorder = min;
                }

                //connect the ladders if fit
                float platformStart = thisLevel[ladder].Item2 - LadderWidth / 2;
                float platformEnd = thisLevel[ladder].Item2 + LadderWidth / 2;

                if (ladder < thisLevel.Count - 1 && thisLevel[ladder + 1].Item2 < nextBorder && levelData.Random(0.0f, 1.0f) <= ChanceForConnectingLadders)
                {
                    ladder++;
                    bonusLadders++;
                    platformEnd = thisLevel[ladder].Item2;
                }

                //add margin to the platform
                platformStart -= levelData.Random(PlatformMargin.Min, PlatformMargin.Max);
                platformEnd += levelData.Random(PlatformMargin.Min, PlatformMargin.Max);

                platformStart = Mathf.Max(platformStart, prevBorder);
                platformEnd = Mathf.Min(platformEnd, nextBorder);

                //generate the platform
                SpawnPlatform((platformStart + platformEnd) / 2, thisLevel[ladder].Item1, platformEnd - platformStart);

                //generate new ladders
                int ladderCount = 1;
                while (levelData.Random(0.0f, 1.0f) <= (platformEnd - platformStart) * ChanceForNextLadder && bonusLadders > 0)
                {
                    bonusLadders--;
                    ladderCount++;
                }

                from = platformStart + LadderWidth / 2;
                to = platformEnd - LadderWidth / 2;

                for (int j = 0; j < ladderCount; j++)
                {
                    if (from > to)
                    {
                        bonusLadders++;
                        continue;
                    }

                    float x = levelData.Random(from, to);
                    float height = SegmentHeight * levelData.Random(LadderSegments.MinInclusive, LadderSegments.MaxExclusive);

                    if (!endLevel) SpawnLadder(x, thisLevel[ladder].Item1, height);
                    ladderEnds.Add((thisLevel[ladder].Item1 + height, x));

                    if (Mathf.Abs(x - from) >= Mathf.Abs(x - to))
                        to = x - LadderWidth - 0.5f;
                    else
                        from = x + LadderWidth + 0.5f;
                }
            }
        }
        
    }

    private void SpawnLadder(float x, float y, float height)
    {
        Vector3 pos = new Vector3(x, (2 * y + height) / 2);
        Vector3 scale = new Vector3(LadderWidth, height, 1);
        float heightScalar = height / LadderWidth;

        GameObject ladder =  Instantiate(LadderPrefab, pos, Quaternion.identity, LadderParent);
        ladder.transform.localScale = scale;

        GameObject ladderGraphics = ladder.transform.GetChild(0).gameObject;
        ladderGraphics.transform.localScale = new Vector3(8 / scale.x, 8 / scale.y, 1);
        ladderGraphics.GetComponent<SpriteRenderer>().size = new Vector2(1, height / 8);

        ContactCheck ladderContact = ladder.GetComponent<ContactCheck>();
        ladderContact.Ladder = true;
        ladderContact.ClimbController = this;
        ladderContact.SoughtRb = agent.MainRigidBody;
        //ladder.GetComponent<SpriteRenderer>().size = new Vector2(1, heightScalar);
    }

    private void SpawnPlatform(float xPos, float yPos, float width)
    {
        GameObject plat = Instantiate(PlatformPrefab, LadderParent);
        plat.transform.position = new Vector3(xPos, yPos);

        plat.GetComponent<BoxCollider2D>().size = new Vector3(width, 1);
        plat.transform.GetChild(0).GetComponent<SpriteRenderer>().size = new Vector2(width / 3, 1);

        ContactCheck contact = plat.GetComponent<ContactCheck>();
        contact.Ladder = false;
        contact.ClimbController = this;
        contact.SoughtRb = agent.MainRigidBody;

        //spawn an enemy if appropriate
        if (yPos >= 10 && levelData.Random(0.0f, 1.0f) <= WanderingEnemyChance)
        {
            Instantiate(WanderingEnemyPrefab, EnemyParent).GetComponent<PlatformEnemy>().Initialize(levelData.EnemySpeed, this, agent.MainRigidBody, plat.transform);
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!won && collision.attachedRigidbody == agent.MainRigidBody)
        {
            var reward = RewardScaler.HealthReward(HealthBar.CurrentHP, levelData.Lives, LevelDataHolder.Bundle);
            levelData.LevelWon(reward.Item1);
            string messege = string.Format("{0} Health remaining, Reward:", HealthBar.CurrentHP);
            IngameMenu.Win(reward, messege);

            won = true;
        }
    }
}
