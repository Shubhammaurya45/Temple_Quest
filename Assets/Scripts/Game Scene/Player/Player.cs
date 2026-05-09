using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Player : MonoBehaviour
{
    
    [SerializeField] private Animator animator;
    [HideInInspector] public  PlayerInput playerInput;
    [HideInInspector] public Rigidbody rb;
    private CapsuleCollider capsuleCollider;

    private  StateMachine stateMachine;
    [HideInInspector] public CollisionHandler collisionHandler;
    [HideInInspector] public LevelGenerator levelGenerator;
    [HideInInspector] public Score_Manager score_Manager;


    public Player_RunState runState{get;private set;}
    public Player_JumpState jumpState{get;private set;} 
    public Player_DeathState deathState{get;private set;}
    public Player_HitState hitState { get; private set; }

    [Header("Collision Details")]
    [SerializeField] private GameObject groundDector;
    //[SerializeField] private GameObject obstacledetector;
    [SerializeField] private float groundDistance;
    public bool groundDitected;

    [Header("Move Details")]
    public Vector2 moveInput;

   

    [Header("Lane Settings")]
    //public float laneWidth = 1f;          // Distance between lanes
    [SerializeField] private float[] lanePositions;
    private float laneSwitchSpeed = 10f;   // How fast the player slides between lanes
    public float animationDuration = 0f;
    public float elapsedTime = 0f;
    public float timer;

    //[Header("Forward Speed")]
    //private float initialSpeed = 8f;
    //private float maxSpeed = 20f;
    //private float speedIncreaseRate = 0.1f; // Speed added per second

    [Header("Jump Settings")]
    private float jumpForce = 8f;
    public float gravity = -20f;          // Custom gravity (stronger = snappier jump)
    
    [Header("Slide Settings")]
    private float slideDuration = 0.8f;
    private float slideColliderHeight = 0.5f;  // Shrunk height while sliding
    private float normalColliderHeight = 2f;



    // Internal state
    public float currentLaneIndex = 1;
    //public float currentLane = 1;          // 0 = Left, 1 = Center, 2 = Right
    private float targetX;
    public float verticalVelocity;
    public bool isGrounded;
    private bool isSliding;
    public bool isDead;


    void Awake()
    {
        playerInput=new PlayerInput();
        stateMachine= new StateMachine();
        levelGenerator=FindFirstObjectByType<LevelGenerator>();
        collisionHandler=FindFirstObjectByType<CollisionHandler>();
        score_Manager=FindFirstObjectByType<Score_Manager>();
        rb=GetComponent<Rigidbody>();
        runState=new Player_RunState(this,stateMachine,rb,animator,"Run");
        jumpState=new Player_JumpState(this,stateMachine,rb,animator,"Jump");
        deathState=new Player_DeathState(this,stateMachine,rb,animator,"isDeath");
        hitState = new Player_HitState(this, stateMachine, rb, animator, "Hit");
    }
    private void OnEnable()
    {
        playerInput.Enable();
        playerInput.Player.Movement.performed+= ctx => moveInput=ctx.ReadValue<Vector2>();
    }

    private void Start()
    {
        stateMachine.Initialize(runState);
        //currentSpeed = initialSpeed;
        targetX = lanePositions[(int)currentLaneIndex];
    }
    

    void Update()
    {
        stateMachine.UpdateActiveState();
        DetectGround();
        if (playerInput.Player.Movement.WasPerformedThisFrame())
            SwitchLane(moveInput.x);

        HandleLaneSwitching();
        HandleSlide();
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawLine(groundDector.transform.position,Vector3.down*groundDistance);
    }

    private void DetectGround()
    {
        groundDitected=Physics.Raycast(groundDector.transform.position,Vector3.down,groundDistance);
    }
 
    void SwitchLane(float direction)
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        animationDuration = stateInfo.length;
        
        float newIndex = currentLaneIndex + direction;

        // Clamp within list bounds
        if (newIndex < 0 || newIndex >= lanePositions.Length) return;

        currentLaneIndex = newIndex;
        targetX = lanePositions[(int)currentLaneIndex];
    }

    void HandleLaneSwitching()
    {
        // Smoothly interpolate X position toward target lane
        Vector3 pos = transform.position;
        pos.x = Mathf.Lerp(pos.x, targetX, Time.deltaTime * laneSwitchSpeed);
        transform.position = pos;
        
        //animator.SetBool("Move", false);

    }

    public void Jump()
    {
        verticalVelocity = jumpForce;
    }



    //IEnumerator Slide()
    //{
    //    isSliding = true;
    //    animator?.SetBool("Slide", true);

    //    // Shrink collider
    //    controller.height = slideColliderHeight;
    //    controller.center = new Vector3(0, slideColliderHeight / 2f, 0);

    //    yield return new WaitForSeconds(slideDuration);

    //    // Restore collider
    //    controller.height = normalColliderHeight;
    //    controller.center = new Vector3(0, normalColliderHeight / 2f, 0);

    //    isSliding = false;
    //    animator?.SetBool("Slide", false);
    //}

    void HandleSlide() { /* Slide is coroutine-driven, nothing needed here */ }
    
    private void OnDisable()
    {
        playerInput.Disable();
    }
    

}
