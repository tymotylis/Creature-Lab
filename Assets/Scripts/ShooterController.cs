using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using static CreatureSerializer;

public class ShooterController : MonoBehaviour
{
    public int PointsPerGeneration;
    public float DistancePerPoint;
    public float MaxAngle;
    public float MaxAngleChange;
    public float EnemySpawnDistance = 100;
    public Transform Target;

    public CameraController CameraController;
    public GameObject CanonPrefab;
    public GameObject ProjectilePrefab;
    public GameObject ZombiePrefab;
    public GameObject BirdPrefab;
    public DeathTimer DeathTimer;
    public HealthBar HealthBar;
    public DirectionalController directionalController;
    public IngameMenu IngameMenu;

    private LineRenderer lineRend;
    private RecordedMovement step;
    private float timeLeft;
    private float accum;
    private int frames;
    private RecordedAgentController recAgent;
    private AgentController agentController;
    private int currentPointInd;
    private float terrainAngle;
    private float maxEnemySpeed;
    private ShooterLevelData levelData;
    private Queue<(float, float)> walkerTimes = new Queue<(float, float)>();
    private Queue<(float, float)> birdTimes = new Queue<(float, float)>();

    private const float updateInterval = 1;


    void Start()
    {
        levelData = (ShooterLevelData)LevelDataHolder.LevelData;
        levelData.ResetGenerator();
        lineRend = GetComponent<LineRenderer>();

        float walkerTime = Time.time;
        while (walkerTime < Time.time + levelData.TimeToSurvive)
        {
            walkerTimes.Enqueue((walkerTime, levelData.WalkerSpeed));
            walkerTime += levelData.Random(levelData.WalkerSpawnTime);
        }

        float birdTime = Time.time + levelData.Random(levelData.BirdSpawnTime);
        while (birdTime < Time.time + levelData.TimeToSurvive)
        {
            birdTimes.Enqueue((birdTime, levelData.BirdSpeed));
            birdTime += levelData.Random(levelData.BirdSpawnTime);
        }


        GenerateTerrain(new Vector2(-PointsPerGeneration * DistancePerPoint / 2, 0));

        //generate the player
        int slot = TrainingData.SaveSlot;

        CreatureData data = GameSaveLoader.CurrentSave.Creatures[slot].UsableCreature;
        step = GameSaveLoader.CurrentSave.Creatures[slot].WalkingBest;

        GameObject obj = new GameObject("player");
        UnpackData(data, obj.transform, false);
        agentController = obj.GetComponent<AgentController>();

        HealthBar.Initialize(levelData.Lives, agentController, LevelDataHolder.Bundle);

        recAgent = obj.GetComponent<RecordedAgentController>();

        agentController.CameraController = CameraController;
        agentController.CurState = AgentController.AIState.AnimationControlled;
        agentController.Show();

        currentPointInd = 0;

        PositionThePlayer(0);

        recAgent.Initialize(step);

        CanonController canonCont = Instantiate(CanonPrefab, agentController.Body).GetComponent<CanonController>();
        canonCont.ShooterController = this;
        canonCont.ProjectilePrefab = ProjectilePrefab;
        canonCont.controller = directionalController;

        DeathTimer.Set(levelData.TimeToSurvive, LevelDataHolder.Bundle, true);
    }

    private void Update()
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

        //calculate player movement
        PositionThePlayer(agentController.Body.position.x);
        if (recAgent.Finished)
        {
            recAgent.StartAStep(step, false);
        }

        //spawn hazards
        if (walkerTimes.Count > 0 && Time.time >= walkerTimes.Peek().Item1)
        {
            ZombieController zombie = Instantiate(ZombiePrefab).GetComponent<ZombieController>();
            zombie.CurX = agentController.Body.position.x - EnemySpawnDistance;
            zombie.ShooterController = this;
            zombie.Speed = walkerTimes.Peek().Item2;

            walkerTimes.Dequeue();
        }

        if (birdTimes.Count > 0 && Time.time >= birdTimes.Peek().Item1)
        {
            ZombieBirdController bird = Instantiate(BirdPrefab).GetComponent<ZombieBirdController>();
            bird.CurX = agentController.Body.position.x - EnemySpawnDistance;
            bird.ShooterController = this;
            bird.PlayerTransform = agentController.Body;
            bird.Speed = birdTimes.Peek().Item2;
            bird.HeightChangeSpeed *= birdTimes.Peek().Item2;

            birdTimes.Dequeue();
        }

        //log the camera to include the terrain
        Camera camera = CameraController.GetComponent<Camera>();
        Vector2 minPoint = camera.ViewportToWorldPoint(new Vector3(0, 0));
        Vector2 maxPoint = camera.ViewportToWorldPoint(new Vector3(1, 1));

        float terrainStartX = lineRend.GetPosition(0).x;
        Vector2Int segmentRange = new Vector2Int((int)((minPoint.x - terrainStartX) / DistancePerPoint), (int)((maxPoint.x - terrainStartX) / DistancePerPoint));
        if (segmentRange.x < 0) segmentRange.x = 0;
        if (segmentRange.y >= lineRend.positionCount) segmentRange.y = lineRend.positionCount - 1;

