using System.Collections;
using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Movement & Map Bounds")]
    public float moveSpeed = 5f;
    public float mapHalfWidth = 21.38f;
    public float mapHalfHeight = 10.07f;
    private Rigidbody2D rb;
    private Vector2 movement;

    [Header("Game Stats")]
    public float maxOxygen = 100f;
    public float currentOxygen;
    public float oxygenDrainPerSecond = 1.5f;
    public int score = 0;
    public int goldScoreValue = 15;
    public float oxygenRestoreAmount = 30f;
    public int lives = 3;

    [Header("UI References")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI oxygenText;
    public TextMeshProUGUI livesText;

    private bool isInvincible = false;
    private bool isDead = false;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        Time.timeScale = 1f;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentOxygen = maxOxygen;
        UpdateUI();
    }

    public void SetMapBounds(float halfWidth, float halfHeight)
    {
        mapHalfWidth = halfWidth;
        mapHalfHeight = halfHeight;
    }

    void Update()
    {
        if (isDead) return;

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        // Quay mặt nhân vật theo hướng di chuyển trái/phải
        if (spriteRenderer != null)
        {
            if (movement.x > 0.01f)
                spriteRenderer.flipX = false;
            else if (movement.x < -0.01f)
                spriteRenderer.flipX = true;
        }

        currentOxygen -= Time.deltaTime * oxygenDrainPerSecond;
        if (currentOxygen <= 0f)
        {
            currentOxygen = 0f;
            UpdateUI();
            Die();
            return;
        }

        UpdateUI();
    }

    void FixedUpdate()
    {
        if (isDead || rb == null) return;

        rb.linearVelocity = movement.normalized * moveSpeed;

        float clampedX = Mathf.Clamp(transform.position.x, -(mapHalfWidth - 0.5f), mapHalfWidth - 0.5f);
        float clampedY = Mathf.Clamp(transform.position.y, -(mapHalfHeight - 0.5f), mapHalfHeight - 0.5f);
        transform.position = new Vector3(clampedX, clampedY, 0f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead) return;

        if (collision.CompareTag("Shark") && !isInvincible)
        {
            lives--;
            if (lives <= 0)
            {
                lives = 0;
                UpdateUI();
                Die();
            }
            else
            {
                UpdateUI();
                StartCoroutine(InvincibilityFlash());
            }
        }
        else if (collision.CompareTag("Gold"))
        {
            score += goldScoreValue;
            Destroy(collision.gameObject);
            UpdateUI();
        }
        else if (collision.CompareTag("OxygenTank"))
        {
            currentOxygen = Mathf.Min(maxOxygen, currentOxygen + oxygenRestoreAmount);
            Destroy(collision.gameObject);
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (oxygenText != null)
            oxygenText.text = "Oxygen: " + Mathf.CeilToInt(currentOxygen) + "%";

        if (livesText != null)
            livesText.text = "Lives: " + lives;
    }

    IEnumerator InvincibilityFlash()
    {
        isInvincible = true;
        for (int i = 0; i < 6; i++)
        {
            if (spriteRenderer != null)
                spriteRenderer.color = new Color(1f, 0.3f, 0.3f, 0.5f);
            yield return new WaitForSeconds(0.125f);

            if (spriteRenderer != null)
                spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(0.125f);
        }
        isInvincible = false;
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
        Debug.Log("GAME OVER!");
        Time.timeScale = 0f;
    }
}