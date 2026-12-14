using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TierInitializer : MonoBehaviour
{
    public Transform[] Parents;
    public TorsoTier[] CorrespondingTiers;

    public string FolderName;
    public GameObject BuyElemPrefab;

    void Start()
    {
        //list all and divide appropriately

        List<TorsoInstance> torsos = new List<TorsoInstance>();
        foreach (var file in Resources.LoadAll(FolderName))
        {
            if (file is TorsoInstance)
            {
                torsos.Add((TorsoInstance)file);
            }
        }

        for (int i = 0; i < Parents.Length; i++)
        {
            Transform parent = Parents[i];
            TorsoTier tier = CorrespondingTiers[i];

            foreach(var torso in torsos)
            {
                if (tier == torso.Tier)
                {
                    GameObject instance = Instantiate(BuyElemPrefab);
                    instance.transform.parent = parent;
                    instance.GetComponent<RectTransform>().localScale = new Vector3(1, 1, 1);

                    instance.GetComponentInChildren<PartDragout>().TorsoInstance = torso;
                }
            }
        }
    }
}
