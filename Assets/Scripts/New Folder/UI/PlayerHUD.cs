using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [Header("Health")]
    public Slider healthSlider;
    public Image fillImage;
    public TextMeshProUGUI healthText;

    [Header("Actions")]
    public TextMeshProUGUI actionText;

    private Player player;
    private BattleManager bm;

    [Header("Settings")]
    public float healthLerpSpeed = 10f;

    void Start()
    {
        player = FindObjectOfType<Player>();
        if (player == null)
        {
            Debug.LogError("[PlayerHUD] ❌ No Player found in scene!");
            return;
        }

        bm = FindObjectOfType<BattleManager>();
        if (healthSlider != null)
        {
            healthSlider.interactable = false;
            healthSlider.minValue = 0;
            healthSlider.maxValue = player.maxHealth;
            healthSlider.value = player.health;
        }

        if (fillImage != null)
            fillImage.color = Color.green;
    }

    void Update()
    {
        if (player == null || healthSlider == null)
            return;

        healthSlider.maxValue = player.maxHealth;
        healthSlider.value = Mathf.Lerp(healthSlider.value, player.health, Time.deltaTime * healthLerpSpeed);

        if (healthText != null)
            healthText.text = $"HP: {player.health} / {player.maxHealth}";

        if (bm != null && actionText != null)
        {
            actionText.text = $"Actions: {bm.currentEnergy} / {bm.maxEnergy}";
        }
        else if (actionText != null)
        {
            actionText.text = $"Actions: —";
        }
    }
}
