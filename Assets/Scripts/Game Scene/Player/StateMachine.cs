using UnityEngine;

public class StateMachine 
{
    public EntityState currentState;

    public void Initialize(EntityState startstate)
    {
        currentState = startstate;
        currentState.Enter();
    }

    public void ChangeState(EntityState nextState)
    {
        currentState.Exit();
        currentState = nextState;
        currentState.Enter();
    }
    public void UpdateActiveState()
    {
        currentState.Update();
    }
}
