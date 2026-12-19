using System;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyMovement : MonoBehaviour{
    public bool stationary;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //Variables
    public int FacingDirections
    {
        get;
        private set;
    } = 1;

    //Components
    public Rigidbody2D rb{
        get;
        private set;
    }

    public EnemyConfig config;
    public EnemySenses senses{
        get;
        private set;
    }

    public StateMachine StateMachine
    {
        get;
        private set;
    }

    private void Awake(){
        rb = GetComponent<Rigidbody2D>();
        StateMachine = new StateMachine();
        senses = GetComponent<EnemySenses>();
        
    }

    public State CreatePatrolState (){

        if (stationary){
            return new IdleState(this);
        }
        if (waypoints != null && waypoints.Length > 0){
            return new WaypointPatrolState(this, waypoints);
        }
        return config.isFlying ? new flyingPatrol(this) : new PatrolState(this);
    }
    public void Start()
    {
        StateMachine.Initalize(CreatePatrolState());
    }

    private void Update() => StateMachine.CurrentState.Update();

    public bool movementlock;
    private void FixedUpdate(){
        if (movementlock){
            rb.linearVelocity = new Vector2(0f, config.isFlying ? 0f : rb.linearVelocityY);
            return;
        }

        StateMachine.CurrentState?.FixedUpdate();
    }

    public void Flip()
    {
        FacingDirections *= -1;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * FacingDirections;
        transform.localScale = scale;
    }

    public Transform[] waypoints;

  

}
