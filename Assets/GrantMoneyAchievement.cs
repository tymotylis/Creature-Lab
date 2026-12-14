using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrantMoneyAchievement : MonoBehaviour
{
    public float UpdateDelay;

    public GameObject CarbonShop;
    public Transform LimbParent;
    public Transform PaintParent;
    public Transform PremadeParent;

    private float lastUpdate;

    void Update()
    {
        if (Time.time - lastUpdate >= UpdateDelay)
        {
            var limbWalls = LimbParent.GetComponentsInChildren<Paywall>();
            var paintWalls = PaintParent.GetComponentsInChildren<Paywall>();
            var premadeWalls = PremadeParent.GetComponentsInChildren<Paywall>();

            if (CarbonShop == null && limbWalls.Length == 0 && paintWalls.Length == 0 && premadeWalls.Length == 0)
            {
                GameSaveLoader.Manager.UnlockAchievement("CgkIqef9lMMMEAIQGA");
                Destroy(gameObject);
            }

            lastUpdate = Time.time;
        }

        
    }
}
