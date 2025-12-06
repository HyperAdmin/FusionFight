using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class MapCamManager : MonoBehaviour
{
    [Header("Camera Settings")]
    public float cameraSpeed;
    public Transform camPos;
    public Transform camLowestPoint;
    public Transform camHighestPoint;
    public MapManager mapMan;

    [Header("Mouse Scroll")]
    public float edgeScrollZone = 50f;
    public float edgeScrollSpeed = 3f;

    void Start()
    {
        mapMan = GameObject.FindWithTag("MapManager").GetComponent<MapManager>();
        camHighestPoint = mapMan.GetPeak();
        camLowestPoint = mapMan.GetLowest();
    }
    void Update()
    {
        float moveY = 0f;

        if (Input.GetKey(KeyCode.W))
        {
            moveY += 1f;
        }
        if (Input.GetKey(KeyCode.S))
        {
            moveY -= 1f;
        }

        Vector3 mousePos = Input.mousePosition;
        if (mousePos.y >= Screen.height - edgeScrollZone)
        {
            moveY += 1f;
        }
        else if (mousePos.y <= edgeScrollZone)
        {
            moveY -= 1f;
        }

        if (camPos != null && (camHighestPoint != null && camLowestPoint != null))
        {
            Vector3 target = camPos.position + new Vector3(0, moveY * cameraSpeed * Time.deltaTime, 0);
            float clampedY = Mathf.Clamp(target.y, camLowestPoint.position.y, camHighestPoint.position.y);

            camPos.position = new Vector3(camPos.position.x, clampedY, camPos.position.z);
        }
    }
}
