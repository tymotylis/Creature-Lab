using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PaintMenuInitializer : MonoBehaviour
{
    public GameObject MenuList;
    public GameObject MenuElemPrefab;
    public GameObject PaintBucketPrefab;

    public ScrollRect Scroll;
    public CharacterComposer CharacterComposer;
    public string FolderName;


    void Start()
    {
        //Debug.Log(Application.dataPath);

        RectTransform parentTrans = MenuList.GetComponent<RectTransform>();
        int height = -5;
        List<Paint> paints = new List<Paint>();

        foreach (var file in Resources.LoadAll(FolderName))
        {
            if (file is Paint)
            {
                paints.Add((Paint)file);

            }
        }

        paints = paints.OrderBy(s => s.Order).ToList();

        foreach (var paint in paints)
        {
            RectTransform trans = Instantiate(MenuElemPrefab, MenuList.transform).GetComponent<RectTransform>();
            trans.anchoredPosition = new Vector2(trans.anchoredPosition.x, height);
            TMP_Text text = trans.gameObject.GetComponentInChildren<TMP_Text>();

            Paywall paywall = trans.GetComponentInChildren<Paywall>();
            if (paint.Price == 0) Destroy(paywall.gameObject);
            else if (paywall != null)
            {
                paywall.Tag = paint.name;
                paywall.Price = (int)paint.Price;
            }

            Image img = trans.GetChild(0).GetChild(0).GetComponent<Image>();
            img.sprite = paint.Sprite;
            img.color = paint.Color;
            text.text = paint.name;

            height -= 33;
            parentTrans.sizeDelta = new Vector2(parentTrans.sizeDelta.x, Mathf.Max(parentTrans.sizeDelta.y, Mathf.Abs(height)));

            //
            PartDragout dragout = trans.GetComponent<PartDragout>();

            dragout.PartPrefab = PaintBucketPrefab;

            dragout.PaintData = (paint.Sprite == null ? null : paint.Sprite, paint.Color);
        }
    }

    void Update()
    {
        
    }
}
