using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class ItemSlot : MonoBehaviour, IPointerClickHandler
{

//========Item Data===============//
public string itemName;
public int quantity;
public Sprite itemSprite;
public bool isFull;
public string itemDescription;
[SerializeField] private int MaxNumberOfItems;
 

 //=================Item Slot======================//
[SerializeField] private TMP_Text quantityText;
[SerializeField] private Image itemImage;


//============Item Description Slot================//
public Image ItemDescriptionImage;
public TMP_Text ItemDescriptionNameText;
public TMP_Text ItemDescriptionText;



public GameObject selectedShader;
public bool ThisItemIsSelected;

private InventoryManager inventoryManager;

private void Start()
    {
        inventoryManager = FindAnyObjectByType<InventoryManager>();   // #51: no longer depends on the canvas name
    }

public int AddItem(string itemName, int quantity, Sprite itemSprite, string itemDescription)
    {
        //Check to see if the slot is already full
        if(isFull)
            return quantity;

        //Update Name    
        this.itemName = itemName;

        //Update Image
        this.itemSprite = itemSprite;
        itemImage.gameObject.SetActive(true);
        itemImage.sprite = itemSprite;

        //Update Description
        this.itemDescription = itemDescription;

        //Update Quantity
        this.quantity += quantity;
        if (this.quantity >= MaxNumberOfItems)
        {
            quantityText.text = MaxNumberOfItems.ToString();
            quantityText.enabled = true;
            isFull = true;
            //if (isFull == true)
            //{
               // quantityText.text = MaxNumberOfItems.ToString();
            //}

            //Return the leftovers
            int extraItems = this.quantity - MaxNumberOfItems;
            this.quantity = MaxNumberOfItems;
            return extraItems;
        }

        //Update the Quantity Text
        quantityText.text = this.quantity.ToString();
        quantityText.enabled = true;
        return 0;

    }


    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.button == PointerEventData.InputButton.Left)
        {
            OnLeftClick();
        }
        if(eventData.button == PointerEventData.InputButton.Right)
        {
             OnRightClick();
        }
    }

    public void OnLeftClick()
    {
        if(ThisItemIsSelected)
        {
            bool usable = inventoryManager.UseItem(itemName);
            if(usable == true)
            {
                this.quantity-=1;
                isFull = false;   // #50
                this.quantityText.text = this.quantity.ToString();
                if(this.quantity <=0)
                {
                    RemoveItem();
                }
            }   
        }
        else
        {
            inventoryManager.DeselectAllSlots();
            selectedShader.SetActive(true);
            ThisItemIsSelected = true;
            ItemDescriptionNameText.text = itemName;
            ItemDescriptionText.text = itemDescription;
            ItemDescriptionImage.sprite = itemSprite;
        }
    }


  
    public void OnRightClick()
    {
        


    }


    public void RemoveItem()
    {
        itemName = "";
        itemImage.gameObject.SetActive(false);
        itemImage.sprite = null;

        //Update Description
        itemSprite = null;
        itemDescription = "";


        //Update Quantity
        quantity = 0;
        quantityText.text = "";
        quantityText.enabled = false;
        isFull = false;
    }

}
