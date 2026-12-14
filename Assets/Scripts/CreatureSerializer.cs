using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class CreatureSerializer : MonoBehaviour
{
    [System.Serializable]
    public struct CookedData
    {
        public string PrefabName;
        public string TextureName;
        public (float, float, float) Color;
        public (float, float) Position;
        public float Rotation;

        public CookedData(string PrefabName, string TextureName, (float, float, float) Color, (float, float) Position, float Rotation)
        {
            this.PrefabName = PrefabName;
            this.TextureName = TextureName;
            this.Color = Color;
            this.Position = Position;
            this.Rotation = Rotation;
        }
    }

    [System.Serializable]
    public struct TorsoCookedData
    {
        public string SpriteName;
        public string PrefabRigName;
        public int MaxLimbs;
        public float StrengthMultiplier;
        public string TextureName;
        public (float, float, float) Color;
        public (float, float) Position;
        public float Rotation;

        public TorsoCookedData(TorsoInstance TorsoInstance, string TextureName, (float, float, float) Color, (float, float) Position, float Rotation)
        {
            SpriteName = TorsoInstance.Sprite.name;
            PrefabRigName = TorsoInstance.PrefabRig.name;
            StrengthMultiplier = TorsoInstance.Tier.StrengthMultiplier;
            MaxLimbs = TorsoInstance.Tier.MaxLimbs;
            this.TextureName = TextureName;
            this.Color = Color;
            this.Position = Position;
            this.Rotation = Rotation;
        }
    }

    [System.Serializable]
    public class CreatureData
    {
        public TorsoCookedData TorsoData;
        public List<CookedData> LimbData;

        public override bool Equals(System.Object obj)
        {
            var other = obj as CreatureData;
            if (other == null) return false;

            if (!Equal(TorsoData, other.TorsoData)) return false;

            if (LimbData.Count != other.LimbData.Count) return false;

            for (int i = 0; i < LimbData.Count; i++)
            {
                if (!Equal(LimbData[i], other.LimbData[i])) return false;
            }
            return true;
        }

        private bool Equal(TorsoCookedData a, TorsoCookedData b)
        {
            if (a.PrefabRigName != b.PrefabRigName) return false;
            if (a.SpriteName != b.SpriteName) return false;
            if (a.StrengthMultiplier != b.StrengthMultiplier) return false;
            if (a.MaxLimbs != b.MaxLimbs) return false;
            if (Mathf.Abs(a.Position.Item1 - b.Position.Item1) > 0.01f || Mathf.Abs(a.Position.Item2 - b.Position.Item2) > 0.01f) return false;
            if (Mathf.Abs(a.Rotation - b.Rotation) > 0.01f) return false;

            return true;
        }

        private bool Equal(CookedData a, CookedData b)
        {
            if (a.PrefabName != b.PrefabName) return false;
            if (Mathf.Abs(a.Position.Item1 - b.Position.Item1) > 0.01f || Mathf.Abs(a.Position.Item2 - b.Position.Item2) > 0.01f) return false;
            if (Mathf.Abs(a.Rotation - b.Rotation) > 0.01f) return false;

            return true;
        }
    }

    public class ResourcePackage
    {
        public GameObject TorsoInstance;
        public Sprite TorsoBaseSprite;
        public Sprite TorsoTexture;
        public GameObject[] LimbPrefabs;
        public Sprite[] LimbTextures;
    }

    /*public static void SaveData(object data, int slot, bool editVersion = false)
    {
        string path = GetAgentPath(slot, editVersion);

        if (data == null)
        {
            if (File.Exists(path))
                File.Delete(path);
            return;
        }

        using (Stream stream = File.Open(path, FileMode.Create))
        {
            var binaryFormatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
            binaryFormatter.Serialize(stream, data);
        }
    }

    public static void SaveBytes(TextAsset text, int slot, bool editVersion = false)
    {
        string path = GetAgentPath(slot, editVersion);

        if (text == null)
        {
            if (File.Exists(path))
                File.Delete(path);
            return;
        }

        using (Stream stream = File.Open(path, FileMode.Create))
        {
            stream.Write(text.bytes, 0, text.bytes.Length);
        }
    }

    public static CreatureData GetData(int slot, bool editVersion = false)
    {
        string path = GetAgentPath(slot, editVersion);

        if (!File.Exists(path))
        {
            return null;
        }

        using (Stream stream = File.Open(path, FileMode.Open))
        {
            var binaryFormatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
            return (CreatureData)binaryFormatter.Deserialize(stream);
        }
    }

    private static string GetAgentPath(int slot, bool edit)
    {
        return Application.persistentDataPath + "/Agent" + (edit ? "Edit" : "") + slot + ".xml";
    }*/

    public static ResourcePackage GetResources(CreatureData creatureData)
    {
        ResourcePackage package = new ResourcePackage();
        package.TorsoInstance = (GameObject)Resources.Load("Torsos/Rigs/" + creatureData.TorsoData.PrefabRigName);
        package.TorsoBaseSprite = Resources.Load<Sprite>("Torsos/Sprites/" + creatureData.TorsoData.SpriteName);
        package.TorsoTexture = Resources.Load<Sprite>("2D Materials/" + creatureData.TorsoData.TextureName);

        int limbCount = creatureData.LimbData.Count;

        package.LimbPrefabs = new GameObject[limbCount];
        package.LimbTextures = new Sprite[limbCount];
        for (int i = 0; i < limbCount; i++)
        {
            package.LimbPrefabs[i] = (GameObject)Resources.Load("Limbs/" + creatureData.LimbData[i].PrefabName);
            package.LimbTextures[i] = Resources.Load<Sprite>("2D Materials/" + creatureData.LimbData[i].TextureName);
        }

        return package;
    }

    public static void UnpackData(CreatureData creatureData, Transform model, bool editable)
    {
        ResourcePackage package = GetResources(creatureData);
        UnpackData(creatureData, model, editable, package);
    }

    public static void UnpackData(CreatureData creatureData, Transform model, bool editable, ResourcePackage package)
    {
        model.position = Vector3.zero;

        //use the data
        GameObject torso = Instantiate(package.TorsoInstance, model);
        torso.transform.position = Vector3.zero;

        BasicTorso basicTorso = torso.GetComponent<BasicTorso>();
        float strengthMultiplier = creatureData.TorsoData.StrengthMultiplier;
        basicTorso.StrengthMultiplier = creatureData.TorsoData.StrengthMultiplier;
        basicTorso.MaxLimbs = creatureData.TorsoData.MaxLimbs;
        basicTorso.OriginalSprite = package.TorsoBaseSprite;
        basicTorso.GetComponent<SpriteRenderer>().sprite = package.TorsoBaseSprite;

        basicTorso.HeldTexture = package.TorsoTexture;
        basicTorso.HeldColor = new Color(creatureData.TorsoData.Color.Item1, creatureData.TorsoData.Color.Item2, creatureData.TorsoData.Color.Item3, 1);
        basicTorso.ToPaint = true;

        for (int i = 0; i < creatureData.LimbData.Count; i++)
        {
            GameObject obj = Instantiate(package.LimbPrefabs[i], model);
            obj.transform.position = new Vector3(creatureData.LimbData[i].Position.Item1, creatureData.LimbData[i].Position.Item2);

            obj.transform.rotation = Quaternion.Euler(0, 0, creatureData.LimbData[i].Rotation);

            LimbController limb = obj.GetComponent<LimbController>();
            limb.HeldTexture = package.LimbTextures[i];
            limb.HeldColor = new Color(creatureData.LimbData[i].Color.Item1, creatureData.LimbData[i].Color.Item2, creatureData.LimbData[i].Color.Item3, 1);
            limb.ToPaint = true;

            foreach (var val in limb.BoneChain)
            {
                val.JointStrength *= strengthMultiplier * PhysicsConfig.GlobalStrengthMultiplier;
            }

            if (editable)
            {
                DraggablePart draggable = obj.AddComponent<DraggablePart>();
                draggable.OnTorso = true;
            }
        }

        if (!editable)
        {
            //enable rigidbodies
            GameObject CharacterRoot = model.gameObject;
            foreach(var body in CharacterRoot.GetComponentsInChildren<Rigidbody2D>())
            {
                body.bodyType = RigidbodyType2D.Dynamic;
            }


            //add agentcontroller 
            AgentController agent = CharacterRoot.AddComponent<AgentController>();
            CharacterRoot.AddComponent<RecordedAgentController>();

            agent.BodyParts = CharacterRoot.GetComponentsInChildren<BodyPart>();

            //populate bodyparts
        
            foreach (var part in agent.BodyParts)
            {
                part.transform.parent = CharacterRoot.transform;
                part.Populate(torso, agent);
            }

            //assign agent's properties 
            SpriteRenderer[] rends = CharacterRoot.GetComponentsInChildren<SpriteRenderer>();
            List<SpriteRenderer> activeRends = new List<SpriteRenderer>();
            foreach(var sprite in rends)
            {
                if (sprite.enabled)
                    activeRends.Add(sprite);
            }
            agent.sprites = activeRends.ToArray();

        

            agent.Colliders = CharacterRoot.GetComponentsInChildren<Collider2D>();

            agent.StartBounds = agent.Colliders[0].bounds;
            foreach(var coll in agent.Colliders)
            {
                agent.StartBounds.Encapsulate(coll.bounds);
            }
            agent.StartBounds.center -= CharacterRoot.transform.position;
            //agent.body = currentBody.GetComponent<SpriteRenderer>();
            //if (agent.body == null) agent.body = currentBody.GetComponentInChildren<SpriteRenderer>();
            agent.Body = torso.transform;
            agent.MainRigidBody = torso.GetComponent<Rigidbody2D>();

            //remove draggable parts scripts

            //hide sprites
            foreach (var sprite in agent.sprites)
            {
                sprite.enabled = false;
            }
            CharacterRoot.transform.position = Vector3.zero;
        }
    }
}
