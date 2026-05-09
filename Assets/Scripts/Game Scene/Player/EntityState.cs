using UnityEngine;

public abstract class EntityState 
{
    public StateMachine stateMachine;
    public Animator animator;
    public string animBoolName;
    public Rigidbody rb;
    public Player player;

    //Constructor
    public EntityState(Player player,StateMachine stateMachine,Rigidbody rb,Animator animator,string animBoolName)
    {
        this.player=player;
        this.stateMachine = stateMachine;
        this.animator = animator;
        this.rb=rb;
        this.animBoolName = animBoolName;
    }

    public virtual void Enter()
    {
        animator.SetBool(animBoolName, true);

    }

    public virtual void Update()
    {
        // animator.SetFloat("xVelocity",rb.linearVelocity.x);
    }

    public virtual void Exit()
    {
        animator.SetBool(animBoolName, false);
    }

}
