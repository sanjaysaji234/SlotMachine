using System.Collections;
using UnityEngine;

public class SlotReel : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] symbolSlots;
    [SerializeField] private Sprite[] symbolSprites;
    [SerializeField] private float spinDuration = 1.5f;
    [SerializeField] private float spinInterval = 0.06f;

    [Header("Speed Curve")]
    [SerializeField] private float slowdownMultiplier = 3f;
    [SerializeField] [Range(0f, 1f)] private float accelerationPhase = 0.25f;
    [SerializeField] [Range(0f, 1f)] private float decelerationPhase = 0.65f;

    public bool IsSpinning { get; private set; }
    public float SpinDuration => spinDuration;
    public int SlotCount => symbolSlots.Length;
    public Sprite[] SymbolSprites => symbolSprites;

    private void Awake()
    {
        // Offset each reel so they don't start identical
        int startIndex = Random.Range(0, symbolSprites.Length);
        for (int i = 0; i < symbolSlots.Length; i++)
        {
            if (symbolSlots[i].sprite == null)
            {
                symbolSlots[i].sprite = symbolSprites[(startIndex + i) % symbolSprites.Length];
            }
        }
    }

    public void Spin(float duration, Sprite[] finalSymbols)
    {
        if (IsSpinning) return;
        StartCoroutine(SpinRoutine(duration, finalSymbols));
    }

    private IEnumerator SpinRoutine(float duration, Sprite[] finalSymbols)
    {
        IsSpinning = true;

        float fastInterval = spinInterval;
        float slowInterval = spinInterval * slowdownMultiplier;
        // Reserve time at the end for finalSymbols to roll in
        float rollDuration = Mathf.Max(0.1f, duration - (finalSymbols.Length - 1) * slowInterval);

        float accelerationEnd = rollDuration * accelerationPhase;
        float decelerationStart = rollDuration * decelerationPhase;
        float elapsed = 0f;

        while (elapsed < rollDuration)
        {
            float interval = fastInterval;

            // Accelerate, cruise, then decelerate
            if (elapsed < accelerationEnd)
            {
                interval = Mathf.Lerp(slowInterval, fastInterval, elapsed / accelerationEnd);
            }
            else if (elapsed > decelerationStart)
            {
                interval = Mathf.Lerp(fastInterval, slowInterval, (elapsed - decelerationStart) / (rollDuration - decelerationStart));
            }

            RollSymbols(symbolSprites[Random.Range(0, symbolSprites.Length)]);

            yield return new WaitForSeconds(interval);
            elapsed += interval;
        }

        // Feed final symbols bottom-to-top so they settle top-to-bottom
        for (int i = finalSymbols.Length - 1; i >= 0; i--)
        {
            RollSymbols(finalSymbols[i]);
            if (i > 0) yield return new WaitForSeconds(slowInterval);
        }

        IsSpinning = false;
    }

    private void RollSymbols(Sprite newTopSprite)
    {
        // Swap sprites only so slot positions stay fixed
        for (int i = symbolSlots.Length - 1; i > 0; i--)
        {
            symbolSlots[i].sprite = symbolSlots[i - 1].sprite;
        }

        symbolSlots[0].sprite = newTopSprite;
    }
}
