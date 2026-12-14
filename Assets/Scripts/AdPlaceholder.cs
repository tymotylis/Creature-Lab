using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AdPlaceholder : MonoBehaviour
{
    public int AdTime;

    public LevelListInitializer Initializer;
    public Text Timer;

    private GameObject VisiblePart;

    private void Start()
    {
        VisiblePart = transform.GetChild(0).gameObject;
    }

    public void AdToSkip(int ind, LevelBundle bundle)
    {
        StartCoroutine(WatchTheAd(ind, bundle));
    }

    private IEnumerator WatchTheAd(int ind, LevelBundle bundle)
    {
        VisiblePart.SetActive(true);

        for (int time = AdTime; time > 0; time--)
        {
            Timer.text = time.ToString();

            yield return new WaitForSeconds(1);
        }

        VisiblePart.SetActive(false);

        GameSaveLoader.FinishLevel(ind, bundle, 0, true);
        Initializer.ReloadList();
    }
}
