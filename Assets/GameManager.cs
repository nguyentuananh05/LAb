using UnityEngine;

public class GameManager : MonoBehaviour
{
    public PlayerHealth player;
    public GameObject gameOverPanel;

    void Start()
    {
        gameOverPanel.SetActive(false);
        player.OnDeath += () => gameOverPanel.SetActive(true);
    }
}
