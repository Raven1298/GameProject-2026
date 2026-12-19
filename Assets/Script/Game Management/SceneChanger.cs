using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SceneChanger : MonoBehaviour
{
   
  [SerializeField] private bool pick = false;   
   [SerializeField] private string SceneName;
   [SerializeField] private SceneController sceneController;
   private Coroutine repeatCoroutine;

     [SerializeField] private int x = 2; 
     [SerializeField] private int y = -4;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
   void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;   // #17
        if(pick)
        {
          if (repeatCoroutine == null)    
            {
                repeatCoroutine = StartCoroutine(Purpose(other));
            }
        }
        else
        {
          if (repeatCoroutine == null)    
          {
            repeatCoroutine = StartCoroutine(Contact(other));
          }
        }       
    }

  private IEnumerator Contact(Collider2D other)
  {
    while(true)
    {
      if(other.gameObject.tag == "Player")
      {
        sceneController.LoadScene(SceneName, x, y);
        yield break;   // #15: load once, not every 0.1 s
      }
      yield return new WaitForSeconds(0.1f);
      //yield return null;
    }  
  }


  private IEnumerator Purpose(Collider2D other)
  {
    while(true)
    {
      if(other.gameObject.tag == "Player" && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame && !DialogueManager.IsActive)   // #19
      {
        sceneController.LoadScene(SceneName, x, y);
        yield break;
      }
      //yield return new WaitForSeconds(0.1f);
      yield return null;
    }
  }


  private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;   // #18
        if (repeatCoroutine != null)
        {
            StopCoroutine(repeatCoroutine);
            repeatCoroutine = null;
        }
    
    } 


}
