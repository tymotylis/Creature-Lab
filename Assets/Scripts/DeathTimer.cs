using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class DeathTimer : MonoBehaviour
{
    public RectTransform Fill;
    public GameObject PenaltyMarkPrefab;

    public UnityEvent OnDeplete;

    private Slider slider;
    private float maxVal;
    private float val;
    private bool set;

    private void Start()
    {
        slider = GetComponent<Slider>();
    }

    void Update()
    {
        if (!set) return;

        val -= Time.deltaTime;

        if (val <= 0)
        {
            val = 0;
            OnDeplete.Invoke();
            set = false;
        }

        slider.value = val / maxVal;
    }

    public void Set(float time, LevelBundle bundle, bool omitMarks = false)
    {
        val = maxVal = time;
        set = true;

        if (!omitMarks)
        {
            float totalScaledWidth = Fill.rect.width;

            int markWorth = RewardScaler.MarkWorth(bundle) * (GameSaveLoader.BoughtPremium ? (int)GameSaveLoader.PremiumMultiplier : 1);
            float markLength = RewardScaler.MarkLength(bundle);
            float curlength = 0;

            while (curlength < 1)
            {
                GameObject mark = Instantiate(PenaltyMarkPrefab, Fill);
                mark.GetComponent<RectTransform>().anchoredPosition = new Vector2(-totalScaledWidth / 2 + totalScaledWidth * curlength, 0);
                mark.GetComponentInChildren<TMP_Text>().text = "<sprite=1>" + markWorth;

                curlength += markLength;
            }
        }
    }

    public void ChangeVal(float time)
    {
        val += time;
        if (val >= maxVal) val = maxVal;
    }
}
