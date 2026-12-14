using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using static CreatureSerializer;

public class PlaygroundController : MonoBehaviour
{
    public int Scale = 2;
    private float updateInterval = 1;
    public CameraController CameraController;
    public GameObject JumpController;

    private float timeLeft;
    private float accum;
    private int frames;
    private RecordedAgentController agent;
    private RecordedMovement step;
    private RecordedMovement jump;
    private float _input = 1;
    private bool jumping;
    private int horizControlInput;
    private int verticalControlInput;

    void Start()
    {
        int slot = TrainingData.SaveSlot;

        CreatureData data = GameSaveLoader.CurrentSave.Creatures[slot].UsableCreature;

        step = GameSaveLoader.CurrentSave.Creatures[slot].WalkingBest;
        jump = GameSaveLoader.CurrentSave.Creatures[slot].JumpingBest;
        if (jump == null) JumpController.SetActive(false);

        GameObject obj = new GameObject("player");
        UnpackData(data, obj.transform, false);
        AgentController controller = obj.GetComponent<AgentController>();
        agent = obj.GetComponent<RecordedAgentController>();

        controller.CameraController = CameraController;
        controller.CurState = AgentController.AIState.AnimationControlled;
        controller.Show();

        agent.Incline = 0;
        agent.GroundAtZero = -3.5f;
        agent.Initialize(step);
    }

    private void Update()
    {
        timeLeft -= Time.deltaTime;
        accum += Time.deltaTime;//accum += Time.timeScale / Time.deltaTime;
        ++frames;
        //scaleText.text = "x" + agent.PlayerSpeed;

        if (timeLeft <= 0.0)
        {
            var fps = frames / accum;//var fps = accum / frames;

            //fpsText.text = Mathf.RoundToInt(fps).ToString();

            timeLeft = updateInterval;
            accum = 0.0f;
            frames = 0;
        }

        float input = Input.GetAxisRaw("Horizontal");
        bool jumpInput = Input.GetButton("Jump");

        if (horizControlInput != 0) input = horizControlInput;
        if (verticalControlInput == 1) jumpInput = true;

        if (jumping && agent.Finished) jumping = false;

        //"XD; Ja kiedyœ chcia³em œrednik; Ale teraz nie; Bo; Chcê ju¿ koniec;" - The Mushroom 07/18/2022
        if (!jumping)
        {
            if (jumpInput && jump != null)
            {
                bool wasWalking = _input >= -1 && _input <= 1;
                agent.StartAStep(jump, _input < 0, wasWalking);
                jumping = true;
                if (wasWalking) _input *= 2;
            }
            else
            {
                if (input == -1)
                {
                    if (agent.Finished)
                    {
                        agent.StartAStep(step, true, _input != input);
                        _input = -1;
                    }
                }
                else if (input == 1)
                {
                    if (agent.Finished)
                    {
                        agent.StartAStep(step, false, _input != input);
                        _input = 1;
                    }
                }

                if (input == 0 || _input != input)
                {
                    agent.Halt();
                }
            }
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

    public void ChangeScale(string scale)
    {
        bool valid = Int32.TryParse(scale, out int _scale);
        if (valid)
        {
           // agent.PlayerSpeed = _scale;
        }
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0, LoadSceneMode.Single);
    }
}
