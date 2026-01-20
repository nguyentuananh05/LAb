using UnityEngine;
using TMPro;

public class UIHealth : MonoBehaviour
{
    public PlayerHealth player;
    public TextMeshProUGUI healthText;

    void Start()
    {
        player.OnHealthChanged += UpdateUI;
    }

    void UpdateUI(int hp)
    {
        healthText.text = "HP: " + hp;
    }
}
