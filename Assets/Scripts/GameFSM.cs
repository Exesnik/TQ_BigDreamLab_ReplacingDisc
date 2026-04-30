using System;
public class GameFSM
{
    public GameState CurrentState { get; private set; }
    public void ChangeState(GameState newState)
    {
        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState?.Enter();
    }
    public void Update()
    {
        CurrentState?.Update();
    }
}