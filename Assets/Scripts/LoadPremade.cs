using SharpNeat.Genomes.Neat;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static CreatureSerializer;

public class LoadPremade : MonoBehaviour
{
    public PremadeData PremadeData;

    public GameObject PayWall;

    private CharacterComposer characterComposer;

    private void Start()
    {
        characterComposer = GameObject.Find("CharacterComposer").GetComponent<CharacterComposer>();
    }

    public void Popup()
    {
        characterComposer.ShowLoadWarning(Load);
    }

    public void Load()
    {
        if (PayWall == null)
        {
            CreatureData editData = characterComposer.ComposeData();

            GameSaveLoader.CurrentSave.Creatures[CharacterEditorData.SaveSlot].EditorCreature = editData;
            GameSaveLoader.CurrentSave.Creatures[CharacterEditorData.SaveSlot].UsableCreature = (CreatureData)GameSaveLoader.BytesToObject(PremadeData.Agent);

            GameSaveLoader.CurrentSave.Creatures[CharacterEditorData.SaveSlot].WalkingBest = (RecordedMovement)GameSaveLoader.BytesToObject(PremadeData.WalkingBest);
            EvolutionData walkingData = new EvolutionData();
            walkingData.Factory = (NeatGenomeFactory)GameSaveLoader.BytesToObject(PremadeData.WalkingFactory);
            walkingData.PopCompressed = (NeatGenomeCompressed[])GameSaveLoader.BytesToObject(PremadeData.WalkingPopCompressed);
            walkingData.Stats = (TrainingStats)GameSaveLoader.BytesToObject(PremadeData.WalkingStats);
            GameSaveLoader.SaveEvoData(walkingData, false, CharacterEditorData.SaveSlot);

            GameSaveLoader.CurrentSave.Creatures[CharacterEditorData.SaveSlot].JumpingBest = (RecordedMovement)GameSaveLoader.BytesToObject(PremadeData.JumpingBest);
            EvolutionData jumpingData = new EvolutionData();
            jumpingData.Factory = (NeatGenomeFactory)GameSaveLoader.BytesToObject(PremadeData.JumpingFactory);
            jumpingData.PopCompressed = (NeatGenomeCompressed[])GameSaveLoader.BytesToObject(PremadeData.JumpingPopCompressed);
            jumpingData.Stats = (TrainingStats)GameSaveLoader.BytesToObject(PremadeData.JumpingStats);
            GameSaveLoader.SaveEvoData(jumpingData, true, CharacterEditorData.SaveSlot);

            GameSaveLoader.CommitGameSave();
            SceneManager.LoadScene(0, LoadSceneMode.Single);
        }
    }
}
