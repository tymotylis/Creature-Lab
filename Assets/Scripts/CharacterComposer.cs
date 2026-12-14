using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.U2D.Animation;
using UnityEngine.U2D;
using UnityEngine.U2D.IK;
using System.Linq;
using TMPro;
using static CreatureSerializer;

public enum ComposerState
{ Idle, DraggingPart, RotatingPart, DraggingTorso, EditingSpine, Painting }

public class CharacterComposer : MonoBehaviour
{
    public GameObject StartBody;
    public GameObject CharacterRoot;
    //public float KnobSnapTolerance;
    public Button FinishButton;
    public GameObject SpinyPrefab;
    public GameObject SaveWarningObject;
    public TMP_Text LimbLimitIndicator;
    public GameObject LoadWarning;
    public Button LoadWarningButton;
    public GameObject PaintScroll;
    public GameObject PremadeScroll;

    public (GameObject, PartType) DraggedPart { get; set; }
    public bool SkinnedTorso { get { return spriteSkin != null; } }
    //public KnobController HighlitedKnob { get { return highlitedKnob; } }
    public ComposerState State { get; set; }
    public bool InTorsoRange { get; set; } = false;
    public Vector3 RotationPoint { get; set; }
    public PaintBucket CurrentBucket { get; set; }
    public int LimbCount { get; set; }
    public GameObject CurrentBody { get { return currentBody; } }

    private GameObject currentBody;
    //private List<KnobController> knobs;
    private GameObject _disabledPart;
    //private KnobController highlitedKnob;
    private bool finished = false;
    private SpriteSkin spriteSkin;
    private (Color, Sprite, BodyPart, Sprite, Color) _painted;
    private CreatureData composedData;
    private bool paintScrollEnabled = false;
    private List<GameObject> DisabledHandles = new List<GameObject>();

    void Start()
    {
        CreatureData startData = GameSaveLoader.CurrentSave.Creatures[CharacterEditorData.SaveSlot].EditorCreature;
        if (startData != null)
        {
            Destroy(CharacterRoot);

            CharacterRoot = new GameObject("CharacterRoot");
            CreatureSerializer.UnpackData((CreatureData)startData, CharacterRoot.transform, true);
            StartBody = CharacterRoot.transform.GetChild(0).gameObject;

            foreach (var part in CharacterRoot.GetComponentsInChildren<DraggablePart>())
            {
                part.characterComposer = this;
            }
        }

        AttachBody(StartBody, null, true);

        if (startData == null)
            FinishButton.interactable = false;

        UpdateIndicator();
    }

