using UnityEngine;

public class ClearPrefs : MonoBehaviour
{
    void Start()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log(">>> PlayerPrefs Deleted!");
    }
}
