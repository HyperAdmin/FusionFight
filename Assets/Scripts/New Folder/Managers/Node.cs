using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Node : MonoBehaviour
{
    public AudioSource clickSound;


    [Header("Node Data")]
    public string nodeId;
    public string sceneName;
    public List<Node> neighbors = new();
    public bool visited = false;
    public bool isBoss = false;

    [Header("Enemy Settings (for Fight nodes)")]
    public int minEnemies = 1;
    public int maxEnemies = 3;
    public bool isBossNode = false;

    [Header("Visuals")]
    public SpriteRenderer spriteRenderer;
    public Color normalColor = Color.gray;
    public Color activeColor = Color.white;
    public Color bossGlowColor = new Color(1f, 0.2f, 0.2f);

    [Header("Runtime")]
    [SerializeField] private bool interactable = false;
    private Coroutine pulseRoutine;
    private bool initialized = false;

    void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        Debug.Log($"[Node:{name}] Awake called (visited={visited}, interactable={interactable})");
    }

    void Start()
    {
        if (!initialized)
        {
            Debug.Log($"[Node:{nodeId}] Start() initializing visuals. interactable={interactable}");
            ApplyVisualState();
            initialized = true;
        }
    }
    public void SetInteractable(bool value)
    {
        interactable = value;
        initialized = true;

        Debug.Log($"[Node:{nodeId}] SetInteractable({value}) called. visited={visited}");

        ApplyVisualState();

        if (isBoss)
        {
            if (interactable && pulseRoutine == null)
                pulseRoutine = StartCoroutine(PulseGlow());
            else if (!interactable && pulseRoutine != null)
            {
                StopCoroutine(pulseRoutine);
                pulseRoutine = null;
                spriteRenderer.color = normalColor;
            }
        }
    }

    private void ApplyVisualState()
    {
        if (spriteRenderer == null) return;

        if (visited)
            spriteRenderer.color = activeColor;
        else
            spriteRenderer.color = interactable ? activeColor : normalColor;
    }

    private IEnumerator PulseGlow()
    {
        float t = 0f;
        while (true)
        {
            t += Time.deltaTime * 2f;
            float pulse = (Mathf.Sin(t) + 1f) / 2f;
            Color glow = Color.Lerp(activeColor, bossGlowColor, pulse);
            spriteRenderer.color = glow;
            yield return null;
        }
    }

    private void PlayClickSound()
    {
        if (clickSound != null)
            clickSound.Play();
    }

    void OnMouseDown()
    {
        Debug.Log($"[Node:{nodeId}] Clicked | interactable={interactable} | visited={visited}");

        PlayClickSound();
        if (interactable && MapProgression.Instance != null)
        {
            MapProgression.Instance.MoveTo(this);
        }
        else if (!interactable)
        {
            Debug.LogWarning($"[Node:{nodeId}] ❌ Click ignored. Node not interactable.");
        }
    }

}
