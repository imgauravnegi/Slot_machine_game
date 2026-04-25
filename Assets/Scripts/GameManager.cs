using UnityEngine;
using System.Collections;


public class GameManager : MonoBehaviour
{
    
    //  Singleton Pattern
    //  Makes GameManager accessible from any script
    //  via GameManager.Instance
    
    public static GameManager Instance { get; private set; }

    
    //  Inspector-Exposed References
    
    [Header("Reel References")]
    public Reel[] reels;                   // The 3 spinning reels

    [Header("UI Reference")]
    
    public UIManager uiManager;

    [Header("Audio Reference")]
    
    public AudioManager audioManager;

    
    //  Game Configuration (tweak in Inspector)
    
    [Header("Game Settings")]
   
    public int startingCredits = 100;

    [Tooltip("Credits wagered per spin")]
    public int betPerSpin = 10;

    
    public float reelStopDelay = 0.4f;

    
    //  Payout Table
    //  Each entry maps a SymbolType to its multiplier.
    //  Win amount = betPerSpin * multiplier
    
    [Header("Payout Multipliers (3-of-a-kind)")]
    public int sevenMultiplier   = 50;   // JACKPOT
    public int cherryMultiplier  = 10;
    public int bellMultiplier    = 5;
    public int barMultiplier     = 3;

    
    //  Runtime State (read-only outside this class)
    
    public int  Credits     { get; private set; }
    public bool IsSpinning  { get; private set; }

    
    //  Private internals
    
    private int _reelsStoppedCount = 0;   // Tracks how many reels have finished

    
    private void Awake()
    {
        // Enforce singleton: only one GameManager may exist
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        Credits = startingCredits;
        uiManager.UpdateCreditsDisplay(Credits);
        uiManager.UpdateBetDisplay(betPerSpin);
        uiManager.SetSpinButtonInteractable(true);
    }

    public void OnSpinPressed()
    {
        if (IsSpinning) return;           // Ignore double-taps while spinning
        if (Credits < betPerSpin)
        {
            uiManager.ShowMessage("Not enough credits!");
            return;
        }

        // Deduct bet upfront
        Credits -= betPerSpin;
        uiManager.UpdateCreditsDisplay(Credits);

        // Reset counters
        _reelsStoppedCount = 0;
        IsSpinning = true;

        // Lock the UI while spinning
        uiManager.SetSpinButtonInteractable(false);
        uiManager.HideWinMessage();

        // Play spin sound
        audioManager.PlaySpinSound();

        // Kick off spinning with staggered stops
        StartCoroutine(SpinAllReels());
    }

   
    public void OnIncreaseBet()
    {
        if (IsSpinning) return;
        betPerSpin = Mathf.Min(betPerSpin + 10, Credits);
        betPerSpin = Mathf.Max(betPerSpin, 10);   // Minimum bet = 10
        uiManager.UpdateBetDisplay(betPerSpin);
    }

    
    public void OnDecreaseBet()
    {
        if (IsSpinning) return;
        betPerSpin = Mathf.Max(betPerSpin - 10, 10);
        uiManager.UpdateBetDisplay(betPerSpin);
    }

   
    private IEnumerator SpinAllReels()
    {
        // Start all reels simultaneously
        foreach (Reel reel in reels)
            reel.StartSpin();

        // Stop each reel with a staggered delay
        for (int i = 0; i < reels.Length; i++)
        {
            yield return new WaitForSeconds(reelStopDelay * (i + 1) + Random.Range(0.3f, 0.8f));
            reels[i].StopSpin();
        }
    }

    
    public void OnReelStopped()
    {
        _reelsStoppedCount++;

        // Play a tick sound each time a reel lands
        audioManager.PlayReelStopSound();

        // All reels finished — check for win
        if (_reelsStoppedCount >= reels.Length)
        {
            IsSpinning = false;
            EvaluateResult();
        }
    }

    
    private void EvaluateResult()
    {
        // Collect the landed symbol from each reel
        SymbolType s1 = reels[0].GetCurrentSymbol();
        SymbolType s2 = reels[1].GetCurrentSymbol();
        SymbolType s3 = reels[2].GetCurrentSymbol();

        bool isWin = (s1 == s2 && s2 == s3);

        if (isWin)
        {
            int payout = CalculatePayout(s1);
            Credits += payout;
            uiManager.UpdateCreditsDisplay(Credits);
            uiManager.ShowWinMessage(s1, payout);
            audioManager.PlayWinSound(s1 == SymbolType.Seven);  // Big win = jackpot sound

            // Trigger visual win effects on all reels
            foreach (Reel reel in reels)
                reel.PlayWinEffect();
        }
        else
        {
            uiManager.ShowLoseMessage();
        }

        // Re-enable the spin button
        uiManager.SetSpinButtonInteractable(true);

        // Check if player has run out of credits
        if (Credits < betPerSpin)
            uiManager.ShowOutOfCreditsPrompt();
    }

    
    private int CalculatePayout(SymbolType symbol)
    {
        int multiplier = symbol switch
        {
            SymbolType.Seven   => sevenMultiplier,
            SymbolType.Cherry  => cherryMultiplier,
            SymbolType.Bell    => bellMultiplier,
            SymbolType.Bar     => barMultiplier,
            _                  => 1
        };
        return betPerSpin * multiplier;
    }

    
    public void ResetGame()
    {
        Credits = startingCredits;
        betPerSpin = 10;
        uiManager.UpdateCreditsDisplay(Credits);
        uiManager.UpdateBetDisplay(betPerSpin);
        uiManager.SetSpinButtonInteractable(true);
        uiManager.SetActiveoutOfCreditsPanel(false);
        uiManager.HideWinMessage();
    }

    public void QuitGame()
{
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
}
}
