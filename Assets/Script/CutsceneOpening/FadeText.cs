using System.Collections;
using UnityEngine;
using TMPro;

public class FadeText : MonoBehaviour
{
    public TextMeshProUGUI text;
    public float duration = 1f;

    void Awake()
    {
        if (text == null)
            text = GetComponent<TextMeshProUGUI>();
    }

    // --- Fade In ---
    public IEnumerator FadeInCoroutine()
    {
        float t = 0f;
        Color c = text.color;
        c.a = 0f;
        text.color = c;

        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(0f, 1f, t / duration);
            text.color = c;
            yield return null;
        }
    }

    // --- Fade Out ---
    public IEnumerator FadeOutCoroutine()
    {
        float t = 0f;
        Color c = text.color;
        c.a = 1f;
        text.color = c;

        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(1f, 0f, t / duration);
            text.color = c;
            yield return null;
        }
    }
}
