using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class MainHallCutscene : MonoBehaviour
{
    public SlideUI npcSlide;
    public SlideUI bubbleSlide;
    public FadeUI bubbleFade;

    // DIUBAH: dari FadeText → FadeTextMainHall
    public FadeTextMainHall dialogText;

    public FadeUI puzzleButtonFade;

    public float delayBeforeNPC = 0.6f;
    public float delayBeforeBubble = 0.4f;
    public float delayBeforeText = 0.4f;

    void Start()
    {
        StartCoroutine(RunCutscene());
    }

    IEnumerator RunCutscene()
    {
        // 1. Tunggu sedikit setelah masuk scene
        yield return new WaitForSeconds(delayBeforeNPC);

        // 2. NPC Masuk
        yield return StartCoroutine(npcSlide.SlideIn(0.6f));

        // 3. Bubble Masuk
        yield return new WaitForSeconds(delayBeforeBubble);
        yield return StartCoroutine(bubbleSlide.SlideIn(0.6f));

        // 4. Bubble Fade-in
        yield return StartCoroutine(bubbleFade.FadeIn(0.4f));

        // 5. Teks Fade-in
        yield return new WaitForSeconds(delayBeforeText);
        yield return StartCoroutine(dialogText.FadeIn(0.7f));

        // 6. Tombol “Mulai Puzzle” Fade-in
        yield return StartCoroutine(puzzleButtonFade.FadeIn(0.6f));

        // 7. Tunggu player klik tombol
        // Cutscene selesai — script berhenti di sini
    }

    public void GoToPuzzleRoom()
    {
        SceneManager.LoadScene("PuzzleRoom");
    }
}
