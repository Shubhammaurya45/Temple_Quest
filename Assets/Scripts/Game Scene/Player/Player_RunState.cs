using UnityEngine;

public class Player_RunState : EntityState
{
    public Player_RunState(Player player, StateMachine stateMachine, Rigidbody rb, Animator animator, string animBoolName) : base(player, stateMachine, rb, animator, animBoolName)
    {
    }

    public override void Update()
    {
        base.Update();
        if(player.playerInput.Player.Jump.WasPerformedThisFrame() && player.groundDitected)
        {
            player.Jump();
            stateMachine.ChangeState(player.jumpState);
        }
            
        if(player.collisionHandler.playerDeath) stateMachine.ChangeState(player.deathState);
        if (player.collisionHandler.playerHit) stateMachine.ChangeState(player.hitState);
    }

    
}
