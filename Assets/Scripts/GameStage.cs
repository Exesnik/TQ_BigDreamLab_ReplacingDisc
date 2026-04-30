using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameStage : MonoBehaviour
{
    public List<CarPart> requiredPartsToComplete;
    [Space]
    public UnityEvent onStageStarted;
    public UnityEvent onStageCompleted;
}