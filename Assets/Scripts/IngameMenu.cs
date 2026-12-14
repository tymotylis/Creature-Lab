using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class IngameMenu : MonoBehaviour
{
    public bool SkipLeaveConfirmation;

    public GameObject PauseButton;
    public GameObject PauseScreen;
    public GameObject DeathScreen;
    //public GameObject ExplanationScreen;
    public GameObject WinScreen;
    public GameObject LeaveConfirmationScreen;
    public TMP_Text WinReward;
    //public Text AccomplishmentMessege;

    private State state;

    private void Start()
    {
        state = State.Explanation;
        Game();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (state == State.Gaming)
            {
                Pause();
            }
            else if (state == State.Death)
            {
                BackToMenu();
            }
            else if (state == State.Pause)
            {
                if (LeaveConfirmationScreen.activeInHierarchy)
                {
                    Application.Quit();
                }
                else
                {
                    TryToLeave();
                }
            }
            else if (state == State.Won)
            {
                BackToMenu();
            }
            else
            {
                Application.Quit();
            }
        }
    }

    private enum State { Explanation, Gaming, Pause, Death, Won }

    public void Explanation()
    {
        if (state != State.Explanation && state != State.Pause) return;

        PauseButton.SetActive(true);
        //ExplanationScreen.SetActive(false);
        PauseScreen.SetActive(false);
        DeathScreen.SetActive(false);

        GameObject.Find("Tutorial").GetComponent<Tutorial>().ExplainCurrentGame();

        state = State.Gaming;
    }


    public void Game()
    {
        if (state != State.Explanation && state != State.Pause && state != State.Gaming) return;

        Time.timeScale = 1;
        PauseButton.SetActive(true);
        //ExplanationScreen.SetActive(false);
        PauseScreen.SetActive(false);
        DeathScreen.SetActive(false);

        state = State.Gaming;
    }

    public void Pause()
    {
        if (state != State.Gaming) return;

        Time.timeScale = 0;
        PauseButton.SetActive(false);
       // ExplanationScreen.SetActive(false);
        PauseScreen.SetActive(true);
        DeathScreen.SetActive(false);

        state = State.Pause;
    }

    public void Death()
    {
        if (state == State.Won) return;

        Time.timeScale = 0;
        PauseButton.SetActive(false);
        //ExplanationScreen.SetActive(false);
        PauseScreen.SetActive(false);
        DeathScreen.SetActive(true);

        state = State.Death;
    }

    public void Win((int, int) reward, string messege)
    {
        if (state == State.Death) return;

        Time.timeScale = 0;
        PauseButton.SetActive(false);
        //ExplanationScreen.SetActive(false);
        PauseScreen.SetActive(false);
        DeathScreen.SetActive(false);
        WinScreen.SetActive(true);

        float multi = (GameSaveLoader.BoughtPremium ? GameSaveLoader.PremiumMultiplier : 1);
        WinReward.text = string.Format("<sprite=1>+{0}/{1}", reward.Item1 * multi, reward.Item2 * multi);
        //AccomplishmentMessege.text = messege;

        state = State.Won;
    }

    public void TryToLeave()
    {
        if (SkipLeaveConfirmation) BackToMenu();
        else LeaveConfirmationScreen.SetActive(true);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0, LoadSceneMode.Single);
    }

    public void ReloadScene()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
    }
}
