using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ReelMoveManager : MonoBehaviour
{
    public RectTransform content;

    [Header("Config")]
    public float spinSpeed = 2000f;
    public float spinDuration = 1.5f;
    public float symbolStep = 107f;

    [Header("New Boundaries")]
    public float topPosition = -160f; 
    public float bottomPosition = 160f; 

    public List<SymbolType> symbols; 
    
    private bool isSpinning;

    public void SpinTo(SymbolType targetSymbol)
    {
        // Prevent overlapping spins
        if (isSpinning) return;
        StartCoroutine(SpinRoutine(targetSymbol));
    }

    IEnumerator SpinRoutine(SymbolType targetSymbol)
    {
        isSpinning = true;
        float timer = 0f;
        
        // Height of one full symbol loop
        float totalRange = Mathf.Abs(bottomPosition - topPosition); 

        // 1. High speed blur phase
        while (timer < spinDuration)
        {
            content.anchoredPosition -= new Vector2(0, spinSpeed * Time.deltaTime);

            // Standard wrap-around logic to keep symbols looping
            if (content.anchoredPosition.y < topPosition)
            {
                content.anchoredPosition += new Vector2(0, totalRange);
            }
            
            timer += Time.deltaTime;
            yield return null;
        }

        // 2. Find where the winning symbol lives in the list
        int targetIndex = symbols.IndexOf(targetSymbol);
        
        // Convert that list index into an actual Y coordinate
        float targetY = topPosition + (targetIndex * symbolStep);

        // 3. Landing logic
        float currentY = content.anchoredPosition.y;

        // Force targetY to be "ahead" of current position so the reel keeps moving down
        while (targetY > currentY)
        {
            targetY -= totalRange;
        }

        // Use DOTween for the nice "bounce" effect at the end
        yield return content.DOAnchorPosY(targetY, 0.6f)
            .SetEase(Ease.OutBack)
            .WaitForCompletion();

        // 4. Reset coordinates
        // Snap back to the basic range so Y values don't grow to infinity over time
        float finalVisualY = topPosition + (targetIndex * symbolStep);
        content.anchoredPosition = new Vector2(content.anchoredPosition.x, finalVisualY);

        isSpinning = false;
    }
}