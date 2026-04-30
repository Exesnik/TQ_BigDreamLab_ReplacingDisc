public abstract class GameState
{
    protected GameFSM StateMachine;
    public GameState(GameFSM fsm)
    {
        StateMachine = fsm;
    }
    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void Update() { }
}