using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConsumablePanelUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject panel;
    public Button toggleButton;
    public Transform slotContainer;
    public GameObject slotPrefab;

    private bool isOpen = false;
    private List<GameObject> activeSlots = new();

    private PlayerInventory playerInventory;

    void Start()
    {
        if (toggleButton != null)
            toggleButton.onClick.AddListener(TogglePanel);
        else
            Debug.LogError("❌ ToggleButton not assigned in Inspector!");

        playerInventory = FindObjectOfType<PlayerInventory>();
        if (playerInventory == null)
            Debug.LogError("❌ No PlayerInventory found in scene!");

        if (panel != null)
            panel.SetActive(false);
    }

    public void TogglePanel()
    {
        if (panel == null) return;

        isOpen = !isOpen;
        panel.SetActive(isOpen);

        if (isOpen)
            RefreshSlots();
    }

    public void RefreshSlots()
    {
        Debug.Log("[ConsumableUI] RefreshSlots called");

        if (playerInventory == null)
        {
            Debug.LogError("❌ No PlayerInventory reference!");
            return;
        }

        StartCoroutine(ClearSlotsThenRebuild());
    }

    private IEnumerator ClearSlotsThenRebuild()
    {
        var layout = slotContainer.GetComponent<HorizontalOrVerticalLayoutGroup>();
        if (layout != null) layout.enabled = false;

        yield return new WaitForEndOfFrame();

        foreach (var slot in activeSlots)
            if (slot != null)
                Destroy(slot);

        activeSlots.Clear();

        if (layout != null) layout.enabled = true;

        List<GameSession.ConsumableStack> items = playerInventory.GetAllItems();
        Debug.Log($"[ConsumableUI] Found {items.Count} items in PlayerInventory");

        foreach (var stack in items)
        {
            GameObject spawnerObj = Instantiate(slotPrefab, slotContainer);
            activeSlots.Add(spawnerObj);

            Transform bagItem = spawnerObj.transform.Find("BagItem");
            if (bagItem == null)
            {
                Debug.LogError("❌ ItemSpawner prefab is missing a child named 'BagItem'!");
                continue;
            }

            Transform iconTransform = bagItem.Find("Icon");
            Transform qtyTransform = bagItem.Find("Quantity");
            Transform useLabelTransform = bagItem.Find("Use");

            if (iconTransform == null || qtyTransform == null || useLabelTransform == null)
            {
                Debug.LogError("❌ BagItem is missing one of: Icon / Quantity / Use!");
                continue;
            }

            Image icon = iconTransform.GetComponent<Image>();
            TextMeshProUGUI qty = qtyTransform.GetComponent<TextMeshProUGUI>();
            Button button = bagItem.GetComponent<Button>();

            if (icon == null || qty == null || button == null)
                continue;

            var def = GameSession.Instance.consumableDb?.GetById(stack.id);
            if (def != null && def.icon != null)
            {
                icon.sprite = def.icon;
                Debug.Log($"✅ Set icon for {stack.id} -> {def.icon.name}");
            }
            else
            {
                Debug.LogWarning($"⚠️ No icon found for {stack.id}");
            }

            qty.text = stack.count.ToString();

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                bool used = playerInventory.UseItem(stack.id);
                if (used) RefreshSlots();
            });
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)slotContainer);
    }

}
