using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private List<GameStage> gameStages;

    private GameFSM fsm;
    private int currentStageIndex = 0;

    private void Start()
    {
        fsm = new GameFSM();

        if (gameStages.Count > 0)
        {
            StartStage(currentStageIndex);
        }
        else
        {
            Debug.Log("Lest GameStage is emphty");
        }
    }

    private void Update()
    {
        fsm.Update();
    }

    private void StartStage(int index)
    {
        if (index >= gameStages.Count)
        {
            Debug.Log("All stages complete");
            return;
        }

        Debug.Log($"Launch stage {index + 1}: {gameStages[index].gameObject.name} ");

        var state = new ProcessStageState(fsm, gameStages[index], OnStageFinished);
        fsm.ChangeState(state);
    }

    private void OnStageFinished()
    {
        currentStageIndex++;
        StartStage(currentStageIndex); 
    }
}