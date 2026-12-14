using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MoneyIndicator : MonoBehaviour
{
    public PremiumOffer PremiumOffer;

    private TMP_Text text;

    public void RemindOfOffer()
    {
        PremiumOffer.Show();
    }

    private void OnEnable()
    {
        text = GetComponent<TMP_Text>();
        GameSaveLoader.MoneyIndicator = this;
    }

    private void Update()
    {
        int spriteId = 2;

        if (!GameSaveLoader.BoughtPremium)
        {
            if (Time.time % 4 <= 2)
            {
                spriteId = 5;
            }
            else
            {
                spriteId = 2;
            }
        }

        text.text = string.Format("<sprite=1>{0}<sprite={1}>", GameSaveLoader.ShopData.Money.ToString(), spriteId);
    }

}
