using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayGamesPanel : MonoBehaviour
{
    public TMP_Text playGamesImage;
    public TMP_Text achievementImage;
    public TMP_Text leaderboardImage;

    private void Update()
    {
        playGamesImage.text = string.Format("<sprite={0}>", GameSaveLoader.Manager.ConnectedToPlayGames ? 12 : 11);
        achievementImage.text = string.Format("<sprite={0}>", GameSaveLoader.Manager.ConnectedToPlayGames ? 7 : 8);
        leaderboardImage.text = string.Format("<sprite={0}>", GameSaveLoader.Manager.ConnectedToPlayGames ? 9 : 10);
    }

    public void PlayGamesButton()
    {
        GameSaveLoader.Manager.PlayGamesButton();
    }

    public void LeaderboardButton()
    {
        if (GameSaveLoader.Manager.ConnectedToPlayGames)
        {
            Social.ShowLeaderboardUI();
        }
        else
        {
            GameSaveLoader.Pinger.Ping("Play Games services not connected");
        }
    }

    public void AchievementButton()
    {
        if (GameSaveLoader.Manager.ConnectedToPlayGames)
        {
            Social.ShowAchievementsUI();
        }
        else
        {
            GameSaveLoader.Pinger.Ping("Play Games services not connected");
        }
    }
}
