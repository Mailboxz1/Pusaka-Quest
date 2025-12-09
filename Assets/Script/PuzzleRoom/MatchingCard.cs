using UnityEngine;
using UnityEngine.UI;

public class MatchingCard : MonoBehaviour
{
    public int cardId;        // ID pasangannya
    public Sprite frontSprite;
    public Sprite backSprite;

    private Image img;
    private Button btn;
    private PuzzleManager manager;
    private bool isFlipped = false;
    private bool matched = false;

    void Start()
    {
        img = GetComponent<Image>();
        btn = GetComponent<Button>();
        manager = FindObjectOfType<PuzzleManager>();

        img.sprite = backSprite;
        btn.onClick.AddListener(OnClickCard);
    }

    public void OnClickCard()
    {
        if (matched || isFlipped) return;

        FlipFront();
        manager.CardRevealed(this);
    }

    public void FlipFront()
    {
        img.sprite = frontSprite;
        isFlipped = true;
    }

    public void FlipBack()
    {
        img.sprite = backSprite;
        isFlipped = false;
    }

    public void SetMatched()
    {
        matched = true;
    }
}
