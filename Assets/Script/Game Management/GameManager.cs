using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    
    //var list
    private GameObject Player;
    public bool map = false;
    private GameObject spawnedClone;
    [SerializeField] bool playerFound = false;
    private playerMovement move;
    private Rigidbody2D rb;
    private InventoryManager inventoryManager;
    [SerializeField] private GameObject Map;
    public float volume = 1;
    public string lastscene = "";
    public string currentScene;
    public Vector2 playerSize = new Vector2(100f, 100f);
    public Vector2 LastPos;
    
    public void Start()
    {
        Player = GameObject.FindWithTag("Player");
        if(Player!=null)
        {        
            move = Player.GetComponent<playerMovement>();
            rb = Player.GetComponent<Rigidbody2D>();
            playerFound = true;
        }
        inventoryManager = FindAnyObjectByType<InventoryManager>();
        currentScene = SceneManager.GetActiveScene().name;

    }
    void Update()
    {
        
        if (Keyboard.current == null) return;   // #54
        if (Keyboard.current.qKey.wasPressedThisFrame)
    {
        if (!map)
        {
            
            AddMap();
        }
        else
        {
            RemoveMap();
        }
    }
    }


    
    public void changeVolume(float v)
    {
        volume = v;
    }

    public void changeWalkSpeed(int s)
    {
         if(Player != null)
         {
          move.speed = s;
         }
         else
        {
            FindPlayer();   // #29: move was null here, so this always crashed
            if(move != null) move.speed = s;
            Debug.Log("Failed to Set Speed");
        }
    }
    public void changeDashSpeed(int s)
    {
         if(Player != null)
         {
          move = Player.GetComponent<playerMovement>();
          move.dashSpeed = s;
         }
    }
    public void ChangeJumpHeight(int j, float gravity)
    {
        if(Player != null)
         {
          move = Player.GetComponent<playerMovement>();
          rb = Player.GetComponent<Rigidbody2D>();
          move.jumpForce = j;
          rb.gravityScale = gravity;
         } 
    }

    // #25: jump power only (Settings), leaves gravity alone
    public void ChangeJumpPower(int j)
    {
        if(Player == null) FindPlayer();
        if(move != null) move.jumpForce = j;
    }

    // #24: PuzzleRoom changes size/jump/gravity; save the player's own values first so they can be restored
    private bool puzzleRoomActive;
    private Vector3 savedScale;
    private float savedJump;
    private float savedGravity;

    public void ApplyPuzzleRoom(int jump, float gravity, float size)
    {
        if(Player == null) FindPlayer();
        if(Player == null || move == null || rb == null) return;
        if(!puzzleRoomActive)
        {
            savedScale = Player.transform.localScale;
            savedJump = move.jumpForce;
            savedGravity = rb.gravityScale;
            puzzleRoomActive = true;
        }
        move.jumpForce = jump;
        rb.gravityScale = gravity;
        Player.transform.localScale = new Vector3(size, size, 1f);
    }

    public void RestoreFromPuzzleRoom()
    {
        if(!puzzleRoomActive) return;
        if(Player == null) FindPlayer();
        if(Player == null || move == null || rb == null) return;
        Player.transform.localScale = savedScale;
        move.jumpForce = savedJump;
        rb.gravityScale = savedGravity;
        puzzleRoomActive = false;
    }

    public void ChangeSize(float scale)
    {
        if(Player != null)
        Player.transform.localScale = new Vector3(scale, scale, 1f);
        else
        {
            FindPlayer();
            if(Player!=null)
                 Player.transform.localScale = new Vector3(scale, scale, 1f);
        }
    }
    public void FindPlayer()
    {
        Player = GameObject.FindWithTag("Player");
        if(Player!=null)
        {   
            move = Player.GetComponent<playerMovement>();
            rb = Player.GetComponent<Rigidbody2D>();   // #28
            playerFound = true;
        }
    }

    public bool IsPlayerFound()
    {
        return playerFound;
    }

    public void LastScene(string name)
    {lastscene = name;}

    public void CurrentScene(string name)
    {currentScene = name;}

    public string GetLastScene()
    {return lastscene;}

    public string GetCurrentScene()
    {
        currentScene = SceneManager.GetActiveScene().name;
        return currentScene;
    }

    public Vector2 GetLastPlayerPos()
    {
        return LastPos;
    }

    public void LastPlayerPos(Vector2 x)
    {
        LastPos = x;
    }




    public float GetMove()
    {
        if(move!=null)
        {
        return move.speed;
        }
        else
        {
        return 5;
        }
    }
    public float GetDash()
    {
        if(move!=null)
        {
        return move.dashSpeed;
        }
        else
        {
          return 7;  
        }
    }
     public float GetJumpPower()
    {
        if(move!=null)
        {
        return move.jumpForce;
        }
        else
        {
          return 7;  
        }
    }

    public void ClearInventory()
    {
        if(inventoryManager==null){inventoryManager = FindAnyObjectByType<InventoryManager>();}
        if(inventoryManager != null) inventoryManager.RemoveInventory();   // #52
    }

    public void AddMap()
    {
        // Safety check so you never accidentally spawn two maps
    if (spawnedClone == null)
    {
        spawnedClone = Instantiate(Map);
        map = true;
    }
    }
    public void RemoveMap()
    {
        if (spawnedClone != null)
        {
            Destroy(spawnedClone);
        }
        map = false;
    }
    


}