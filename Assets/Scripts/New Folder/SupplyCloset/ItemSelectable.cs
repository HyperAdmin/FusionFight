using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(Collider2D))]
public class ItemSelectable : MonoBehaviour
{
    public AudioSource clickSound;
    private void PlayClickSound()
    {
        if (clickSound == null) return;

        AudioSource temp = Instantiate(clickSound, transform.position, Quaternion.identity);

        temp.Play();

        Destroy(temp.gameObject, temp.clip.length);
    }
    
    [HideInInspector] public ItemSelectionManager manager;

    [Header("Visuals")]
    public float hoverRaiseAmount = 0.2f;
    public float hoverSpeed = 5f;

    [Header("Item Data")]
    public string consumableId;
    public int amount = 1;

    private Vector3 _basePos;
    private Vector3 _targetPos;

    void Start()
    {
        _basePos = transform.localPosition;
        _targetPos = _basePos;
    }

    void Update()
    {
        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            _targetPos,
            Time.deltaTime * hoverSpeed
        );
    }

    void OnMouseEnter() => _targetPos = _basePos + Vector3.up * hoverRaiseAmount;
    void OnMouseExit() => _targetPos = _basePos;

    void OnMouseDown()
    {
        if (manager != null)
        {
            PlayClickSound();
            TooltipManager.Instance.HideTooltip();
            manager.Pickup(this);
        }
    }
}
