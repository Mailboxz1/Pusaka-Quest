using UnityEngine;
using TMPro;
using System.Collections;

public class FadeTextMainHall : MonoBehaviour
{
    public TextMeshProUGUI tmp;
    void Awake()
    {
        if (tmp == null)
            tmp = GetComponent<TextMeshProUGUI>();

        Color c = tmp.color;
        c.a = 0;
        tmp.color = c;
    }

    public IEnumerator FadeIn(float dur = 0.7f)
    {
        float t = 0;
        while (t < dur)
        {
            t += Time.deltaTime;
            Color c = tmp.color;
            c.a = Mathf.Lerp(0, 1, t / dur);
            tmp.color = c;
            yield return null;
        }
    }

    public IEnumerator FadeOut(float dur = 0.7f)
    {
        float t = 0;
        while (t < dur)
        {
            t += Time.deltaTime;
            Color c = tmp.color;
            c.a = Mathf.Lerp(1, 0, t / dur);
            tmp.color = c;
            yield return null;
        }
    }
}
