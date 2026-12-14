using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BackButtonHandler : MonoBehaviour
{
    public GameObject GameCanvas;
    public GameObject MainCanvas;
    public GameObject ModelHolder;

    public Button SaveButton;
    public GameObject SaveWarning;
    public CharacterComposer Composer;


    public enum BackButtonHandlerType { None, MainMenu, CharacterEditor }

    private BackButtonHandlerType Type;

    private void Start()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "AgentControl") Type = BackButtonHandlerType.MainMenu;
        else if (sceneName == "CharacterEditor") Type = BackButtonHandlerType.CharacterEditor;
        else Type = BackButtonHandlerType.None;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Type == BackButtonHandlerType.MainMenu)
            {
                if (GameCanvas.activeInHierarchy)
                {
                    GameCanvas.SetActive(false);
                    MainCanvas.SetActive(true);
                    ModelHolder.SetActive(true);
                }
                else
                {
                    Application.Quit();
                }
            }
            else if (Type == BackButtonHandlerType.CharacterEditor)
            {
                if (!SaveWarning.activeInHierarchy)
                {
                    if (SaveButton.interactable)
                    {
                        Composer.SaveWarning();
                    }
                    else
                    {
                        Application.Quit();
                    }
                }
                else
                {
                    Application.Quit();
                }
            }
        }
            
    }
}
