using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float health;

    [Header("UI")]
    public Image healthBarFill;

    [Header("Hit Feedback")]
    public Image damageOverlay;
    public float flashDuration = 0.2f;

    private float flashTimer = 0f;

    void Start()
    {
        health = maxHealth;
        UpdateUI();

        if (damageOverlay != null)
        {
            Color c = damageOverlay.color;
            c.a = 0f;
            damageOverlay.color = c;
        }
    }

    void Update()
    {
        // fade del rosso
        if (flashTimer > 0)
        {
            flashTimer -= Time.deltaTime;

            Color c = damageOverlay.color;
            c.a = Mathf.Lerp(0, 0.5f, flashTimer / flashDuration);
            damageOverlay.color = c;
        }
    }

    public void TakeDamage(float amount)
    {
        health -= amount;

        Debug.Log("Player HP: " + health);

        UpdateUI();
        ShowDamageEffect();

        if (health <= 0)
        {
            Die();
        }
    }

    void UpdateUI()
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = health / maxHealth;
        }
    }

    void ShowDamageEffect()
    {
        if (damageOverlay != null)
        {
            flashTimer = flashDuration;

            Color c = damageOverlay.color;
            c.a = 0.5f;
            damageOverlay.color = c;
        }
    }

    void Die()
    {
        Debug.Log("GAME OVER");
        Time.timeScale = 0f;
    }
}