using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;



public class PartDragout : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public Color NormalColor;
    public Color HighlitedColor;
    public Color DraggedColor;
    public GameObject PartPrefab;
    public TorsoInstance TorsoInstance;
    public GameObject PayWall;
    public Image Image;


    public (Sprite, Color) PaintData { get; set; }

    private PartType type;
    private ScrollRect scroll;
    private CharacterComposer characterComposer;


    //public KnobController CurrentKnob { get; set; }

    private bool dragged = false;
    private bool mouseOver = false;
    private Transform partInstance;

    void Start()
    {
        scroll = GetComponentInParent<ScrollRect>();
        characterComposer = GameObject.FindObjectOfType<CharacterComposer>();

        if (Image == null)
            Image = GetComponent<Image>();

        if (PartPrefab != null && PartPrefab.GetComponent<BodyPart>() != null)
            type = PartPrefab.GetComponent<BodyPart>().Type;
        else if (PartPrefab != null && PartPrefab.GetComponent<PaintBucket>() != null)
            type = PartType.Paint;
        else
        {
            type = PartType.Torso;
            Image.sprite = TorsoInstance.Sprite;
            Image.color = TorsoInstance.DefaultColor;
        }

        NormalColor = Image.color;
    }

    void Update()
    {
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (PayWall != null || !enabled) return;

        if (!dragged)
            Image.color = HighlitedColor;
        mouseOver = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (PayWall != null || !enabled) return;

        if (!dragged)
            Image.color = NormalColor;
        mouseOver = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (PayWall != null || !enabled) return;

        Image.color = DraggedColor;
        dragged = true;

        if (scroll != null)
            scroll.enabled = false;
        if (PartPrefab != null)
        {
            partInstance = Instantiate(PartPrefab).transform;

            foreach (var rig in partInstance.GetComponentsInChildren<Rigidbody2D>())
                rig.bodyType = RigidbodyType2D.Static;

            characterComposer.DraggedPart = (partInstance.gameObject, type);

            if (type == PartType.FrontLimb)
            {
                characterComposer.State = ComposerState.DraggingPart;

                DraggablePart dragout = partInstance.gameObject.AddComponent<DraggablePart>();
                dragout.characterComposer = characterComposer;
                dragout.Dragged = true;
            }
            else if (type == PartType.Paint)
            {
                PaintBucket bucket = partInstance.GetComponent<PaintBucket>();

                characterComposer.State = ComposerState.Painting;
                characterComposer.CurrentBucket = bucket;
                if (PaintData.Item1 != null) bucket.Sprite = PaintData.Item1;
                bucket.Color = PaintData.Item2;

                //
            }
        }
        else if (TorsoInstance != null)
        {
            partInstance = Instantiate(TorsoInstance.PrefabRig).transform;
            foreach (var rig in partInstance.GetComponentsInChildren<Rigidbody2D>())
                rig.bodyType = RigidbodyType2D.Static;

            SpriteRenderer rend = partInstance.GetComponent<SpriteRenderer>();
            rend.sprite = TorsoInstance.Sprite;
            rend.color = TorsoInstance.DefaultColor;
            BasicTorso basicTorso = partInstance.GetComponent<BasicTorso>();
            basicTorso.StrengthMultiplier = TorsoInstance.Tier.StrengthMultiplier;
            basicTorso.MaxLimbs = TorsoInstance.Tier.MaxLimbs;
            basicTorso.OriginalSprite = TorsoInstance.Sprite;
            characterComposer.DraggedPart = (partInstance.gameObject, type);
            characterComposer.State = ComposerState.DraggingTorso;

        }
        else
        {
            Debug.LogError("No prefab on the dragout!");
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (PayWall != null || !enabled) return;

        if (mouseOver)
            Image.color = HighlitedColor;
        else
            Image.color = NormalColor;

        if (scroll != null)
            scroll.enabled = true;
        dragged = false;

        if (partInstance != null)
        {
            if (type == PartType.Torso)
            {
                characterComposer.DraggedPart = (null, PartType.BackLimb);
                characterComposer.State = ComposerState.Idle;

                if (characterComposer.InTorsoRange)
                {
                    characterComposer.AttachBody(partInstance.gameObject, TorsoInstance.PrefabRig);
                }
                else
                {
                    Destroy(partInstance.gameObject);
                }
            }
        }
    }
}
