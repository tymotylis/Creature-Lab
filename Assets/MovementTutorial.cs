using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementTutorial : MonoBehaviour
{
    public GameObject TutorialObj;

    private float startTime;

    private const float reminderTime = 5;

    void Start()
    {
        if (!PlayerPrefs.HasKey("MovementTutorial"))
        {
            TutorialObj.SetActive(true);
            startTime = Time.time;
        }
        else
        {
            Destroy(this);
        }
    }

    void Update()
    {
        if (TutorialObj.activeInHierarchy && Time.time > startTime + reminderTime)
        {
            TutorialObj.SetActive(false);
            Destroy(this);

            PlayerPrefs.SetInt("MovementTutorial", 1);
        }
    }
}
