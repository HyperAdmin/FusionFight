using UnityEngine;

public class CardInteraction : MonoBehaviour
{
    public float hoverHeight = 0.2f;
    public float selectHeight = 0.5f;
    public float moveSpeed = 10f;
    private Cards cardData;

    private Vector3 basePosition;
    private Quaternion baseRotation;
    private Vector3 targetPosition;
    private Quaternion targetRotation;

    private bool isHovered = false;
    private bool isSelected = false;

    void Start()
    {
        CardBehavior cardBehave = GetComponent<CardBehavior>();
        if (cardBehave != null)
            cardData = cardBehave.cardData;
    }
    public void SetBasePosition(Vector3 pos, float rotationAngle)
    {
        basePosition = pos;
        baseRotation = Quaternion.Euler(0, 0, rotationAngle);

        if (!isHovered && !isSelected)
        {
            targetPosition = basePosition;
            targetRotation = baseRotation;
        }
    }

    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * moveSpeed);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * moveSpeed);

        if (isSelected && Input.GetMouseButtonDown(1))
        {
            Deselect();
        }
    }

    public void Deselect()
    {
        isSelected = false;
        isHovered = false;
        targetPosition = basePosition;
        targetRotation = baseRotation;

        if (CardTargetingManager.Instance != null)
            CardTargetingManager.Instance.CancelTargeting();
    }



    void OnMouseEnter()
    {
        if (!isSelected)
        {
            isHovered = true;
            targetPosition = basePosition + Vector3.up * hoverHeight;
        }
    }

    void OnMouseExit()
    {
        if (!isSelected)
        {
            isHovered = false;
            targetPosition = basePosition;
        }
    }

    [System.Obsolete]
    void OnMouseDown()
{
    if (CardTargetingManager.Instance != null && CardTargetingManager.Instance.IsTargeting())
    {
        if (!isSelected)
            return;
    }

    if (!isSelected)
    {
        isSelected = true;
        targetPosition = basePosition + Vector3.up * selectHeight;

        if (cardData != null)
        {
            Player player = FindObjectOfType<Player>();
            CardTargetingManager.Instance.StartTargeting(this, cardData, player);
        }
    }
    else
    {
        Deselect();
    }
}


}