        float minY = float.MaxValue;
        float maxY = float.MinValue;

        for (int i = segmentRange.x; i <= segmentRange.y; i++)
        {
            if (minY > lineRend.GetPosition(i).y) minY = lineRend.GetPosition(i).y;
            if (maxY < lineRend.GetPosition(i).y) maxY = lineRend.GetPosition(i).y;
        }

        maxY += BirdPrefab.GetComponent<ZombieBirdController>().HeightRange.Max;
        Bounds terrainVerticalBounds = new Bounds(new Vector3((minPoint.x + maxPoint.x) / 2, (minY + maxY) / 2), new Vector3(0, Mathf.Abs(maxY - minY)));
        CameraController.Log(terrainVerticalBounds);

    }

    public void Win()
    {
        var reward = RewardScaler.HealthReward(HealthBar.CurrentHP, levelData.Lives, LevelDataHolder.Bundle);
        levelData.LevelWon(reward.Item1);
        string messege = string.Format("{0} Health remaining, Reward:", HealthBar.CurrentHP);
        IngameMenu.Win(reward, messege);
    }

    public void GetBitten()
    {
        HealthBar.Substract();
    }

    public void ZombieKilled()
    {
    }

    public bool PointBelowTerrain(Vector2 point)
    {
        float minX = lineRend.GetPosition(0).x;
        float maxX = lineRend.GetPosition(lineRend.positionCount - 1).x;

        if (point.x <= minX || point.x >= maxX) return true;

        int lowerBound = (int)((point.x - minX) / DistancePerPoint);

        Vector2 a = lineRend.GetPosition(lowerBound);
        Vector2 b = lineRend.GetPosition(lowerBound + 1);
        float terrainHeight = Vector2.Lerp(a, b, (point.x - a.x) / (b.x - a.x)).y;

        if (terrainHeight >= point.y) return true;
        return false;
    }

    public (bool, Vector2, float) ValsAtPos(float x)
    {
        float minX = lineRend.GetPosition(0).x;
        float maxX = lineRend.GetPosition(lineRend.positionCount - 1).x;

        if (x <= minX || x >= maxX) return (false, Vector2.zero, 0);

        int lowerBound = (int)((x - minX) / DistancePerPoint);

        Vector2 a = lineRend.GetPosition(lowerBound);
        Vector2 b = lineRend.GetPosition(lowerBound + 1);
        float terrainHeight = Vector2.Lerp(a, b, (x - a.x) / (b.x - a.x)).y;
        float degree = (b.y - a.y) == 0 ? 0 : Mathf.Atan((b.y - a.y) / (b.x - a.x)) * Mathf.Rad2Deg;

        return (true, new Vector2(x, terrainHeight), degree);
    }
    public void BackToMenu()
    {
        SceneManager.LoadScene(0, LoadSceneMode.Single);
    }

    private void PositionThePlayer(float curX)
    {
        while (lineRend.GetPosition(currentPointInd + 1).x <= curX) currentPointInd++;

        if (currentPointInd >= lineRend.positionCount - PointsPerGeneration / 2) GenerateTerrain(lineRend.GetPosition(lineRend.positionCount - 1));

        Vector2 a = lineRend.GetPosition(currentPointInd);
        Vector2 b = lineRend.GetPosition(currentPointInd + 1);
        float lerpVal = (curX - a.x) / (b.x - a.x);

        float groundHere = Mathf.Lerp(a.y, b.y, lerpVal);
        recAgent.Incline = (b.y - a.y) == 0 ? 0 : Mathf.Atan((b.y - a.y) / (b.x - a.x)) * Mathf.Rad2Deg;
        recAgent.GroundAtZero = groundHere - curX * (b.y - a.y) / DistancePerPoint;
    }

    private void GenerateTerrain(Vector2 firstPoint)
    {
        //prepare the line rend
        int indAdd;
        if (lineRend.positionCount < PointsPerGeneration) //first generation - just assign the points
        {
            lineRend.positionCount = PointsPerGeneration;
            indAdd = 0;
        }
        else if (lineRend.positionCount == PointsPerGeneration) //second generation - add the points after the existing ones
        {
            lineRend.positionCount = PointsPerGeneration * 2;
            indAdd = PointsPerGeneration;
        }
        else //third generation and beyond - move the points and add new ones at the end
        {
            for (int j = 0; j < PointsPerGeneration; j++)
            {
                lineRend.SetPosition(j, lineRend.GetPosition(j + PointsPerGeneration));
            }
            indAdd = PointsPerGeneration;
            currentPointInd -= PointsPerGeneration;
        }


        //generate the new points
        Vector2 pos = firstPoint;
        for (int i = 0; i < PointsPerGeneration; i++)
        {
            lineRend.SetPosition(i + indAdd, pos);

            terrainAngle = levelData.Random(Mathf.Clamp(terrainAngle - MaxAngleChange, -MaxAngle, MaxAngle), Mathf.Clamp(terrainAngle + MaxAngleChange, -MaxAngle, MaxAngle));
            pos.x += DistancePerPoint;
            pos.y += Mathf.Tan(Mathf.Deg2Rad * terrainAngle) * DistancePerPoint;
        }
    }
}
