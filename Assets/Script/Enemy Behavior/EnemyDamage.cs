using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    
    public PlayerHealth playerHealth;
    public int damage;
    public float timeBtwAttacks = 0.15f;
    private float attackTimeCounter;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attackTimeCounter = timeBtwAttacks;
    }

    // Update is called once per frame
    void Update()
    {
        
        attackTimeCounter += Time.deltaTime;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // #13: damage the player we actually hit, not the Inspector reference (which can be a destroyed copy)
        PlayerHealth hitPlayer = collision.gameObject.GetComponent<PlayerHealth>();
        if(hitPlayer != null && attackTimeCounter >= timeBtwAttacks && !hitPlayer.isBlocking)
        {
            hitPlayer.TakeDamage(damage);
            attackTimeCounter = 0f;
        }
    }
}
