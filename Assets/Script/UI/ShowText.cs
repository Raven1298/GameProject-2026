using UnityEngine;
using UnityEngine.UI;
public class ShowText : MonoBehaviour{

    

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Player")
        {
           MeshRenderer myRenderer = GetComponent<MeshRenderer>();
           myRenderer.enabled = true;
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        
        if(other.tag == "Player")
        {
           MeshRenderer myRenderer = GetComponent<MeshRenderer>();
           myRenderer.enabled = false;
        }


    }




}