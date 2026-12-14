using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BuyRandomScipt : MonoBehaviour
{
    public string Tag;
    public TorsoTier Tier;
    public GameObject Blockade;

    public Transform ListParent;
    public TMP_Text PriceText;

    private int shopItems;
    private bool[] status;
    private int currentPrice;
    private bool open;
    private TMP_Text buttonText;
    private Image buttonImage;

    private void Start()
    {
        shopItems = ListParent.childCount;
        status = new bool[shopItems];

        buttonText = GetComponentInChildren<TMP_Text>();
        buttonImage = GetComponent<Image>();

        if (Blockade == null) Open();
        else
        {
            PriceText.text = "";
            buttonImage.enabled = false;
            buttonText.text = "Buy out the previous tier first";
        }

    }

    private void Update()
    {
        if (Blockade == null && !open) Open();
    }

    public void TryToBuy()
    {
        if (open)
        {
            List<int> notBought = new List<int>();

            for (int i = 0; i < shopItems; i++)
            {
                if (!status[i]) notBought.Add(i);
            }

            if (notBought.Count > 0)
            {
                int buyInd = Random.Range(0, notBought.Count);
                string buyTag = Tag + notBought[buyInd];

                bool success = GameSaveLoader.BuySomething((notBought.Count == shopItems && Tier.Price == 50) ? 0 : Tier.Price, buyTag);
                if (success)
                {
                    status[notBought[buyInd]] = true;
                    Destroy(ListParent.GetChild(notBought[buyInd]).GetChild(1).gameObject);
                    PriceText.text = "<sprite=1>" + Tier.Price.ToString();

                    if (notBought.Count == 1) Destroy(transform.parent.gameObject);
                }
            }
        }
    }

    private void Open()
    {
        buttonImage.enabled = true;
        buttonText.text = "Buy Random";

        int boughtThings = 0;
        for (int i = 0; i < shopItems; i++)
        {
            status[i] = GameSaveLoader.ShopData.BoughtShit.Contains(Tag + i);
            if (status[i])
            {
                DestroyImmediate(ListParent.GetChild(i).GetChild(1).gameObject);
                boughtThings++;
            }
        }
        if (boughtThings == shopItems) Destroy(transform.parent.gameObject);

        PriceText.text = "<sprite=1>" + Tier.Price.ToString();
        if (boughtThings == 0 && Tier.Price == 20) PriceText.text = "<sprite=1>" + 0.ToString();

        open = true;
    }
}
