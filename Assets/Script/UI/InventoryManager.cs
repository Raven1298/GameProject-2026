using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryManager : MonoBehaviour
{

    public GameObject Inventory;
    private bool menuActivated;
    public ItemSlot[] itemSlot;
    [SerializeField] private UIAnimation uiAnimation;

    private HealthChange health;
    public ItemSO[] itemSOs;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       health = FindAnyObjectByType<HealthChange>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Time.timeScale != 0f)
        {
            if(Keyboard.current.tabKey.wasPressedThisFrame && !menuActivated)
            {
                uiAnimation.OpenWindow();
                menuActivated = true;
                if(health != null)
                {
                    health.ToggleHUDImages();
                }
            }
            else if(Keyboard.current.tabKey.wasPressedThisFrame && menuActivated)
            {
                uiAnimation.CloseWindow();
                menuActivated = false;
                if(health != null)
                {
                    health.ToggleHUDImages();
                }
            }
        }

    }

    public bool UseItem(string itemName)
    {
        for(int i = 0; i< itemSOs.Length; i++)
        {
            if(itemSOs[i].itemName == itemName)
            {
                bool usable = itemSOs[i].UseItem();
                return usable;
            }

        }
        return false;


    }


    public int AddItem(string itemName, int quantity, Sprite itemSprite, string itemDescription)
    {
        for(int i = 0; i < itemSlot.Length; i++)
        {
            if(itemSlot[i].isFull == false && itemSlot[i].itemName == itemName || itemSlot[i].quantity == 0)
            {
                Debug.Log("Iventory Manager" + quantity);
                int leftOverItems = itemSlot[i].AddItem(itemName, quantity, itemSprite, itemDescription);
                if(leftOverItems > 0)
                     leftOverItems = AddItem(itemName, leftOverItems, itemSprite, itemDescription);


                    return leftOverItems;
            }

        }
        return quantity;
    }


    public void DeselectAllSlots()
    {
        for(int i = 0; i < itemSlot.Length; i++)
        {
            itemSlot[i].selectedShader.SetActive(false);
            itemSlot[i].ThisItemIsSelected = false;
        }


    }

    public void RemoveInventory()
    {
         for(int i = 0; i < itemSlot.Length; i++)
        {
            itemSlot[i].RemoveItem();
        }


    }

}
