using UnityEngine;
using UnityEngine.UI;

public class HealingScene : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip doors;

    [Header("UI Buttons")]
    public Button openBinButton;
    public Button requestItemButton;

    [Header("Animation")]
    public Animator binAnimator;

    [Header("Item Slots")]
    public Transform itemSpawnPoint;
    public GameObject[] normalItems;
    public GameObject specialItem;

    [Header("Hover Blocking")]
    public Collider2D hoverBlocker;


    [Header("Shopkeep Logic")]
    [Range(0f, 1f)] public float baseSpecialChance = 0.05f;
    [Range(0f, 1f)] public float chanceIncrement = 0.05f;
    private float currentSpecialChance;
    private bool isOpen = false;

    public float spawnTime;

    private void Start()
    {
        SpawnItem();
        openBinButton.onClick.AddListener(OpenBin);
        requestItemButton.onClick.AddListener(RequestItem);

        currentSpecialChance = baseSpecialChance;
    }

    private void OpenBin()
    {
        if (isOpen) return;
        isOpen = true;

        binAnimator.SetTrigger("Open");
        audioSource.PlayOneShot(doors);

        if (hoverBlocker != null)
            hoverBlocker.enabled = false;
    }



    private void RequestItem()
    {
        if (!isOpen) return;
        isOpen = false;

        binAnimator.SetTrigger("Close");
        audioSource.PlayOneShot(doors);

        if (hoverBlocker != null)
            hoverBlocker.enabled = true;

        Invoke(nameof(SpawnItem), spawnTime);
    }


    private void SpawnItem()
    {
        GameObject itemToSpawn;

        if (Random.value <= currentSpecialChance)
        {
            itemToSpawn = specialItem;
            currentSpecialChance = baseSpecialChance;
        }
        else
        {
            int index = Random.Range(0, normalItems.Length);
            itemToSpawn = normalItems[index];
            currentSpecialChance += chanceIncrement;
            currentSpecialChance = Mathf.Clamp01(currentSpecialChance);
        }

        Instantiate(itemToSpawn, itemSpawnPoint.position, Quaternion.identity, itemSpawnPoint);
    }
}
