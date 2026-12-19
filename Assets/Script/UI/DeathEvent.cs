using UnityEngine;
using UnityEngine.SceneManagement;


public class DeathEvent : MonoBehaviour
{



     [SerializeField] private SceneController sceneController;
    private GameManager gameManager;
    private GameObject player;
    private Rigidbody2D Rb;
    private CapsuleCollider2D Bc;
    [SerializeField] private UIAnimation uiAnimation;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sceneController = FindAnyObjectByType<SceneController>();
        player = GameObject.FindWithTag("Player");
        gameManager = FindAnyObjectByType<GameManager>();
        if (player != null)   // #5: player can be missing
        {
            Rb = player.GetComponent<Rigidbody2D>();
            Bc = player.GetComponent<CapsuleCollider2D>();
            if (Bc != null) Bc.enabled = false;
            if (Rb != null) Rb.simulated = false;
        }
        uiAnimation.OpenWindow();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // #5, #6: re-enable the player and refill health when leaving the death screen
    private void ResetPlayer()
    {
        if (Bc != null) Bc.enabled = true;
        if (Rb != null) Rb.simulated = true;
        if (player != null)
        {
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null) health.health = health.maxHealth;
        }
    }

    public void Respawn()
    {
        ResetPlayer();   // #5, #6
        sceneController.LoadScene(SceneManager.GetActiveScene().name);
        if(gameManager!=null)
            gameManager.ClearInventory();
    }

    public void Exit()
    {
        ResetPlayer();   // #5, #6
        sceneController.LoadScene("StartMenu");
        if(gameManager!=null)
            gameManager.ClearInventory();
    }




}
