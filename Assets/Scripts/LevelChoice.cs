using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Advertisements;
using static LevelListInitializer;

public class LevelChoice : MonoBehaviour, IUnityAdsShowListener
{
    public TMP_Text SkipText;
    public GameObject SkipObject;
    public Button PlayButton;
    public Button SkipButton;

    private LevelData levelData;
    private int indInBundle;
    private LevelListInitializer levelListInitializer;
    private LevelBundle bundle;
    private ServiceManager serviceManager;

    private AgentListController agentListController;

    public void Initialize(LevelData levelData, int indInBundle, LevelBundle bundle, LevelListInitializer levelListInitializer, LevelListOption option, int skipPrice, bool dontAllowSkips, bool finished)
    {
        this.levelData = levelData;
        this.indInBundle = indInBundle;
        this.bundle = bundle;
        this.levelListInitializer = levelListInitializer;

        if (dontAllowSkips) SkipObject.SetActive(false);
        agentListController = Object.FindObjectOfType<AgentListController>();

        serviceManager = GameSaveLoader.Manager;

        if (skipPrice == -1)
        {
            SkipText.text = "Skip (Free)";
        }
        else
        {
            SkipText.text = "Skip (<sprite=1>" + skipPrice + ")";
        }

        GetComponentInChildren<Image>().sprite = option.VisibleSprite;
        GetComponentInChildren<TMP_Text>().text = option.VisibleName;

        if ((levelData is DungeonLevelData && !((DungeonLevelData)levelData).NoSpikes) || (!(levelData is DungeonLevelData) && levelData.RequireJumping)) GetComponentInChildren<TMP_Text>().text += "<sprite=6>";

        if (finished)
        {
            foreach (var button in GetComponentsInChildren<Button>()) button.interactable = false;
            foreach (var text in GetComponentsInChildren<TMP_Text>()) text.text = "<s>" + text.text;
            //transform.GetChild(1).gameObject.SetActive(false);
        }
        else
        {

            //transform.GetChild(1).gameObject.SetActive(true);
            //levelListInitializer.Expanded = this;

            //LayoutRebuilder.ForceRebuildLayoutImmediate(levelListInitializer.GetComponent<RectTransform>());
        }
    }

    public void SkipLevel()
    {
        if (levelListInitializer.CurrentSkipPrice == -1)
        {
            if (!GameSaveLoader.BoughtPremium)
            {
                if (serviceManager.RewardAdReady)
                {
                    serviceManager.ShowRewardedAd(this);
                }
                else
                {
                    GameSaveLoader.Pinger.Ping("Ad not ready yet");
                }
            }
            else
            {
                GameSaveLoader.FinishLevel(indInBundle, bundle, 0, true);
                levelListInitializer.ReloadList();
            }
        }
        else
        {
            bool success = GameSaveLoader.FinishLevel(indInBundle, bundle, levelListInitializer.CurrentSkipPrice, true);
            if (success) levelListInitializer.ReloadList();
        }
    }


    public void OnUnityAdsShowComplete(string adUnitId, UnityAdsShowCompletionState showCompletionState)
    {
        if (showCompletionState.Equals(UnityAdsShowCompletionState.COMPLETED))
        {
            GameSaveLoader.FinishLevel(indInBundle, bundle, 0, true);
            levelListInitializer.ReloadList();
        }
    }

    public void OnUnityAdsShowFailure(string adUnitId, UnityAdsShowError error, string message)
    {
        GameSaveLoader.Pinger.Ping("Ad show failed (" + message + ")");
    }


    public void LaunchLeveL()
    {
        if (!agentListController.HasCreature)
        {
            GameSaveLoader.Pinger.Ping("No creature built!");
            return;
        }

        if (levelData is DungeonLevelData)
        {
            if (!agentListController.HasWalking)
            {
                GameSaveLoader.Pinger.Ping("No Walk evolved!");
                return;
            }
            if (!((DungeonLevelData)levelData).NoSpikes && !agentListController.HasJumping)
            {
                GameSaveLoader.Pinger.Ping("No Jump evolved!");
                return;
            }
        }
        else
        {
            if (levelData.RequireWalking && !agentListController.HasWalking)
            {
                GameSaveLoader.Pinger.Ping("No Walk evolved!");
                return;
            }
            if (levelData.RequireJumping && !agentListController.HasJumping)
            {
                GameSaveLoader.Pinger.Ping("No Jump evolved!");
                return;
            }
        }

        levelData.LoadLeveL(indInBundle, bundle);
    }

    public void OnUnityAdsShowStart(string placementId)
    {
    }

    public void OnUnityAdsShowClick(string placementId)
    {
    }
}
