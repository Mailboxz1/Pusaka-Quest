using UnityEngine;
using System.Collections;

public class SlideUI : MonoBehaviour
{
    public RectTransform rect;
    public Vector2 startPos;
    public Vector2 endPos;

    void Awake()
    {
        if (rect == null)
            rect = GetComponent<RectTransform>();

        rect.anchoredPosition = startPos; // mulai dari posisi offscreen
    }

    public IEnumerator SlideIn(float duration = 0.6f)
    {
        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            rect.anchoredPosition = Vector2.Lerp(startPos, endPos, t / duration);
            yield return null;
        }
    }

    public IEnumerator SlideOut(float duration = 0.6f)
    {
        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            rect.anchoredPosition = Vector2.Lerp(endPos, startPos, t / duration);
            yield return null;
        }
    }
}
