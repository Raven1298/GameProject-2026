using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyHealth : MonoBehaviour, IDamage
{

    [SerializeField] private GameObject itemDrop;
    public float maxHealth = 3f;
    
    
    public float currentHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Damage(float damageAmount){
        HasTakenDamage = true;
        
        currentHealth -= damageAmount;
        if(gameObject.name != "BreakableWall")
        {
            SoundManager.PlaySound(SoundType.enemyHurt, .1f);
        }
        
        
        if(currentHealth <= 0){
            Die();
        }
    }

    public bool HasTakenDamage { get; set; } = false;

    private void Die(){

        int diceRoll = Random.Range(0, 2);
        if(diceRoll == 0)
        {
            if(itemDrop!=null)
            Instantiate(itemDrop, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
