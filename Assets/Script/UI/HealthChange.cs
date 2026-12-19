using UnityEngine;
using UnityEngine.UI;
using System.Collections;


public class HealthChange : MonoBehaviour
{

[SerializeField] private int health = 12;
//int maxHealth = 12;
[SerializeField] private Image H1;
[SerializeField] private Image H2;
[SerializeField] private Image H3;
[SerializeField] private Sprite Full;
[SerializeField] private Sprite P1;
[SerializeField] private Sprite P2;
[SerializeField] private Sprite P3;
[SerializeField] private Sprite Empt;




[SerializeField] private Image Claire;
[SerializeField] private Sprite HealthyClaire;
[SerializeField] private Sprite PartialDamageClaire;
[SerializeField] private Sprite FullDamageClaire;
[SerializeField] private GameObject canvasPrefab;

private PlayerHealth playerHealthScript;
 private int lastHealth;
private Coroutine h1Flash, h2Flash, h3Flash;
private GameObject DeathScreen; 

private bool on;
[SerializeField] private UIAnimation uiAnimation;


 [Header("Flash Settings")]
[SerializeField] private Color flashColor = Color.red;
[SerializeField] private float flashDuration = 0.15f;


void Start()
{
on = true;
GameObject Player = GameObject.FindWithTag("Player");
if (Player == null) return;   // #7
playerHealthScript = Player.GetComponent<PlayerHealth>();
health = playerHealthScript.health;   
lastHealth = health;
}


void Update()
{

    if (playerHealthScript == null) return;   // #7
    health = playerHealthScript.health;

    if (health == lastHealth) return;

    bool tookDamage = health < lastHealth;
    lastHealth = health;


    Sprite prevH1 = H1.sprite;
    Sprite prevH2 = H2.sprite;
    Sprite prevH3 = H3.sprite;


    // #8: replaces the 13-branch if/else (same sprites for every value 0-12)
    H1.sprite = Heart(Mathf.Clamp(health, 0, 4));
    H2.sprite = Heart(Mathf.Clamp(health - 4, 0, 4));
    H3.sprite = Heart(Mathf.Clamp(health - 8, 0, 4));
    Claire.sprite = health >= 9 ? HealthyClaire : health >= 5 ? PartialDamageClaire : FullDamageClaire;

    if(health<=0)
    {
    H1.sprite = Empt;
    H2.sprite = Empt;
    H3.sprite = Empt;
    Claire.sprite = FullDamageClaire;         
    Instantiate(canvasPrefab); 
    // #6: health is now reset by DeathEvent (Respawn / Exit), not here
    }


    if (tookDamage)
        {
            if (H1.sprite != prevH1) TriggerFlash(H1, ref h1Flash);
            if (H2.sprite != prevH2) TriggerFlash(H2, ref h2Flash);
            if (H3.sprite != prevH3) TriggerFlash(H3, ref h3Flash);
        }


}



    // #8: sprite for one heart from the HP left in it (0-4)
    private Sprite Heart(int hp)
    {
        if (hp == 4) return Full;
        if (hp == 3) return P1;
        if (hp == 2) return P2;
        if (hp == 1) return P3;
        return Empt;
    }

 private void TriggerFlash(Image heart, ref Coroutine flashRoutine)
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashRed(heart));
    }

    private IEnumerator FlashRed(Image heart)
    {
       RectTransform rect = heart.rectTransform;
        Vector3 originalScale = Vector3.one;
        Vector2 originalPos = rect.anchoredPosition;

        heart.color = flashColor;
        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            float t = elapsed / flashDuration;

            heart.color = Color.Lerp(flashColor, Color.white, t);

            rect.localScale = Vector3.Lerp(originalScale * 0.8f, originalScale, t);

            float shakeX = Mathf.Sin(t * Mathf.PI * 6f) * (1f - t) * 5f;
            rect.anchoredPosition = originalPos + new Vector2(shakeX, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        heart.color = Color.white;
        rect.localScale = originalScale;
        rect.anchoredPosition = originalPos;
    }


    public void ToggleHUDImages()
    {
        if(on == true)
        {
        uiAnimation.CloseWindow();
        on = false;
        }
        else if(on == false)
        {
        uiAnimation.OpenWindow();
        on = true;

        }

    }

    

}