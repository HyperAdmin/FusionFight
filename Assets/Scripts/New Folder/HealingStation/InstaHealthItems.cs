using UnityEngine;

public class HealingItem : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip heal;

    [Header("Healing")]
    public int healAmount = 20;

    private void OnMouseDown()
    {
        Player player = FindObjectOfType<Player>();

        if (player != null)
        {
            player.Heal(healAmount);
            audioSource.PlayOneShot(heal);

            if (TooltipManager.Instance != null)
                TooltipManager.Instance.HideTooltip();

            Destroy(gameObject);
        }
        else
        {
            Debug.LogWarning("❌ No Player found in scene!");
        }
    }

    private void OnMouseExit()
    {
        if (TooltipManager.Instance != null)
            TooltipManager.Instance.HideTooltip();
    }
}
