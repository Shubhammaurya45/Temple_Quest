using UnityEngine;

public class Player_JumpState : EntityState
{
    public Player_JumpState(Player player, StateMachine stateMachine, Rigidbody rb, Animator animator, string animBoolName) : base(player, stateMachine, rb, animator, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        // Apply jump force upward
        //Vector3 jumpVelocity = rb.linearVelocity;
        //jumpVelocity.y = player.jumpForce;
        //rb.linearVelocity = jumpVelocity;

        //Debug.Log("Player jumped with force: " + player.jumpForce);
    }

    public override void Update()
    {
        base.Update();
        HandleJumpAndGravity();
        if(player.groundDitected) stateMachine.ChangeState(player.runState);
        if(player.collisionHandler.playerDeath) stateMachine.ChangeState(player.deathState);

    }
    

    void HandleJumpAndGravity()
    {
        if (player.isGrounded && player.verticalVelocity < 0)
            player.verticalVelocity = -2f; // Small negative to keep grounded

        player.verticalVelocity += player.gravity * Time.deltaTime;
    }
}
