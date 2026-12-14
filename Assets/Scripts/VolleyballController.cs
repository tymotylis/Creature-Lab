using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Linq;
using static CreatureSerializer;

public class VolleyballController : MonoBehaviour
{
    public float RightExtent;
    public Range ShootAngle;
    public float ShootDelay;
    public float CanonRotateSpeed;
    public Sprite[] BallSprites;

    public CameraController CameraController;
    public Transform Canon;
    public GameObject BallPrefab;
    public PointInditicator PointShow;
    public Transform LeftWall;
    public HealthBar HealthBar;
    public GameObject JumpController;
    public IngameMenu IngameMenu;

    private float timeLeft;
    private float accum;
    private int frames;
    private RecordedAgentController recAgent;
    private AgentController agent;
    private RecordedMovement step;
    private RecordedMovement jump;
    private float _input = 1;
    private bool jumping;
    private Rigidbody2D currentBall;
    private float freeTime = -1;
    private float canonDesiredAngle;
    private int horizControlInput;
    private int verticalControlInput;
    private float leftExtent;
    private VolleyballLevelData levelData;
    private bool prevSucceeded = true;
    private int ballSprite = 0;


    private const float ground = 0;
    private const float updateInterval = 1;


    void Start()
    {
        levelData = (VolleyballLevelData)LevelDataHolder.LevelData;
        levelData.ResetGenerator();
        int slot = TrainingData.SaveSlot;

        PointShow.ScoreToGet = levelData.BallsToBounce;

        CreatureData data = GameSaveLoader.CurrentSave.Creatures[slot].UsableCreature;

        step = GameSaveLoader.CurrentSave.Creatures[slot].WalkingBest;
        jump = GameSaveLoader.CurrentSave.Creatures[slot].JumpingBest;
        if (jump == null) JumpController.SetActive(false);

        GameObject obj = new GameObject("player");
        UnpackData(data, obj.transform, false);
        agent = obj.GetComponent<AgentController>();
        recAgent = obj.GetComponent<RecordedAgentController>();

        HealthBar.Initialize(levelData.Lives, agent, LevelDataHolder.Bundle);

        agent.CurState = AgentController.AIState.AnimationControlled;
        agent.Show();
        agent.CameraController = CameraController;
        leftExtent = levelData.ArenaSize - RightExtent;
        LeftWall.position = new Vector3(RightExtent - levelData.ArenaSize - LeftWall.localScale.x / 2, LeftWall.position.y);

        recAgent.Incline = 0;
        recAgent.GroundAtZero = ground;
        recAgent.Initialize(step, collidersToTriggers: false);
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

           // FpsText.text = Mathf.RoundToInt(fps).ToString();

            timeLeft = updateInterval;
            accum = 0.0f;
            frames = 0;
        }

        float input = Input.GetAxisRaw("Horizontal");
        bool jumpInput = Input.GetButton("Jump");

        if (horizControlInput != 0) input = horizControlInput;
        if (verticalControlInput == 1) jumpInput = true;

        if (jumping && recAgent.Finished) jumping = false;

        //"XD; Ja kiedyœ chcia³em œrednik; Ale teraz nie; Bo; Chcê ju¿ koniec;" - The Mushroom 07/18/2022
        //player movement
        float disLeft = agent.MyBounds.min.x + leftExtent;
        float disRight = RightExtent - agent.MyBounds.max.x;

        if (!jumping)
        {
            
            float jumpDistance = jump == null ? 0 : (_input < 0 ? -1 : 1) * jump.TotalHorizontalDistance;
            if (jumpInput && jump != null && ((jumpDistance < 0 && -jumpDistance <= disLeft) || (jumpDistance > 0 && jumpDistance <= disRight)))
            {
                bool wasWalking = _input >= -1 && _input <= 1;
                recAgent.StartAStep(jump, _input < 0, wasWalking);
                jumping = true;
                if (wasWalking) _input *= 2;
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

        //spawn the ball
        if (currentBall == null)
        {
            if (freeTime == -1 && prevSucceeded)
            {
                canonDesiredAngle = levelData.Random(ShootAngle.Min, ShootAngle.Max);
                ballSprite = levelData.Random(0, BallSprites.Length);
                freeTime = 0;
            }
            freeTime += Time.deltaTime;

            if (freeTime > ShootDelay)
                SpawnBall();
        }
        else
        {
            freeTime = -1;
        }
    }

    public void HorizontalInput(int val)
    {
        horizControlInput += val;
    }

    public void JumpInput(int val)
    {
        verticalControlInput += val;
    }

    private void FixedUpdate()
    {
        Canon.rotation = Quaternion.RotateTowards(Canon.rotation, Quaternion.Euler(0, 0, canonDesiredAngle), CanonRotateSpeed * Time.fixedDeltaTime);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0, LoadSceneMode.Single);
    }

    private void SpawnBall()
    {
        float angle = Canon.rotation.eulerAngles.z;
        canonDesiredAngle = angle;
        Quaternion rotation = Quaternion.Euler(0, 0, angle);
        Canon.transform.rotation = rotation;

        GameObject ball = Instantiate(BallPrefab);
        ball.GetComponent<SpriteRenderer>().sprite = BallSprites[ballSprite];
        ball.transform.position = Canon.transform.position + rotation * Vector3.up * 3;
        currentBall = ball.GetComponent<Rigidbody2D>();

        currentBall.velocity = rotation * Vector2.up * levelData.BallVelocity;
    }

    private void ChangePoints(int amount)
    {
        PointShow.ChangeScore(amount);

        if (PointShow.Score >= levelData.BallsToBounce)
        {
            var reward = RewardScaler.HealthReward(HealthBar.CurrentHP, levelData.Lives, LevelDataHolder.Bundle);
            levelData.LevelWon(reward.Item1);
            string messege = string.Format("{0} Health remaining, Reward:", HealthBar.CurrentHP);
            IngameMenu.Win(reward, messege);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (currentBall != null && collision.rigidbody == currentBall)
        {
            if (collision.gameObject.transform.position.x <= RightExtent) //failed
            {
                HealthBar.Substract();
                prevSucceeded = false;
            }
            else //succeeded
            {
                ChangePoints(1);
                prevSucceeded = true;
            }

            Destroy(currentBall.gameObject);
        }
    }
}
