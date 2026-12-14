using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarbonUnlock : MonoBehaviour
{
    public GameObject CarbonShop;

    private void Start()
    {
        CarbonShop.SetActive(false);

        if (GameSaveLoader.BoughtPremium)
        {
            CarbonShop.SetActive(true);
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (GameSaveLoader.BoughtPremium)
        {
            CarbonShop.SetActive(true);
            Destroy(gameObject);
        }
    }
}
