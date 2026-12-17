using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BetManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SlotMachineController slotMachine;
    [SerializeField] private SlotLever slotLever;
    [SerializeField] private GameObject betPanel;
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text resultText;

    [Header("Bet Buttons")]
    [SerializeField] private Button bet500Button;
    [SerializeField] private Button bet100Button;
    [SerializeField] private Button bet50Button;
    [SerializeField] private Button betAllInButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button restartButton;

    [Header("Rewards")]
    [SerializeField] private int startingMoney = 1000;
    [SerializeField] private int threeMatchMultiplier = 5;
    [SerializeField] private int twoMatchMultiplier = 2;

    private int playerMoney;
    private int currentBet;

    public int PlayerMoney => playerMoney;
    public bool IsBetPanelOpen => betPanel.activeSelf;

    public event Action OnBetPlaced;

    private void Awake()
    {
        bet500Button.onClick.AddListener(() => PlaceBet(500));
        bet100Button.onClick.AddListener(() => PlaceBet(100));
        bet50Button.onClick.AddListener(() => PlaceBet(50));
        betAllInButton.onClick.AddListener(() => PlaceBet(playerMoney));
        if (closeButton != null) closeButton.onClick.AddListener(CloseBetPanel);
        restartButton.onClick.AddListener(RestartGame);

        playerMoney = startingMoney;
        betPanel.SetActive(false);
        // Evaluate restart only after the spin settles (avoids showing during All In)
        restartButton.gameObject.SetActive(playerMoney <= 0);
        UpdateUI(string.Empty);
    }

    private void Start()
    {
        slotMachine.OnSpinFinished += HandleSpinFinished;
    }

    public void OpenBetPanel()
    {
        if (slotMachine.IsSpinning || IsBetPanelOpen) return;

        if (playerMoney <= 0)
        {
            UpdateUI("Out of money!");
            return;
        }

        betPanel.SetActive(true);
        bet500Button.interactable = playerMoney >= 500;
        bet100Button.interactable = playerMoney >= 100;
        bet50Button.interactable = playerMoney >= 50;
        betAllInButton.interactable = playerMoney > 0;
    }

    public void CloseBetPanel() => betPanel.SetActive(false);

    private void PlaceBet(int amount)
    {
        if (slotMachine.IsSpinning || amount <= 0 || amount > playerMoney) return;

        currentBet = amount;
        playerMoney -= currentBet;
        betPanel.SetActive(false);
        UpdateUI($"Bet: {currentBet}");

        OnBetPlaced?.Invoke();
        slotLever.Pull();
        slotMachine.StartSpin();
    }

    private void HandleSpinFinished(int matchCount)
    {
        int reward = matchCount >= 3 ? currentBet * threeMatchMultiplier
            : matchCount == 2 ? currentBet * twoMatchMultiplier
            : 0;

        playerMoney += reward;

        string message = matchCount >= 3 ? $"Jackpot! +{reward}"
            : matchCount == 2 ? $"Pair! +{reward}"
            : playerMoney > 0 ? $"No match (-{currentBet})" : "Out of money!";

        // Evaluate restart only after the spin settles (avoids showing during All In)
        restartButton.gameObject.SetActive(playerMoney <= 0);
        UpdateUI(message);
    }

    public void RestartGame()
    {
        playerMoney = startingMoney;
        betPanel.SetActive(false);
        restartButton.gameObject.SetActive(false);
        UpdateUI(string.Empty);
    }

    private void UpdateUI(string message)
    {
        moneyText.text = $"Money: {playerMoney}";
        if (resultText != null) resultText.text = message;
    }
}
