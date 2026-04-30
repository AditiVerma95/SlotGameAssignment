using System.Collections;
using UnityEngine;
using DG.Tweening;

public class SpinManager : MonoBehaviour
{
    [Header("Reels")]
    public ReelMoveManager reel1;
    public ReelMoveManager reel2;
    public ReelMoveManager reel3;

    [Header("Pop-Up UI")]
    public CanvasGroup mainPopUpGroup; 
    public GameObject winText;
    public GameObject niceTryText;
    public GameObject loseText;

    private bool isSpinning = false;

    private void Start()
    {
        // Start with the result UI hidden
        mainPopUpGroup.alpha = 0;
        mainPopUpGroup.gameObject.SetActive(false);
    }

    public void SpinButtonPressed()
    {
        if (isSpinning) return;

        AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonClick);

        HidePopUp();
        
        // Pick the symbols before we start moving so the reels know their destination
        SymbolType[] result = SpinInternal();
        StartCoroutine(SpinSequence(result));
    }

    IEnumerator SpinSequence(SymbolType[] result)
    {
        isSpinning = true;
        AudioManager.Instance.PlaySFX(AudioManager.Instance.spinSound);

        // Stagger the reel starts to make it look more natural
        reel1.SpinTo(result[0]);
        yield return new WaitForSeconds(0.15f);
        reel2.SpinTo(result[1]);
        yield return new WaitForSeconds(0.15f);
        reel3.SpinTo(result[2]);

        // Wait for all animations to finish (spin time + settle time + small buffer)
        yield return new WaitForSeconds(2.3f);

        DetermineResult(result);
        isSpinning = false;
    }

    private void DetermineResult(SymbolType[] res)
    {
        // Reset text states before showing the new result
        winText.SetActive(false);
        niceTryText.SetActive(false);
        loseText.SetActive(false);

        // Jackpot: All three match
        if (res[0] == res[1] && res[1] == res[2])
        {
            winText.SetActive(true);
            AudioManager.Instance.PlaySFX(AudioManager.Instance.winSound);
        }
        // Small Win/Near Miss: Any two match
        else if (res[0] == res[1] || res[1] == res[2] || res[0] == res[2])
        {
            niceTryText.SetActive(true);
            AudioManager.Instance.PlaySFX(AudioManager.Instance.loseSound);
        }
        // Total loss
        else
        {
            loseText.SetActive(true);
            AudioManager.Instance.PlaySFX(AudioManager.Instance.loseSound);
        }

        ShowPopUp();
    }

    private void ShowPopUp()
    {
        mainPopUpGroup.gameObject.SetActive(true);
        
        // Punchy scale-in effect using DOTween
        mainPopUpGroup.transform.localScale = Vector3.one * 0.7f;
        mainPopUpGroup.DOFade(1f, 0.4f);
        mainPopUpGroup.transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack);
    }

    private void HidePopUp()
    {
        // Fade out and disable object once it's invisible
        mainPopUpGroup.DOFade(0f, 0.2f).OnComplete(() => {
            mainPopUpGroup.gameObject.SetActive(false);
        });
    }

    private SymbolType[] SpinInternal()
    {
        // Just generating a random array of 3 symbols
        return new SymbolType[] { GetRandomSymbol(), GetRandomSymbol(), GetRandomSymbol() };
    }

    // Cast random int to the SymbolType enum
    private SymbolType GetRandomSymbol() => (SymbolType)Random.Range(0, 4);
}