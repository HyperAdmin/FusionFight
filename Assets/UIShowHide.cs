using UnityEngine;
using UnityEngine.UI;

public class UIShowHideGroup : MonoBehaviour
{
    [Header("UI Elements to Control")]
    public GameObject panel;
    public Button button1; 
    public Button button2;
    public Image imageToToggle;

    public void ShowAll()
    {
        if (panel) panel.SetActive(true);
        if (button1) button1.gameObject.SetActive(false);
        if (button2) button2.gameObject.SetActive(false);
        if (imageToToggle) imageToToggle.gameObject.SetActive(false);
    }

    public void HideAll()
    {
        if (panel) panel.SetActive(false);
        if (button1) button1.gameObject.SetActive(true);
        if (button2) button2.gameObject.SetActive(true);
        if (imageToToggle) imageToToggle.gameObject.SetActive(true);
    }
}
