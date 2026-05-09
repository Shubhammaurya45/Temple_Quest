using UnityEngine;

public class Player_HitState : EntityState
{
    private float animationDuration = 0f;
    private float elapsedTime = 0f;
    public Player_HitState(Player player, StateMachine stateMachine, Rigidbody rb, Animator animator, string animBoolName) : base(player, stateMachine, rb, animator, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        animationDuration = stateInfo.length;
        elapsedTime = 0f;
    }

    public override void Update()
    {
        base.Update();
        elapsedTime += Time.deltaTime;

        // When animation finishes
        if (elapsedTime >= animationDuration)
        {
            stateMachine.ChangeState(player.runState);
        }

    }

    public override void Exit()
    {
        base.Exit();
        player.collisionHandler.playerHit = false;
    }
}
