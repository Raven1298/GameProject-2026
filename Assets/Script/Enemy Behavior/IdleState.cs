using UnityEngine;

public class IdleState : State
{
    public IdleState(EnemyMovement enemy) : base(enemy){}

    public override void Enter()
    {
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    public override void FixedUpdate()
    {
        // stay put; keep gravity working for walkers
        rb.linearVelocity = new Vector2(0f, config.isFlying ? 0f : rb.linearVelocity.y);
    }
}
