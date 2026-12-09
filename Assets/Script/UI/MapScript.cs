using UnityEngine;

public class MapScript : MonoBehaviour
{

    private GameManager gameManager;
    private string currentScene;
    [SerializeField] private GameObject PlayerIcon;
    [SerializeField] private UIAnimation uiAnimation;

   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        currentScene = gameManager.GetCurrentScene();
        uiAnimation.OpenWindow();
        
        //PlayerIcon = GameObject.Find("");
        SetPlayerIcon(currentScene, PlayerIcon);
        
    }

    void SetPlayerIcon(string scene, GameObject PlayerIcon)
    {
        if(currentScene == "bakery")
        {
            PlayerIcon.transform.localPosition = new Vector3(0f, 0f, 0f);
        }
        else if(currentScene == "basement")
        {
             PlayerIcon.transform.localPosition = new Vector3(0f, 0f, 0f);
        }
        else if(currentScene == "clairsBedroom")
        {
             PlayerIcon.transform.localPosition = new Vector3(0f, 0f, 0f);
        }
        else if(currentScene == "PuzzleRoom")
        {
            PlayerIcon.transform.localPosition = new Vector3(261f, 139f, 0f);
        }
        else if(currentScene == "")
        {
            
        }
        else if(currentScene == "")
        {
            
        }

        else if(currentScene == "")
        {
            
        }else if(currentScene == "")
        {
            
        }


    }



}
