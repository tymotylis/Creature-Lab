using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Paywall : MonoBehaviour
{
    public int Price;
    public string Tag;
    public Button ButtonToLock;

    public TMP_Text PriceText;

    void Start()
    {
        PriceText.text = "<sprite=1>" + Price.ToString();

        bool boughtAlready = GameSaveLoader.ShopData.BoughtShit.Contains(Tag);
        if (boughtAlready) Destroy(gameObject);

        if (ButtonToLock != null) ButtonToLock.interactable = false;
    }

    private void OnDestroy()
    {
        if (ButtonToLock != null) ButtonToLock.interactable = true;
    }

    public void TryToBuy()
    {
        if (GameSaveLoader.BuySomething(Price, Tag)) Destroy(gameObject);
    }
}
