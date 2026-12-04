using UnityEngine;

public class MapScript : MonoBehaviour
{

    private GameManager gameManager;
    private string currentScene;
    private GameObject PlayerIcon;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        currentScene = gameManager.GetCurrentScene();
        PlayerIcon = GameObject.Find("");
        //SetPlayerIcon(currentScene, PlayerIcon);
    }

    void SetPlayerIcon(string scene, GameObject PlayerIcon)
    {
        

    }



}
