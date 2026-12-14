#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.U2D;

namespace DitzelGames.FastIK
{
    /// <summary>
    /// Fabrik IK Solver
    /// </summary>
    public class FastIKFabric : MonoBehaviour
    {
        /// <summary>
        /// Target the chain should bent to
        /// </summary>
        public Vector2 Target;
        //public Transform Pole;

        /// <summary>
        /// Solver iterations per update
        /// </summary>
        [Header("Solver Parameters")]
        public int Iterations = 10;

        /// <summary>
        /// Distance when the solver stops
        /// </summary>
        public float Delta = 0.001f;

        /// <summary>
        /// Strength of going back to the start position.
        /// </summary>
        [Range(0, 1)]
        public float SnapBackStrength = 1f;

        [SerializeField, HideInInspector]
        protected float[] BonesLength; //Target to Origin
        [SerializeField, HideInInspector]
        protected float CompleteLength;
        [SerializeField, HideInInspector]
        protected Transform[] Bones;
        [SerializeField, HideInInspector]
        protected Vector2[] Positions;
        [SerializeField, HideInInspector]
        protected Vector2[] StartPositions;
        [SerializeField, HideInInspector]
        protected Quaternion StartRotationTarget;
        [SerializeField, HideInInspector]
        protected Transform Root;


        // Start is called before the first frame update

        public void Init(SpriteBone[] bones, Transform[] boneTransforms, int chainLength)
        {
            //initial array
            Bones = new Transform[chainLength];
            Positions = new Vector2[chainLength + 1];
            StartPositions = new Vector2[chainLength + 1];
            BonesLength = new float[chainLength];


            //init target
            /*if (Target == null)
            {
                Target = new GameObject(gameObject.name + " Target").transform;
                SetPositionRootSpace(Target, GetPositionRootSpace(transform));
            }*/
            //StartRotationTarget = GetRotationRootSpace(Target);

            //init data
            CompleteLength = 0;
            for (var i = Bones.Length - 1; i >= 0; i--)
            {
                Bones[i] = boneTransforms[i];
                StartPositions[i] = Bones[i].position;
                BonesLength[i] = bones[i].length;
                CompleteLength += BonesLength[i];
            }



        }

        // Update is called once per frame
        void LateUpdate()
        {
            ResolveIK();
        }

        private void ResolveIK()
        {
            //Fabric

            //  root
            //  (bone0) (bonelen 0) (bone1) (bonelen 1) (bone2)...
            //   x--------------------x--------------------x---...

            //get position
            for (int i = 0; i < Bones.Length; i++)
                Positions[i] = Bones[i].position;
            Positions[Bones.Length] = Bones[Bones.Length - 1].position + Bones[Bones.Length - 1].rotation * Vector3.right * BonesLength[Bones.Length - 1];

            var targetPosition = Target;
            var targetRotation = Quaternion.identity;// GetRotationRootSpace(Target);

            //1st is possible to reach?
            if ((targetPosition - (Vector2)Bones[0].position).sqrMagnitude >= CompleteLength * CompleteLength)
            {
                //just strech it
                var direction = (targetPosition - Positions[0]).normalized;
                //set everything after root
                for (int i = 1; i < Positions.Length; i++)
                    Positions[i] = Positions[i - 1] + direction * BonesLength[i - 1];
            }
            else
            {
                for (int i = 0; i < Positions.Length - 1; i++)
                    Positions[i + 1] = Vector2.Lerp(Positions[i + 1], Positions[i] + StartPositions[i + 1], SnapBackStrength); //Vector2.Lerp(Positions[i + 1], Positions[i] + StartDirectionSucc[i], SnapBackStrength);

                for (int iteration = 0; iteration < Iterations; iteration++)
                {
                    //https://www.youtube.com/watch?v=UNoX65PRehA
                    //back
                    for (int i = Positions.Length - 1; i > 0; i--)
                    {
                        if (i == Positions.Length - 1)
                            Positions[i] = targetPosition; //set it to target
                        else
                            Positions[i] = Positions[i + 1] + (Positions[i] - Positions[i + 1]).normalized * BonesLength[i]; //set in line on distance
                    }

                    //forward
                    for (int i = 1; i < Positions.Length; i++)
                        Positions[i] = Positions[i - 1] + (Positions[i] - Positions[i - 1]).normalized * BonesLength[i - 1];

                    //close enough?
                    if ((Positions[Positions.Length - 1] - targetPosition).sqrMagnitude < Delta * Delta)
                        break;
                }
            }

            //move towards pole
            /*if (Pole != null)
            {
                var polePosition = GetPositionRootSpace(Pole);
                for (int i = 1; i < Positions.Length - 1; i++)
                {
                    //var plane = new Plane(Positions[i + 1] - Positions[i - 1], Positions[i - 1]);
                    //var projectedPole = plane.ClosestPointOnPlane(polePosition);
                    //var projectedBone = plane.ClosestPointOnPlane(Positions[i]);
                    var angle = Vector2.SignedAngle(Positions[i] - Positions[i - 1], polePosition - Positions[i - 1]);
                    Positions[i] = (Vector2)(Quaternion.Euler(0, 0, angle) * (Positions[i] - Positions[i - 1])) + Positions[i - 1];
                }
            }*/

            //set position & rotation
            for (int i = 0; i < Positions.Length - 1; i++)
            {
                //if (i == Positions.Length - 1)
                 //   Bones[i].transform.rotation = Quaternion.Inverse(targetRotation) * StartRotationTarget;
                //else
                    Bones[i].rotation = Quaternion.FromToRotation(Vector3.right, Positions[i + 1] - Positions[i]);
                //Bones[i].position = Positions[i];
            }
        }

     /*   void OnDrawGizmos()
        {
#if UNITY_EDITOR
            var current = this.transform;
            for (int i = 0; i < ChainLength && current != null && current.parent != null; i++)
            {
                var scale = Vector2.Distance(current.position, current.parent.position) * 0.1f;
                Handles.matrix = Matrix4x4.TRS(current.position, Quaternion.FromToRotation(Vector2.up, current.parent.position - current.position), new Vector2(scale, Vector2.Distance(current.parent.position, current.position), scale));
                Handles.color = Color.green;
                Handles.DrawWireCube(Vector2.up * 0.5f, Vector2.one);
                current = current.parent;
            }
#endif
        }*/

    }
}