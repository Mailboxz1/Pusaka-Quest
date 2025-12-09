using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FadePanel : MonoBehaviour
{
    public Image panel;            // assign di inspector (Image component)
    public float fadeDuration = 1f;

    void Awake()
    {
        // safeguard: jika belum diassign coba ambil Image di GameObject ini
        if (panel == null) panel = GetComponent<Image>();
    }

    // public IEnumerator sehingga caller bisa yield StartCoroutine(...)
    public IEnumerator FadeIn()
    {
        float t = 0f;
        Color c = panel.color;
        c.a = 1f;
        panel.color = c;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(1f, 0f, t / fadeDuration);
            panel.color = c;
            yield return null;
        }

        // pastikan alpha = 0 di akhir
        c.a = 0f;
        panel.color = c;
        yield break;
    }

    public IEnumerator FadeOut()
    {
        float t = 0f;
        Color c = panel.color;
        c.a = 0f;
        panel.color = c;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(0f, 1f, t / fadeDuration);
            panel.color = c;
            yield return null;
        }

        c.a = 1f;
        panel.color = c;
        yield break;
    }
}
