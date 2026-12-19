using UnityEngine;

public class enemyProjectile : MonoBehaviour
{
    public Rigidbody2D rb;
    public Vector2 direction;
    public float lifeSpawn = 2f;
    public float speed;
    public float damageAmount = 1f;
    public LayerMask playerLayer;
    private GameObject player;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        rb = GetComponent<Rigidbody2D>();
        if (player == null) { Destroy(gameObject); return; }   // #41
        direction = player.transform.position - transform.position;
        rb.linearVelocity =  new Vector2(direction.x, 0) * speed;
        RotateProjectile();
        Destroy(gameObject, lifeSpawn);
    }
    

    private void RotateProjectile()
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        
        if((playerLayer.value & (1 << collision.gameObject.layer)) > 0)
        {
           
            PlayerHealth health = collision.gameObject.GetComponent<PlayerHealth>();
            if (health != null) health.TakeDamage((int)damageAmount);
            Destroy(gameObject);
        }
        else if (collision.gameObject.GetComponent<EnemyMovement>() == null)
        {
            Destroy(gameObject);   // #43: hit a wall or the floor (but not the enemy that fired it)
        }
    }
}
