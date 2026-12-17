using System;
using System.Collections;
using UnityEngine;

public class SlotMachineController : MonoBehaviour
{
    [SerializeField] private SlotReel[] reels;
    [SerializeField] private float reelStopDelay = 0.5f;

    public bool IsSpinning { get; private set; }

    public event Action OnSpinStarted;
    public event Action<int> OnSpinFinished;

    public void StartSpin()
    {
        if (IsSpinning) return;
        StartCoroutine(SpinReels());
    }

    private IEnumerator SpinReels()
    {
        IsSpinning = true;
        OnSpinStarted?.Invoke();

        Sprite[][] outcomes = GenerateOutcomes();

        // Stagger durations so reels stop left to right
        for (int i = 0; i < reels.Length; i++)
        {
            float duration = reels[i].SpinDuration + i * reelStopDelay;
            reels[i].Spin(duration, outcomes[i]);
        }

        // Stagger durations so reels stop left to right
        for (int i = 0; i < reels.Length; i++)
        {
            while (reels[i].IsSpinning)
            {
                yield return null;
            }
        }

        IsSpinning = false;
        OnSpinFinished?.Invoke(CountMiddleMatches(outcomes));
    }

    // Pick final symbols up front to separate RNG from animation
    private Sprite[][] GenerateOutcomes()
    {
        Sprite[][] outcomes = new Sprite[reels.Length][];

        // Stagger durations so reels stop left to right
        for (int i = 0; i < reels.Length; i++)
        {
            Sprite[] sprites = reels[i].SymbolSprites;
            int slotCount = reels[i].SlotCount;
            outcomes[i] = new Sprite[slotCount];

            for (int j = 0; j < slotCount; j++)
            {
                outcomes[i][j] = sprites[UnityEngine.Random.Range(0, sprites.Length)];
            }
        }

        return outcomes;
    }

    private int CountMiddleMatches(Sprite[][] outcomes)
    {
        int middleRow = outcomes[0].Length / 2;
        int bestMatch = 1;

        for (int i = 0; i < outcomes.Length; i++)
        {
            Sprite symbol = outcomes[i][middleRow];
            int count = 1;

            for (int j = i + 1; j < outcomes.Length; j++)
            {
                if (outcomes[j][middleRow] == symbol) count++;
            }

            if (count > bestMatch) bestMatch = count;
        }

        return bestMatch;
    }
}
