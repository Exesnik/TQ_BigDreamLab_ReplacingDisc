using System;
using UnityEngine;

public class ProcessStageState : GameState
{
    private GameStage currentStage;
    private int partsCompleted = 0;
    private Action onStageFinishedCallback;

    public ProcessStageState(GameFSM fsm, GameStage stage, Action onStageFinished) : base(fsm)
    {
        currentStage = stage;
        onStageFinishedCallback = onStageFinished;
    }

    public override void Enter()
    {
        partsCompleted = 0;

        currentStage.onStageStarted?.Invoke();

        foreach (var part in currentStage.requiredPartsToComplete)
        {
            part.IsActiveForInteraction = true;
            part.OnPartCompleted += HandlePartCompleted;
        }
    }

    private void HandlePartCompleted(CarPart completedPart)
    {
        partsCompleted++;

        completedPart.IsActiveForInteraction = false;
        completedPart.OnPartCompleted -= HandlePartCompleted;

        if (partsCompleted >= currentStage.requiredPartsToComplete.Count)
        {
            currentStage.onStageCompleted?.Invoke();
            onStageFinishedCallback?.Invoke(); 
        }
    }

    public override void Exit()
    {
        foreach (var part in currentStage.requiredPartsToComplete)
        {
            if (part != null) part.OnPartCompleted -= HandlePartCompleted;
        }
    }
}