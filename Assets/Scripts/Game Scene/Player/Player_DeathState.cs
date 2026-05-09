using UnityEngine;

public class Player_DeathState : EntityState
{

    private float animationDuration = 0f;
    private float elapsedTime = 0f;

    public Player_DeathState(Player player, StateMachine stateMachine, Rigidbody rb, Animator animator, string animBoolName) : base(player, stateMachine, rb, animator, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.levelGenerator.StopMovement();
         AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        animationDuration = stateInfo.length;
        elapsedTime = 0f;
        
        
    }

    public override void Update()
    {
        base.Update();
        elapsedTime += Time.deltaTime;

        // When animation finishes
        if (elapsedTime >= animationDuration+1)
        {
            player.score_Manager.GameOver();
        }
        
    }


    public override void Exit()
    {
        base.Exit();
        // Time.timeScale=0f;
        
    }
}
