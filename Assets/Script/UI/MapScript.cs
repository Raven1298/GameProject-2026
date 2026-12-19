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
        uiAnimation.OpenWindow();
        if (gameManager == null) return;   // #53
        currentScene = gameManager.GetCurrentScene();
        
        //PlayerIcon = GameObject.Find("");
        SetPlayerIcon(currentScene, PlayerIcon);
        
    }

    void SetPlayerIcon(string scene, GameObject PlayerIcon)
    {
        if(currentScene == "bakery")
        {
            PlayerIcon.transform.localPosition = new Vector3(0f, 0f, 0f);   // #53 TODO: real position for bakery
        }
        else if(currentScene == "basement")
        {
             PlayerIcon.transform.localPosition = new Vector3(0f, 0f, 0f);   // #53 TODO: real position for basement
        }
        else if(currentScene == "clairsBedroom")
        {
             PlayerIcon.transform.localPosition = new Vector3(0f, 0f, 0f);   // #53 TODO: real position for clairsBedroom
        }
        else if(currentScene == "PuzzleRoom")
        {
            PlayerIcon.transform.localPosition = new Vector3(261f, 139f, 0f);
        }


    }



}
