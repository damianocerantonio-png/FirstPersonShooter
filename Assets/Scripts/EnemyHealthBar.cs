using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    public EnemyController enemy;
    public Image healthFill;

    private float maxHealth;

    void Start()
    {
        if (enemy != null)
        {
            maxHealth = enemy.maxHealth;
        }
    }

    void Update()
    {
        if (enemy != null)
        {
            float ratio = enemy.health / maxHealth;
            healthFill.fillAmount = ratio;
        }

        // guarda la camera
        transform.LookAt(Camera.main.transform);
    }
}