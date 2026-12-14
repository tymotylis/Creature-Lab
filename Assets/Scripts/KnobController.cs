using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnobController : MonoBehaviour
{
    /*public List<(GameObject, PartType)> Parts { get; set; } = new List<(GameObject, PartType)>();
    public CharacterComposer Composer { get; set; }

    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DisconnectPart(PartType ofType, bool destroy)
    {
        int toDestroyInd = -1;
        for (int i = 0; i < Parts.Count; i++)
        {
            (GameObject, PartType) part = Parts[i];
            if (part.Item2 == ofType)
            {
                toDestroyInd = i;
            }
        }

        if (toDestroyInd != -1)
        {
            if (destroy)
                Destroy(Parts[toDestroyInd].Item1);
            Parts.RemoveAt(toDestroyInd);
        }
    }

    public void ConnectPart((GameObject, PartType) toConnect, PartDragout sampleDragout)
    {
        DisconnectPart(toConnect.Item2, true);

        Parts.Add(toConnect);
        toConnect.Item1.transform.position = transform.position;
        toConnect.Item1.transform.parent = Composer.PartHolder.transform;

        //give the part a dragout
        DraggablePart dragout = toConnect.Item1.GetComponent<DraggablePart>();

        if (dragout == null)
        {
            dragout = toConnect.Item1.AddComponent<DraggablePart>();
            dragout.NormalColor = sampleDragout.NormalColor;
            dragout.HighlitedColor = sampleDragout.HighlitedColor;
            dragout.DraggedColor = sampleDragout.DraggedColor;
            dragout.characterComposer = sampleDragout.characterComposer;
        }

        dragout.CurrentKnob = this;
    }*/
}
