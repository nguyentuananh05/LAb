using UnityEngine;

public class GameOverPanel : MonoBehaviour
{
    public PlayerHealth player;
    public GameObject panel;

    void Start()
    {
        panel.SetActive(false);
        player.OnDeath += ShowGameOver;
    }

    void ShowGameOver()
    {
        panel.SetActive(true);
    }
}
