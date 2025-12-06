using System.Collections;
using UnityEngine;

public class CameraShaker : MonoBehaviour
{
    Vector3 _basePos;
    Coroutine _co;

    void Awake() => _basePos = transform.localPosition;

    public void Shake(float intensity, float duration)
    {
        intensity = Mathf.Max(0f, intensity);
        if (_co != null) StopCoroutine(_co);
        _co = StartCoroutine(CoShake(intensity, duration));
    }

    IEnumerator CoShake(float intensity, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            var offset = new Vector3(
                (Mathf.PerlinNoise(Time.time * 20f, 0f) - 0.5f),
                (Mathf.PerlinNoise(0f, Time.time * 20f) - 0.5f),
                0f) * (intensity * 0.2f);
            transform.localPosition = _basePos + offset;
            yield return null;
        }
        transform.localPosition = _basePos;
        _co = null;
    }
}
