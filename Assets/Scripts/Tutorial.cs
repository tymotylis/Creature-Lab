using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class Tutorial : MonoBehaviour
{
    public TMP_Text textBox;
    public float timePerCharacter;
    public GameObject holder;
    public RectTransform barrier;
    public RectTransform maskedBarrier;

    public Button CharacterEditorButton;

    //agent references
    public AgentListController AgentList;
    public Button EvolveWalkingButton;
    public Button ExperimentsButton;
    public GameObject EvolveJumpingButton;

    //editor references
    public Button BuyTorsoButton;
    public Transform PaperGridParent;
    public Transform PartParent;
    public CharacterComposer Composer;
    public RectTransform ComposerCenter;
    public Button PartButton;
    public GameObject PartTab;
    public Button LeaveButton;

    //evolution references
    public GameObject DontPressButton;
    public GameObject ThatsEnoughButton;
    public Optimizer Optimizer;
    public CameraController CameraController;

    //game choice references
    public GameObject levelList;


    private bool buttonDown;
    private Button workingButton = null;
    private List<Behaviour> interactables = null;
    private int step = 0;
    private bool busy = false;
    private int tutorialInd;
    private PartDragout boughtTorso;
    private BasicTorso currentTorso;
    private Button unlockFirstLimb;
    private PartDragout boughtPart;
    private Button escapeButton;
    private bool startTutorial;
    private bool jumpTutorial;
    private bool gameExplanation;
    private bool dispatch;
    private bool initialized;

    private void Initialize()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        startTutorial = GameSaveLoader.ShopData.CurrentBundle == 0 && GameSaveLoader.ShopData.FinishedLevels.Count == 0 && currentScene != "Escape";
        jumpTutorial = currentScene == "AgentControl" && GameSaveLoader.ShopData.CurrentBundle <= 2;

        if (GameSaveLoader.ShopData != null && EvolveJumpingButton != null)
        {
            EvolveJumpingButton.SetActive(GameSaveLoader.ShopData.CurrentBundle >= 2);
        }

        if (!startTutorial && !PlayerPrefs.HasKey("dispatch") && currentScene == "AgentControl")
        {
            dispatch = true;
        }

        //jumpTutorial = currentScene == "AgentControl" && GameSaveLoader.Data.CurrentBundle == 2 && GameSaveLoader.Data.FinishedLevels.Count == 0 && transform.parent.name != "Main Canvas";

        if (currentScene != "AgentControl" && currentScene != "CharacterEditor" && currentScene != "TrainingGrounds")
        {
            if (!PlayerPrefs.HasKey(currentScene))
            {
                ExplainCurrentGame();
            }
        }

        initialized = true;
    }

    public void ExplainCurrentGame()
    {
        if (!busy)
        {
            Time.timeScale = 0;
            gameExplanation = true;
            holder.SetActive(true);
            StopHighlighting();

            string currentScene = SceneManager.GetActiveScene().name;

            if (currentScene == "Escape")
                StartCoroutine(Say("In this mini-experiment, you need to mash the run button to run faster and avoid the crushing boulder (Tap)"));
            else if (currentScene == "Balance")
                StartCoroutine(Say("In this mini-experiment, you need to balance the board to put as much fruit as you can into the corresponding barrels (Tap)"));
            else if (currentScene == "Climb")
                StartCoroutine(Say("In this mini-experiment, you need to climb up the ladders by jumping and avoid wandering droids (Tap)"));
            else if (currentScene == "Fishing")
                StartCoroutine(Say("In this mini-experiment, you need to press X to start fishing. More valuable fish swim deeper, but steer away to avoid them getting snatched away by bigger fish (Tap)"));
            else if (currentScene == "Catch")
                StartCoroutine(Say("In this mini-experiment, you need to catch falling fruit and avoid saws (Tap)"));
            else if (currentScene == "Jump rope")
                StartCoroutine(Say("In this mini-experiment, you need to jump over the penguins (Tap)"));
            else if (currentScene == "Shooter")
                StartCoroutine(Say("In this mini-experiment, you need to shoot the droids before they get you (Tap)"));
            else if (currentScene == "Statues")
                StartCoroutine(Say("In this mini-experiment, you need to move when the light is green, and freeze when it's yellow or red (Tap)"));
            else if (currentScene == "Volleyball")
                StartCoroutine(Say("In this mini-experiment, you need to use your body to bounce the ball back to the cannon's side (Tap)"));
            else if (currentScene == "Dungeon")
                StartCoroutine(Say("In this mini-experiment, you need to finish the dungeon whilst avoiding taking damage (Tap)"));

        }
    }

    private void Update()
    {
        if (!initialized)
        {
            if (GameSaveLoader.Manager.InitializationComplete)
                Initialize();
            else
                return;
        }

        if (!busy && startTutorial)
        {
            string currentScene = SceneManager.GetActiveScene().name;
            if (currentScene == "AgentControl" && !AgentList.Initialized) return;


            if (currentScene == "AgentControl" && !AgentList.HasCreature)
                //introduce the game and go to the editor
            {
                if (step == 0)
                {
                    PlayerPrefs.DeleteAll();
                    holder.SetActive(true);
                    StopHighlighting();
                    StartCoroutine(Say("Welcome to the Creature Laboratory! (Tap)"));
                }
                else if (step == 1)
                {
                    StartCoroutine(Say("Since the scientists are away, we can have some fun with the equipement. Let me show you around... (Tap)"));
                }
                else if (step == 2)
                {
                    StartCoroutine(Say("Before you start evolving, you need to build yourself a creature. Tap the middle of the screen", true));
                }
                else if (step == 3)
                {
                    HighlightInteractable(CharacterEditorButton);
                }
            }
            else if (currentScene == "CharacterEditor")
                //build the first creature and go back to the main menu
            {
                if (step == 0)
                {
                    holder.SetActive(true);
                    StopHighlighting();
                    StartCoroutine(Say("First, you need to buy yourself a torso. Press the \"Buy Random\" button", true));
                }
                else if (step == 1)
                {
                    HighlightInteractable(BuyTorsoButton);

                    foreach(var dragout in PaperGridParent.GetComponentsInChildren<PartDragout>())
                    {
                        if (dragout.PayWall == null)
                        {
                            boughtTorso = dragout;
                            step++;
                        }
                    }
                }
                else if (step == 2)
                {
                    StopHighlighting();
                    StartCoroutine(Say("After you buy every torso in a tier, you can go into the next one, with stronger torsos and more limbs... (Tap)"));
                }
                else if (step == 3)
                {
                    StartCoroutine(Say("That's a good one! Now drag it out into the middle", true));
                }
                else if (step == 4)
                {
                    if (Composer.DraggedPart.Item1 != null)
                    {
                        HighlightRect(ComposerCenter);
                    }
                    else
                    {
                        HighlightInteractable(boughtTorso);
                    }

                    if (Composer.CurrentBody.GetComponent<BasicTorso>() != null)
                    {
                        StopHighlighting();
                        step++;
                    }
                }
                else if (step == 5)
                {
                    StartCoroutine(Say("The torso is essential, but it won't go anywhere on its own. Go to the parts tab", true));
                }
                else if (step == 6)
                {
                    HighlightInteractable(PartButton);

                    if (PartTab.activeInHierarchy)
                    {
                        step++;
                        StopHighlighting();
                    }
                }
                else if (step == 7)
                {
                    StartCoroutine(Say("The first part is on me. Unlock it right now", true));
                    unlockFirstLimb = PartParent.GetChild(0).GetComponentInChildren<Button>();
                }
                else if (step == 8)
                {
                    if (unlockFirstLimb != null)
                    {
                        HighlightInteractable(unlockFirstLimb);
                    }
                    else
                    {
                        StopHighlighting();
                        step++;
                    }
                }
                else if (step == 9)
                {
                    StartCoroutine(Say("Now, drag the part somewhere on the torso. Watch out, your positioning will affect how well your creature can move. Do it twice", true));
                    boughtPart = PartParent.GetChild(0).GetComponentInChildren<PartDragout>();
                }
                else if (step == 10)
                {
                    if (Composer.DraggedPart.Item1 != null)
                    {
                        HighlightRect(ComposerCenter);
                    }
                    else
                    {
                        HighlightInteractable(boughtPart);
                    }

                    if (Composer.LimbCount == 2)
                    {
                        StopHighlighting();
                        step++;
                    }
                }
                else if (step == 11)
                {
                    StartCoroutine(Say("That will work. Press \"Finish editing\" to get back", true));
                }
                else if (step == 12)
                {
                    barrier.gameObject.SetActive(false);
                    maskedBarrier.gameObject.SetActive(false);
                    SwitchInteractables(true);
                    LeaveButton.interactable = Composer.LimbCount == 2;
                }
            }
            else if (currentScene == "AgentControl" && AgentList.HasCreature && !AgentList.HasWalking)
            //go to the walk evolution
            {
                if (step == 0)
                {
                    holder.SetActive(true);
                    StopHighlighting();
                    StartCoroutine(Say("Now that you have a valid creature, let's go to the evolution chamber", true));
                }
                else if (step == 1)
                {
                    HighlightInteractable(EvolveWalkingButton);
                }
            }
            else if (currentScene == "TrainingGrounds")
            {
                if (step == 0)
                {
                    holder.SetActive(true);
                    barrier.gameObject.SetActive(false);
                    maskedBarrier.gameObject.SetActive(false);
                    CameraController.Margin += new Vector2(0, 10);
                    DontPressButton.SetActive(false);
                    ThatsEnoughButton.SetActive(false);
                    StartCoroutine(Say("Here you can see your creature evolve the ability to walk. You might need to be a little patient here... (Tap)"));
                }
                else if (step == 1)
                {
                    StartCoroutine(Say("If you hate waiting, there are premade and pretrained creatures in the shop (Please wait)", true));
                }
                else if (step == 2)
                {
                    if (Optimizer.TopSpeed >= 1f)
                        StartCoroutine(Say("This should be enough for the first couple of experiments. Press \"Enough\" whenever you're ready", true));
                }
                else if (step == 3)
                {
                    ThatsEnoughButton.SetActive(true);
                }
            }
            else if (currentScene == "AgentControl")
            {
                if (transform.parent.name == "Main Canvas")
                {
                    if (step == 0)
                    {
                        holder.SetActive(true);
                        StopHighlighting();
                        StartCoroutine(Say("We are ready to start experimenting. Press this button", true));
                    }
                    else if (step == 1)
                    {
                        HighlightInteractable(ExperimentsButton);
                    }
                }
                else
                {
                    if (step == 0)
                    {
                        holder.SetActive(true);
                        StopHighlighting();
                        StartCoroutine(Say("Here, you can test out your creature and earn some DNA points to make it better... (Tap)"));
                    }
                    else if (step == 1)
                    {
                        StartCoroutine(Say("Let's try out \"Escape\"", true));
                        escapeButton = levelList.GetComponentInChildren<LevelChoice>().PlayButton;
                    }
                    else if (step == 2)
                    {
                        HighlightInteractable(escapeButton);
                    }
                }
            }
        }

        if (!busy && jumpTutorial)
        {
            string currentScene = SceneManager.GetActiveScene().name;

            if (currentScene == "AgentControl" && GameSaveLoader.ShopData.CurrentBundle == 2 && GameSaveLoader.ShopData.FinishedLevels.Count == 0 && transform.parent.name != "Main Canvas")
            {
                if (step == 0)
                {
                    holder.SetActive(true);
                    StopHighlighting();
                    StartCoroutine(Say("This next levels require you to evolve jumping first, as inditicated by the icons on the list (Tap)"));
                }
                else if (step == 1)
                {
                    holder.SetActive(false);
                    SwitchInteractables(true);
                    jumpTutorial = false;
                    step++;
                    EvolveJumpingButton.SetActive(true);

                    GameSaveLoader.Manager.UnlockAchievement("CgkIqef9lMMMEAIQAw");
                }
            }
            
        }

        if (gameExplanation)
        {
            Time.timeScale = 0;

            if (!busy)
            {
                string currentScene = SceneManager.GetActiveScene().name;

                if (currentScene == "Dungeon")
                {
                    if (step == 1)
                    {
                        StartCoroutine(Say("Step back to avoid crushers... (Tap)"));
                    }
                    else if (step == 2)
                    {
                        StartCoroutine(Say("Time your movement to get through saws... (Tap)"));

                    }
                    else if (step == 3)
                    {
                        StartCoroutine(Say("Jump up when the timer reaches zero to avoid spikes... (Tap)"));

                    }
                    else if (step == 4)
                    {
                        StartCoroutine(Say("Mash the controller to rid yourself of cobwebs (Tap)"));
                    }
                    else if (step == 5)
                    {
                        holder.SetActive(false);
                        SwitchInteractables(true);
                        gameExplanation = false;
                        step = 0;
                        Time.timeScale = 1;
                        PlayerPrefs.SetInt(SceneManager.GetActiveScene().name, 1);
                    }
                }
                else
                {
                    if (step == 1)
                    {
                        holder.SetActive(false);
                        SwitchInteractables(true);
                        gameExplanation = false;
                        step = 0;
                        Time.timeScale = 1;
                        PlayerPrefs.SetInt(SceneManager.GetActiveScene().name, 1);
                    }
                }
            }
        }

        if (!busy && dispatch)
        {
            if (step == 0)
            {
                holder.SetActive(true);
                StopHighlighting();

                StartCoroutine(Say("You're on you own now... (Tap)"));
            }
            else if (step == 1)
            {
                StartCoroutine(Say("There are many experiments for you to discover... (Tap)"));

            }
            else if (step == 2)
            {
                StartCoroutine(Say("If they get too hard, you can always buy better parts and spend time evolving (Tap)"));
            }
            else if (step == 3)
            {
                holder.SetActive(false);
                SwitchInteractables(true);
                PlayerPrefs.SetInt("dispatch", 1);
                step++;
            }
        }
 
        if (Input.GetMouseButtonDown(0))
            buttonDown = true;
        else
            buttonDown = false;
    }


    private IEnumerator Say(string text, bool hang = false, float speed = 1)
    {
        busy = true;

        textBox.text = "";

        float startTime = Time.realtimeSinceStartup;
        int charactersShown = 0;
        int charactersTotal = text.Length;

        do
        {
            if (buttonDown)
            {
                charactersShown = charactersTotal;
            }
            else
            {
                charactersShown = Mathf.FloorToInt((Time.realtimeSinceStartup - startTime) / timePerCharacter);
                if (charactersShown > charactersTotal) charactersShown = charactersTotal;
            }

            textBox.text = text.Substring(0, charactersShown) + "<color=#0000>" + text.Substring(charactersShown, text.Length - charactersShown);

            yield return new WaitForEndOfFrame();
        } while (charactersShown < charactersTotal);


        if (!hang)
        {
            yield return new WaitUntil(() => !Input.GetMouseButton(0));
            yield return new WaitUntil(() => Input.GetMouseButton(0));
        }
        
        step++;
        busy = false;
        buttonDown = false;

        //holder.SetActive(false);
    }

    private void HighlightInteractable(Behaviour interactable)
    {
        StopHighlighting();
        HighlightRect(interactable.GetComponent<RectTransform>());
        interactable.enabled = true;
    }

    private void HighlightRect(RectTransform rect)
    {
        maskedBarrier.gameObject.SetActive(true);
        barrier.gameObject.SetActive(false);

        maskedBarrier.position = rect.position;
        maskedBarrier.anchoredPosition += rect.rect.center;
        maskedBarrier.sizeDelta = rect.rect.size * (10000/256) * 2;
    }

    private void StopHighlighting()
    {
        SwitchInteractables(false);
        maskedBarrier.gameObject.SetActive(false);
        barrier.gameObject.SetActive(true);
    }

    private void SwitchInteractables(bool on)
    {
        if (interactables == null)
        {
            List<GameObject> rootObjectsInScene = new List<GameObject>();
            Scene scene = SceneManager.GetActiveScene();
            scene.GetRootGameObjects(rootObjectsInScene);

            interactables = new List<Behaviour>();

            for(int i = 0; i < rootObjectsInScene.Count; i++)
            {
                foreach (var button in rootObjectsInScene[i].GetComponentsInChildren<Button>(true)) interactables.Add(button);
                foreach (var dragout in rootObjectsInScene[i].GetComponentsInChildren<PartDragout>(true)) interactables.Add(dragout);
                foreach (var scroll in rootObjectsInScene[i].GetComponentsInChildren<ScrollRect>(true)) interactables.Add(scroll);
            }

            
        }

        foreach(var inter in interactables)
        {
            if (inter != null)
            {
                inter.enabled = on;
            }
        }
    }
}
