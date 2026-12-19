using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    public int health;
    public int maxHealth = 12;
    public bool isBlocking = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current != null && Keyboard.current.fKey.isPressed)   // #54
        {
            isBlocking = true;
        }
        else
        {
            isBlocking = false;
        }
    }

    public void TakeDamage(int damage)
    {
        if (health <= 0) return;   // #4: already dead, ignore hits behind the death screen
        if (isBlocking)
        {
            health -= damage / 2; // Reduce damage by half when blocking
        }
        else
        {
            health -= damage;
        }
        if (health < 0) health = 0;
        SoundManager.PlaySound(SoundType.playerHurt, .1f);
        // #4: the player is no longer destroyed at 0 HP (HUD, camera and death screen need her)
    }

    public void Heal(int amount)
    {
        if(amount < (maxHealth - health ))
        health += amount;
        else
        health = maxHealth;
    }


}
