using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DraggablePart : MonoBehaviour
{
    public CharacterComposer characterComposer;

    //public KnobController CurrentKnob { get; set; }
    public PartDragout SampleDragout { get; set; }
    public PartType Type { get { return type; } }
    public bool Dragged { get; set; }
    public bool OnTorso { get { return onTorso; } set { onTorso = value; } }


    private bool mouseOver = false;
    private SpriteRenderer[] spriteRenderers;
    private Color[] normalColors;
    private Collider2D[] colliders;
    [SerializeField, HideInInspector]
    private PartType type;
    [SerializeField, HideInInspector]
    private ComposerHandle dragHandle;
    [SerializeField, HideInInspector]
    private ComposerHandle rotateHandle;
    [SerializeField, HideInInspector]
    private int connectedVertexInd = -1;
    [SerializeField, HideInInspector]
    private Vector3 startOffset;
    [SerializeField, HideInInspector]
    private Quaternion startRotation;
    [SerializeField, HideInInspector]
    private Quaternion RotationBase;
    private Color destroyColor;
    private bool destroyColors;
    private bool onTorso;


    void Start()
    {
        if (RotationBase.x == 0 && RotationBase.y == 0 && RotationBase.z == 0 && RotationBase.w == 0)
        {
            RotationBase = Quaternion.identity;
        }

        destroyColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);

        //
        if (dragHandle == null)
        {
            GameObject dragHandlePrefab = (GameObject)Resources.Load("AutoPrefabs/MoveHandle", typeof(GameObject));
            dragHandle = Instantiate(dragHandlePrefab, transform).GetComponent<ComposerHandle>();
        }
        dragHandle.DraggablePart = this;


        if (rotateHandle == null)
        {
            Vector3 pos = transform.position;
            foreach (var trans in transform.GetComponentsInChildren<Transform>()) if (Vector2.Distance(transform.position, trans.position) > Vector2.Distance(transform.position, pos)) pos = trans.position;

            GameObject rotateHandlePrefab = (GameObject)Resources.Load("AutoPrefabs/RotateHandle", typeof(GameObject));
            rotateHandle = Instantiate(rotateHandlePrefab, pos, Quaternion.identity, transform).GetComponent<ComposerHandle>();
        }
        rotateHandle.DraggablePart = this;


        colliders = GetComponentsInChildren<Collider2D>();
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        normalColors = new Color[spriteRenderers.Length];
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            normalColors[i] = spriteRenderers[i].color;
        }
        type = GetComponent<BodyPart>().Type;
    }

    void OnDestroy()
    {
        DestroyImmediate(dragHandle.gameObject);
        DestroyImmediate(rotateHandle.gameObject);
    }

    void Update()
    {
        if (destroyColors)
        {
            NormalColors();
        }
        else
        {
            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                normalColors[i] = spriteRenderers[i].color;
            }
        }


        if (Dragged)
        {
            if (characterComposer.State == ComposerState.DraggingPart && !characterComposer.MouseOnTorso() && !destroyColors)
                DestroyColors();

            if (Input.GetMouseButtonUp(0))
                Unclicked();
        }



        //transform.rotation = Quaternion.identity;
        if (connectedVertexInd != -1 && !Dragged)
        {
            var currentAttachmentData = characterComposer.CurrentAttachmentData(connectedVertexInd);

            if (currentAttachmentData != (Vector3.zero, Vector4.zero))
            {
                transform.position = currentAttachmentData.Item1 + Quaternion.LookRotation(Vector3.forward, currentAttachmentData.Item2) * Quaternion.Inverse(startRotation) * startOffset;

                transform.rotation = RotationBase * Quaternion.LookRotation(Vector3.forward, currentAttachmentData.Item2) * Quaternion.Inverse(startRotation);
            }
            
            //transform.position = 
        }
    }

    public void Clicked(ComposerHandle handle)
    {
        //DraggedColors();
        if (handle == dragHandle)
        {
            Dragged = true;
            characterComposer.DraggedPart = (gameObject, type);
            characterComposer.State = ComposerState.DraggingPart;
        }
        else if (handle == rotateHandle)
        {
            Dragged = true;
            characterComposer.DraggedPart = (gameObject, type);
            characterComposer.State = ComposerState.RotatingPart;
            characterComposer.RotationPoint = rotateHandle.transform.localPosition;
        }
    }

    private void Unclicked()
    {
        //NormalColors();
        if (characterComposer.State == ComposerState.DraggingPart)
        {
            if (!characterComposer.MouseOnTorso() || (!characterComposer.CanFitMoreLimbs() && !onTorso))
            {
                DestroyImmediate(gameObject);
            }
            else
            {
                if(characterComposer.SkinnedTorso)
                {
                    (int, Vector3, Vector4) attachment = characterComposer.ClosestAttachment(transform.position);

                    connectedVertexInd = attachment.Item1;
                    startOffset = transform.position - attachment.Item2;
                    startRotation = Quaternion.LookRotation(Vector3.forward, attachment.Item3);

                    var currentAttachmentData = characterComposer.CurrentAttachmentData(connectedVertexInd);
                    RotationBase *= transform.rotation * Quaternion.Inverse(RotationBase * Quaternion.LookRotation(Vector3.forward, currentAttachmentData.Item2) * Quaternion.Inverse(startRotation));
                }

                onTorso = true;
                transform.parent = characterComposer.CharacterRoot.transform;
            }
        }
        else if (characterComposer.State == ComposerState.RotatingPart)
        {
            if (characterComposer.SkinnedTorso)
            {
                var currentAttachmentData = characterComposer.CurrentAttachmentData(connectedVertexInd);
                RotationBase *= transform.rotation * Quaternion.Inverse(RotationBase * Quaternion.LookRotation(Vector3.forward, currentAttachmentData.Item2) * Quaternion.Inverse(startRotation));
            }
        }

        characterComposer.State = ComposerState.Idle;
        characterComposer.DraggedPart = (null, PartType.BackLimb);
        Dragged = false;
        characterComposer.UpdateIndicator();
    }

    private void NormalColors()
    {
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            spriteRenderers[i].color = normalColors[i];
        }

        destroyColors = false;
    }

    private void DestroyColors()
    {
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            normalColors[i] = spriteRenderers[i].color;
            spriteRenderers[i].color = destroyColor;
        }

        destroyColors = true;
    }
}
