using System.Collections;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelListInitializer : MonoBehaviour
{
    [System.Serializable]
    public class LevelListOption
    {
        public string LevelDataName;
        public string VisibleName;
        public Sprite VisibleSprite;
    }

    public float[] skipPriceMultiplier;

    public LevelBundle[] Bundles;
    public LevelListOption[] Options;

    public LevelChoice Expanded { get; set; }
    public int CurrentSkipPrice { get { return currentSkipPrice; } }

    public GameObject OptionPrefab;
    public TMP_Text TitleText;
    public AdPlaceholder AdPlaceholder;
    public GameObject FinishBundlePrefab;

    private int currentSkipPrice;
    private LevelBundle bundle = null;

    void Start()
    {
        ReloadList();
    }

    private void OnEnable()
    {
        ReloadList();
    }

    public void ReloadList()
    {
        //clear the list
        for (int i = 1; i < transform.childCount; i++)
        {
            Destroy(transform.GetChild(i).gameObject);
        }

        //choose the correct bundle
        int bundleInd = GameSaveLoader.ShopData.CurrentBundle;

        if (bundleInd < Bundles.Length) //scripted bundle
        {
            bundle = Bundles[bundleInd];
        }
        else //generate the bundle
        {
            List<(int, LevelData)> dateList = new List<(int, LevelData)>();
            dateList.Add((1, new BalanceLevelData()));
            dateList.Add((0, new CatchLevelData()));
            dateList.Add((2, new ClimbLevelData()));
            dateList.Add((2, new DungeonLevelData()));
            dateList.Add((0, new EscapeLevelData()));
            dateList.Add((1, new FishingLevelData()));
            dateList.Add((-1, new JumpRopeLevelData()));
            dateList.Add((1, new ShooterLevelData()));
            dateList.Add((0, new StatuesLevelData()));
            dateList.Add((1, new VolleyballLevelData()));

            for (int i = Bundles.Length; i <= bundleInd; i++)
            {
                float maxDifficulty = 0.7f;
                float startDifficulty = 0.05f;

                float difficulty = ((i - 3) / 96.0f) * (maxDifficulty - startDifficulty) + startDifficulty;
                if (difficulty > 0.99f) difficulty = 0.99f;

                bundle = LevelGenerator.GenerateBundle(i, dateList, difficulty);
            }
        }

        //instantiate level prefabs and give them data
        bool somethingExpanded = false;
        float multiplier = GameSaveLoader.ShopData.SkippedLevelCount >= skipPriceMultiplier.Length ? skipPriceMultiplier.Last() : skipPriceMultiplier[GameSaveLoader.ShopData.SkippedLevelCount];

        if (multiplier == -1) currentSkipPrice = -1;
        else currentSkipPrice = Mathf.CeilToInt(bundle.Reward * (GameSaveLoader.BoughtPremium ? GameSaveLoader.PremiumMultiplier : 1) * multiplier);// Mathf.CeilToInt(0.5f * bundle.Reward);

        int reward = bundle.Reward * (GameSaveLoader.BoughtPremium ? (int)GameSaveLoader.PremiumMultiplier : 1);
        TitleText.text = string.Format("Experiment {0}/100  <sprite=1>{1}", bundleInd + 1, reward);

        //instantiate level choices
        for (int i = 0; i < bundle.Levels.Length; i++)
        {
            bool finished = GameSaveLoader.ShopData.FinishedLevels.Contains(i);

            LevelData levelData = bundle.Levels[i];
            GameObject onTheList = Instantiate(OptionPrefab, transform);

            LevelChoice levelChoice = onTheList.GetComponent<LevelChoice>();
            LevelListOption option = Options.Where(x => x.LevelDataName == levelData.GetType().ToString()).Single();
            levelChoice.Initialize(levelData, i, bundle, this, option, currentSkipPrice, bundle.NoSkipping, finished);

            /*if (finished) onTheList.GetComponentInChildren<Button>().interactable = false;
            else if (true)//(!somethingExpanded)
            {
                levelChoice.Expand();
                somethingExpanded = true;
            }*/
        }

        //instnatiate finish confirmation if applicable
        if (GameSaveLoader.ShopData.FinishedLevels.Count == bundle.Levels.Length)
        {
            if (GameSaveLoader.ShopData.SkippedLevelCount == bundle.Levels.Length)
            {
                GameSaveLoader.Manager.UnlockAchievement("CgkIqef9lMMMEAIQFw");
            }

            GameObject onTheList = Instantiate(FinishBundlePrefab, transform);
            onTheList.GetComponentInChildren<Button>().onClick.AddListener(WinBundle);
        }
    }

    public void WinBundle()
    {
        GameSaveLoader.WinBundle(bundle);
        ReloadList();

        GameSaveLoader.Manager.ExperimentProgress(GameSaveLoader.ShopData.CurrentBundle);
    }
}
