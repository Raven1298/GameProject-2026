using UnityEngine;
using System.Collections;
using System.Collections.Generic;


[CreateAssetMenu]
public class ItemSO: ScriptableObject
{
    public string itemName;
    public StatToChange statToChange = new StatToChange();
    public int amountToChangeStat;

    public bool UseItem()
    {
        if(statToChange == StatToChange.health)
        {
            PlayerHealth playerHealth =  GameObject.FindWithTag("Player").GetComponent<PlayerHealth>();
            if(playerHealth.health == playerHealth.maxHealth)
            {
                return false;
            }
            else
            {
                playerHealth.Heal(amountToChangeStat);
                return true;
            }
        }
        if(statToChange == StatToChange.speed)
        {
            


        }
        return false;
    }

    


    public enum StatToChange
    {
        none,
        health, 
        stregnth,
        speed
    };
}