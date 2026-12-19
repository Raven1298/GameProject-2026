using System.Collections;
using UnityEngine;

public class enemyRangedAttack : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform launchPoint;
    public float attackRange = 10f;
    public float attackCooldown = 2f;
    public float windUp = .3f; //pause before the shot
    public float recovery = .4f; // pause after the shot
    private float cooldownTimer;
    private Transform player;
    private EnemyMovement movement;
    private bool isShooting;
    public float pauseTime = 0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake(){
        movement = GetComponent<EnemyMovement>();
    }
    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if(playerObject != null)
        {
            player = playerObject.transform;
        }
        cooldownTimer = 0f;
    }

    // Update is called once per frame
    void Update()
    {

        if (isShooting) return;

        cooldownTimer -= Time.deltaTime;
        if (player == null) return;   // #40
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if(distanceToPlayer <= attackRange && cooldownTimer <= 0f)
        {
            StartCoroutine(ShootRoutine());
        }
    }

    IEnumerator ShootRoutine(){

        isShooting = true;
        movement.movementlock = true;

        yield return new WaitForSeconds(windUp);
        Shoot();
        yield return new WaitForSeconds(recovery);

        movement.movementlock = false;
        isShooting = false;
        cooldownTimer = attackCooldown;
        
    }

    void Shoot()
    {
        Instantiate(projectilePrefab, launchPoint.position, Quaternion.identity);
    }

    void OnDisable(){
        if (movement != null) movement.movementlock = false;
        isShooting = false;
    }
}
