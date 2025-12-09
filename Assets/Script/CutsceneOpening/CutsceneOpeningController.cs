using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CutsceneOpeningController : MonoBehaviour
{
    public FadePanel fadePanel;      
    public FadeText cutsceneText;    

    public float waitBeforeText = 0.8f;
    public float waitAfterText = 1.0f;

    void Start()
    {
        // --- PAKSA SCENE DIMULAI DALAM KEADAAN GELAP TOTAL ---
        SetPanelBlackInstant();
        SetTextInvisibleInstant();

        StartCoroutine(RunCutscene());
    }

    void SetPanelBlackInstant()
    {
        // Panel langsung 100% gelap
        var c = fadePanel.panel.color;
        c.a = 1f;
        fadePanel.panel.color = c;
    }

    void SetTextInvisibleInstant()
    {
        // Teks langsung alpha 0 (tidak terlihat sama sekali)
        var c = cutsceneText.text.color;
        c.a = 0f;
        cutsceneText.text.color = c;
    }

    IEnumerator RunCutscene()
    {
        // --- STEP 1 ---
        // Biarkan layar hitam beberapa saat
        yield return new WaitForSeconds(waitBeforeText);

        // --- STEP 2 ---
        // Teks muncul perlahan
        yield return StartCoroutine(cutsceneText.FadeInCoroutine());
        yield return new WaitForSeconds(waitAfterText);

        // --- STEP 3 ---
        // Teks memudar perlahan
        yield return StartCoroutine(cutsceneText.FadeOutCoroutine());

        // --- STEP 4 ---
        // Panel hitam memudar → terlihat Main Hall
        yield return StartCoroutine(fadePanel.FadeIn());

        // --- STEP 5 ---
        SceneManager.LoadScene("MainHall");
    }
}