    void Update()
    {
        if (_disabledPart != null)
        {
            _disabledPart.SetActive(true);
            _disabledPart = null;
        }
        //highlitedKnob = null;
        CharacterRoot.SetActive(true);

        if (State == ComposerState.DraggingPart)
        {
            //changed = true;
            //float knobDistance = KnobSnapTolerance;
            Vector3 screenPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            screenPos.z = 0;
            DraggedPart.Item1.transform.position = screenPos;

        }
        else if (State == ComposerState.RotatingPart)
        {
            //changed = true;
            Vector3 screenPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            screenPos.z = 0;
            DraggedPart.Item1.transform.rotation = Quaternion.Inverse(Quaternion.LookRotation(Vector3.forward, RotationPoint));
            DraggedPart.Item1.transform.rotation *= Quaternion.LookRotation(Vector3.forward, screenPos - DraggedPart.Item1.transform.position);
        }
        else if (State == ComposerState.DraggingTorso)
        {
            //changed = true;
            Vector3 screenPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            screenPos.z = 0;

            InTorsoRange = false;
            DraggedPart.Item1.transform.position = screenPos;

            float dist = Vector3.Distance(CharacterRoot.transform.position, screenPos);
            if (dist <= 3)
            {
                DraggedPart.Item1.transform.position = CharacterRoot.transform.position;
                InTorsoRange = true;
                CharacterRoot.SetActive(false);
            }
        }
        else if (State == ComposerState.Idle)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Collider2D[] foundColliders = Physics2D.OverlapPointAll(mousePos);
                ComposerHandle bestHandle = null;
                Spiny bestSpiny = null;
                Vector2 bestSpinyPosition = Vector2.zero;

                foreach (Collider2D coll in foundColliders)
                {
                    ComposerHandle handle = coll.GetComponent<ComposerHandle>();
                    Spiny spiny = coll.GetComponent<Spiny>();

                    if (handle != null && handle.DraggablePart != null)
                    {
                        DraggablePart part = handle.DraggablePart;
                        if (bestHandle == null) bestHandle = handle;
                        else if (bestHandle.DraggablePart.Type == PartType.BackLimb && part.Type == PartType.FrontLimb) bestHandle = handle;
                    }
                    else if (spiny != null && (bestSpiny == null || Vector2.Distance(mousePos, spiny.transform.position) < Vector2.Distance(bestSpinyPosition, mousePos)))
                    {
                        bestSpiny = spiny;
                        bestSpinyPosition = spiny.transform.position;
                    }
                }

                if (bestHandle != null)
                    bestHandle.DraggablePart.Clicked(bestHandle);
                else if (bestSpiny != null)
                    StartEditingTorso(bestSpiny);
            }
        }
        else if (State == ComposerState.EditingSpine)
        {
            //changed = true;
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            //currentIK.Target = mousePos;

            if (Input.GetMouseButtonUp(0))
            {
                StopEditingTorso();
                State = ComposerState.Idle;
                //currentIK.enabled = false;
            }
        }
        else if (State == ComposerState.Painting)
        {
            //snap to mouse
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            DraggedPart.Item1.transform.position = mousePos;

            //find the closest hovered over spriterenderer
            Collider2D[] foundColliders = Physics2D.OverlapPointAll(mousePos);
            BodyPart bestBodyPart = null;
            Vector2 bestPosition = Vector2.zero;

            foreach (Collider2D coll in foundColliders)
            {
                BodyPart bodyPart = coll.gameObject.GetComponentInParent<BodyPart>();

                if (bestBodyPart == null || Vector2.Distance(mousePos, bodyPart.transform.position) < Vector2.Distance(bestPosition, mousePos))
                {
                    bestBodyPart = bodyPart;
                    bestPosition = coll.transform.position;
                }
            }

            //on mouse up
            if (Input.GetMouseButtonUp(0))
            {
                State = ComposerState.Idle;
                Destroy(DraggedPart.Item1);
                _painted.Item3 = null;
            }
            else
            {
                if (_painted.Item3 != null && _painted.Item3 != bestBodyPart)
                {
                    //unpaint painted
                    _painted.Item3.Rend.sprite = _painted.Item2;
                    _painted.Item3.Rend.color = _painted.Item1;
                    _painted.Item3.HeldColor = _painted.Item5;
                    _painted.Item3.HeldTexture = _painted.Item4;
                    _painted.Item3 = null;
                }

                if (bestBodyPart != null && _painted.Item3 != bestBodyPart)
                {
                    //paint selected
                    _painted = (bestBodyPart.Rend.color, bestBodyPart.Rend.sprite, bestBodyPart, bestBodyPart.HeldTexture, bestBodyPart.HeldColor);

                    bestBodyPart.HeldColor = CurrentBucket.Color;
                    bestBodyPart.HeldTexture = CurrentBucket.Sprite;
                    bestBodyPart.Rend.sprite = bestBodyPart.OriginalSprite;
                    SpritePainter.Paint(bestBodyPart.Rend, CurrentBucket);
                }
            }
        }

        bool somethingEnabled = PaintScroll.activeInHierarchy || PremadeScroll.activeInHierarchy;
        if (paintScrollEnabled != somethingEnabled)
        {
            paintScrollEnabled = somethingEnabled;

            if (paintScrollEnabled)
            {
                foreach (var elem in CharacterRoot.GetComponentsInChildren<ComposerHandle>())
                {
                    elem.gameObject.SetActive(false);//elem.GetComponent<SpriteRenderer>().enabled = !paintScrollEnabled;
                    DisabledHandles.Add(elem.gameObject);
                }
            }
            else
            {
                foreach (var elem in DisabledHandles)
                    elem.SetActive(true);

                DisabledHandles.Clear();
            }
        }
    }

    public void UpdateIndicator()
    {
        int partsAttached = CharacterRoot.GetComponentsInChildren<DraggablePart>().Length;

        int partLimit = 0;

        if (currentBody != null)
        {
            BasicTorso torso = currentBody.GetComponent<BasicTorso>();

            if (torso != null)
            {
                partLimit = torso.MaxLimbs;
            }
        }

        LimbCount = partsAttached;
        LimbLimitIndicator.text = partsAttached + "/" + partLimit  + " Parts";
    }

    public bool CanFitMoreLimbs()
    {
        return CharacterRoot.GetComponentsInChildren<DraggablePart>().Length < currentBody.GetComponent<BasicTorso>().MaxLimbs;
    }

    public void SaveWarning()
    {
        composedData = ComposeData();

        //make a comparasion
        CreatureData workingData = GameSaveLoader.CurrentSave.Creatures[CharacterEditorData.SaveSlot].UsableCreature;
        if (!composedData.Equals(workingData) && workingData != null)
        {
            SaveWarningObject.SetActive(true);
        }
        else FinishEditing(true, false);
    }

    public void ShowLoadWarning(UnityEngine.Events.UnityAction confirm)
    {
        LoadWarning.SetActive(true);
        LoadWarningButton.onClick.RemoveAllListeners();
        LoadWarningButton.onClick.AddListener(confirm);
    }

    public CreatureData ComposeData()
    {
        TorsoCookedData torsoData = new TorsoCookedData();
        BasicTorso basicTorso = currentBody.GetComponent<BasicTorso>();

        if (basicTorso == null) return null;

        torsoData.MaxLimbs = basicTorso.MaxLimbs;
        torsoData.StrengthMultiplier = basicTorso.StrengthMultiplier;
        torsoData.MaxLimbs = basicTorso.MaxLimbs;

        torsoData.SpriteName = basicTorso.OriginalSprite.name; //?

        torsoData.PrefabRigName = currentBody.name;
        if (torsoData.PrefabRigName.Substring(torsoData.PrefabRigName.Length - 7) == "(Clone)") torsoData.PrefabRigName = torsoData.PrefabRigName.Substring(0, torsoData.PrefabRigName.Length - 7);

        if (basicTorso.HeldTexture != null) torsoData.TextureName = basicTorso.HeldTexture.name;
        torsoData.Color = ConvColor(currentBody.GetComponent<BodyPart>().HeldColor);

        List<CookedData> limbData = new List<CookedData>();

        foreach (var part in CharacterRoot.GetComponentsInChildren<BodyPart>())
        {
            if (part is LimbController)
            {
                CookedData limbsData = new CookedData();
                limbsData.PrefabName = part.name;

                if (limbsData.PrefabName.Substring(limbsData.PrefabName.Length - 7) == "(Clone)") limbsData.PrefabName = limbsData.PrefabName.Substring(0, limbsData.PrefabName.Length - 7);
                limbsData.Position = (part.transform.position.x - currentBody.transform.position.x, part.transform.position.y - currentBody.transform.position.y);
                limbsData.Rotation = part.transform.rotation.eulerAngles.z;
                if (part.HeldTexture != null) limbsData.TextureName = part.HeldTexture.name;
                limbsData.Color = ConvColor(part.HeldColor);

                limbData.Add(limbsData);
            }
        }

        CreatureData data = new CreatureData();
        data.TorsoData = torsoData;
        data.LimbData = limbData;

        return data;
    }

    public void FinishEditing(bool save)
    {
        FinishEditing(save, true);
    }

    public void FinishEditing(bool save, bool eraseTraining = true)
    {
        //if (PlayerPrefs.GetInt("tutorialInd") == 0) PlayerPrefs.SetInt("tutorialInd", 1);

        if (!save)
        {
            SceneManager.LoadScene(0, LoadSceneMode.Single);
            return;
        }

        if (eraseTraining)
        {
            GameSaveLoader.CurrentSave.Creatures[CharacterEditorData.SaveSlot] = new Creature();
            GameSaveLoader.SaveEvoData(null, false, CharacterEditorData.SaveSlot);
            GameSaveLoader.SaveEvoData(null, true, CharacterEditorData.SaveSlot);
        }

        CreatureData data = ComposeData();
        GameSaveLoader.CurrentSave.Creatures[CharacterEditorData.SaveSlot].UsableCreature = data;
        GameSaveLoader.CurrentSave.Creatures[CharacterEditorData.SaveSlot].EditorCreature = data;
        SceneManager.LoadScene(0, LoadSceneMode.Single);

        GameSaveLoader.CommitGameSave();
    }

    private (float, float, float) ConvColor(Color color)
    {
        return (color.r, color.g, color.b);
    }

    public void AttachBody(GameObject body, GameObject itsPrefab, bool reAttach = false)
    {
        FinishButton.interactable = true;

        if (currentBody != null)
        {
            Destroy(currentBody);

            foreach (var elem in CharacterRoot.GetComponentsInChildren<DraggablePart>())
                DestroyImmediate(elem.gameObject);
        }

        body.transform.parent = CharacterRoot.transform;
        body.transform.SetSiblingIndex(0);

        Rigidbody2D rigid = body.GetComponent<Rigidbody2D>();
        if (rigid != null) rigid.bodyType = RigidbodyType2D.Static;
        currentBody = body;

        BasicTorso torso = body.GetComponent<BasicTorso>();

        //instantiate the spinies
        spriteSkin = body.GetComponent<SpriteSkin>();
        if (spriteSkin != null && !reAttach)
        {
            SpriteBone[] spriteBones = spriteSkin.gameObject.GetComponent<SpriteRenderer>().sprite.GetBones();

            for (int i = 0; i < spriteSkin.boneTransforms.Length; i++)
            {
                Transform boneTransform = spriteSkin.boneTransforms[i];
                SpriteBone bone = spriteBones[i];

                Vector3 boneStart = boneTransform.position;
                Vector3 boneEnd = boneTransform.position + boneTransform.rotation * Vector3.right * bone.length;

                Vector3 center = (boneStart + boneEnd) / 2;

                GameObject spiny = Instantiate(SpinyPrefab, center, Quaternion.identity, boneTransform);
                spiny.transform.localScale = new Vector3(spiny.transform.localScale.x, bone.length, 1);
                //FastIKFabric ik = boneTransform.gameObject.AddComponent<FastIKFabric>();

                //ik.Init(spriteBones, spriteSkin.boneTransforms, i + 1);
               // ik.enabled = false;
            }

        }

        UpdateIndicator();
    }

    public (int, Vector3, Vector4) ClosestAttachment(Vector3 pos)
    {
        float distance = float.MaxValue;
        int bestInd = 0;
        Vector3 bestPos = Vector3.zero;
        Vector4 bestTangent = Vector4.zero;

        Vector3[] vertices = spriteSkin.GetDeformedVertexPositionData().ToArray();
        Vector4[] tangents = spriteSkin.GetDeformedVertexTangentData().ToArray();
        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 actualPos = vertices[i] + spriteSkin.transform.position;
            if (Vector3.Distance(actualPos, pos) < distance)
            {
                bestPos = actualPos;
                distance = Vector3.Distance(actualPos, pos);
                bestTangent = tangents[i];
                bestInd = i;
            }
        }

        return (bestInd, bestPos, bestTangent);
    }

    public (Vector3, Vector4) CurrentAttachmentData(int ind)
    {
        if (!spriteSkin.HasCurrentDeformedVertices()) return (Vector3.zero, Vector4.zero);

        Vector3[] vertices = spriteSkin.GetDeformedVertexPositionData().ToArray();
        Vector4[] tangents = spriteSkin.GetDeformedVertexTangentData().ToArray();

        return (vertices[ind] + spriteSkin.transform.position, tangents[ind]);
    }

    public bool MouseOnTorso()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Collider2D[] foundColliders = Physics2D.OverlapPointAll(mousePos);

        foreach (Collider2D coll in foundColliders)
            if (coll.attachedRigidbody != null)
                return true;

        return false;
    }

    private void StartEditingTorso(Spiny spiny)
    {
        State = ComposerState.EditingSpine;

        //currentIK = spiny.transform.parent.GetComponent<FastIKFabric>();
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
       // currentIK.Target = mousePos;
      //  currentIK.enabled = true;
    }

    private void StopEditingTorso()
    {
        Collider2D coll = currentBody.GetComponent<BasicTorso>().MyCollider;
        if (coll is PolygonCollider2D)
        {
            PolygonCollider2D polColl = (PolygonCollider2D)coll;

            spriteSkin.GetDeformedVertexPositionData();
            //polColl.pathCount = 1;
            Vector3[] arr = spriteSkin.GetDeformedVertexPositionData().ToArray();
            Vector2[] _arr = new Vector2[arr.Length];

            for (int i = 0; i < arr.Length; i++) _arr[i] = new Vector2(arr[i].x, arr[i].y);

            polColl.points = _arr;
        }
    }
}
