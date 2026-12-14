using UnityEngine;

public enum PartType
{
    FrontLimb, BackLimb, Torso, Paint
}

public abstract class BodyPart : MonoBehaviour
{
    public PartType Type;
    public Sprite OriginalSprite;
    public SpriteRenderer Rend;
    [HideInInspector]
    public Sprite HeldTexture;
    [HideInInspector]
    public Color HeldColor;
    [HideInInspector]
    public bool ToPaint;
    public virtual int PoseParamCount { get { return 0; } }
    public virtual int InputCount { get { return 0; } }
    public virtual int OutputCount { get { return 0; } }

    private PaintBucket bucket;
    //public int inputCount = 0;
    //public int outputCount = 0;

    private void Start()
    {
        if (ToPaint)
        {
            SpritePainter.Paint(Rend, HeldTexture, HeldColor);
        }

        HeldColor = Rend.color;
    }

    //Get outputs for the AI
    public virtual double[] GetOutputValues()
    {
        return new double[0];
    }

    //Set movement inputs, those values are yielded from the AI after giving it the OutputValues
    public virtual void SetInputValues(double[] inputValues)
    { }

    //Get the current pose values
    public virtual double[] GetPoseOutputs()
    {
        return new double[0];
    }

    //Snap to a pose of values
    public virtual void SetPoseInputs(double[] inputValues)
    { }

    //Try to get to a pose of given values
    public virtual void HeadTowardsPose(double[] inputValues)
    { }

    public virtual void Populate(GameObject body, AgentController agent)
    { }


    /*void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }*/
}
