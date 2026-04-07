using UnityEngine;

public class GameManager : MonoBehaviour
{
    void Update()
    {
        if (GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            Debug.Log("HAI VINTO!");
            Time.timeScale = 0f;
        }
    }
}