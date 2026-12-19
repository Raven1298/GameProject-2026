using System.Collections;
using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.SceneManagement;





public class SceneController : MonoBehaviour
{

    [SerializeField] private float sceneFadeDur;
    private SceneFade sceneFade;
    private GameObject Player;
    private CinemachineCamera vcam;

    private GameManager gameManager;
    string currentScene;
    private Vector2 Pos;
    private bool isLoading;   // #16
    


    private IEnumerator Start()
    {
        Player = GameObject.FindWithTag("Player");
        vcam = FindAnyObjectByType<CinemachineCamera>(); 
        gameManager = FindAnyObjectByType<GameManager>();
        currentScene = SceneManager.GetActiveScene().name;
        sceneFade = GetComponentInChildren<SceneFade>();

        
        if(gameManager != null)
        {
            gameManager.CurrentScene(currentScene);
            if(gameManager.IsPlayerFound() == false)
                gameManager.FindPlayer();
        }
        if (vcam != null && Player != null)
        {
            vcam.Target.TrackingTarget = Player.transform;
        }
        if(gameManager != null)   // #23, #24
        {
            if(currentScene == "PuzzleRoom")
                gameManager.ApplyPuzzleRoom(15, 3, 2.5f);
            else
                gameManager.RestoreFromPuzzleRoom();   // #24: undo PuzzleRoom's size/jump/gravity
        }
        


        if (sceneFade != null) yield return sceneFade.FadeInCoroutine(sceneFadeDur);   // #23
    }

    public void LoadScene(string sceneName, int x, int y)
    {
        if (isLoading) return;   // #16
        isLoading = true;
        if(currentScene != "Settings" && currentScene != "StartMenu")
        {
            if(gameManager != null)
            {
            gameManager.LastScene(currentScene);
                if(Player!=null)
                {
                    Pos = Player.GetComponent<Transform>().position;
                    gameManager.LastPlayerPos(Pos);
                }
            }
        }
        StartCoroutine(LoadSceneCourotine(sceneName, x, y));
    }

    public void LoadScene(string sceneName)
    {
        if (isLoading) return;   // #16
        isLoading = true;
        if(currentScene != "Settings" && currentScene != "StartMenu")
        {
            if(gameManager != null)
            gameManager.LastScene(currentScene);

        }
        StartCoroutine(LoadSceneCourotine(sceneName, 2, -4));
    }


    private IEnumerator LoadSceneCourotine(string sceneName, int x, int y)
    {
        if (sceneFade != null) yield return sceneFade.FadeOutCoroutine(sceneFadeDur);   // #23
        TeleportPlayer(x, y);
        yield return SceneManager.LoadSceneAsync(sceneName);
        isLoading = false;


    }

    public void TeleportPlayer(int x, int y)
    {
    Vector2 respawn = new Vector2(x, y);
    Vector3 Cameraoffset = new Vector3(0,0,0);
    if(Player != null)
        {
        Cameraoffset = (Vector3)respawn - Player.transform.position;
        Player.transform.position = respawn;
        Player.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0,0);

        if (vcam != null)   // #22: moved inside the Player check
        {
            vcam.OnTargetObjectWarped(Player.transform, Cameraoffset);
        }
        }
    }


}
