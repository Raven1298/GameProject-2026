using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseScreenScript : MonoBehaviour
{

    bool paused = false;
    public GameObject ChildObject;
    [SerializeField] private SceneController sceneController;
    private InventoryManager inventoryManager;

    [SerializeField] private UIAnimation uiAnimation;


    void Start()
    {
        ChildObject.SetActive(false);
        inventoryManager = FindAnyObjectByType<InventoryManager>();
    }


    void Update()
    {
        
        if(Keyboard.current.escapeKey.wasPressedThisFrame && SceneManager.GetActiveScene().name != "Settings")
        {
            paused = TogglePause();
            

        }
    }

    bool TogglePause()
    {
        
        if(Time.timeScale == 0f) //Unpauses the Game
		{
			Time.timeScale = 1f;
            //uiAnimation.CloseWindow();
            ChildObject.SetActive(false);
            Debug.Log("Paused");
			return(false);
            
            
		}
		else  //Pauses the Game
		{
			Time.timeScale = 0f;
            ChildObject.SetActive(true);
            //uiAnimation.OpenWindow();
            if(inventoryManager!=null)
            inventoryManager.Inventory.SetActive(false);
			return(true);	
		}
    }

    public void MainMenu()
    {
        TogglePause();
        FindSceneController();
        sceneController.LoadScene("StartMenu");
    }
    public void Settings()
    {
        TogglePause();
        FindSceneController();
        sceneController.LoadScene("Settings", -9, -4);
    }
    public void FindSceneController()
    {
        sceneController = FindAnyObjectByType<SceneController>();
    }


}