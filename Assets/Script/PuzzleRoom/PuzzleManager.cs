using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PuzzleManager : MonoBehaviour
{
    public MatchingCard firstCard;
    public MatchingCard secondCard;
    public int totalMatchesNeeded = 2;
    private int matches = 0;

    public CanvasGroup successPanel;

    void Start()
    {
        successPanel.alpha = 0;
        successPanel.blocksRaycasts = false;
    }

    public void CardRevealed(MatchingCard card)
    {
        if (firstCard == null)
        {
            firstCard = card;
        }
        else if (secondCard == null)
        {
            secondCard = card;

            StartCoroutine(CheckMatch());
        }
    }

    IEnumerator CheckMatch()
    {
        // Jika pasangan cocok
        if (firstCard.cardId == secondCard.cardId)
        {
            firstCard.SetMatched();
            secondCard.SetMatched();
            matches++;

            yield return new WaitForSeconds(0.3f);

            if (matches >= totalMatchesNeeded)
            {
                yield return new WaitForSeconds(0.5f);
                ShowSuccessPanel();
            }
        }
        else
        {
            yield return new WaitForSeconds(0.8f);

            firstCard.FlipBack();
            secondCard.FlipBack();
        }

        firstCard = null;
        secondCard = null;
    }

    void ShowSuccessPanel()
    {
        successPanel.alpha = 1;
        successPanel.blocksRaycasts = true;
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
