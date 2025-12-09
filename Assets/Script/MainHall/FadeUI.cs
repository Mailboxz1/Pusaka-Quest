using UnityEngine;
using System.Collections;

public class FadeUI : MonoBehaviour
{
    public CanvasGroup group;

    void Awake()
    {
        if (group == null)
            group = GetComponent<CanvasGroup>();

        group.alpha = 0; 
    }

    public IEnumerator FadeIn(float dur = 0.6f)
    {
        float t = 0;
        while (t < dur)
        {
            t += Time.deltaTime;
            group.alpha = Mathf.Lerp(0, 1, t / dur);
            yield return null;
        }
    }

    public IEnumerator FadeOut(float dur = 0.6f)
    {
        float t = 0;
        while (t < dur)
        {
            t += Time.deltaTime;
            group.alpha = Mathf.Lerp(1, 0, t / dur);
            yield return null;
        }
    }
}
