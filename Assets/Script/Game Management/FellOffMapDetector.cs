using UnityEngine;

public class FellOffMapDetector : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] GameObject Player;
    
    void Start()
    {
        Player = GameObject.FindWithTag("Player");
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    [SerializeField] private Vector2 respawn = new Vector2(2, -4);   // #21: set per scene in the Inspector

    void OnTriggerEnter2D(Collider2D other)   // #20: check what fell in
    {
        if (!other.CompareTag("Player")) return;

        // #21: TeleportPlayer zeroes velocity and warps the camera
        SceneController sceneController = FindAnyObjectByType<SceneController>();
        if (sceneController != null)
            sceneController.TeleportPlayer((int)respawn.x, (int)respawn.y);
        else
            other.transform.position = respawn;
    }


}
