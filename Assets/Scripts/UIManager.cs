using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    
    //  HUD Labels
    
    [Header("HUD Labels")]
    public TextMeshProUGUI creditsLabel;
    public TextMeshProUGUI betLabel;
    public TextMeshProUGUI messageLabel;     
    //  Win Panel
    
    [Header("Win Panel")]
    public GameObject   winPanel;
    public TextMeshProUGUI winAmountText;
    public TextMeshProUGUI winTypeText;

    
    //  Out-of-Credits Panel
    
    [Header("Out Of Credits Panel")]
    public GameObject outOfCreditsPanel;

    
    //  Spin Button
    
    [Header("Spin Button")]
    public Button spinButton;

    
    //  Win Type Labels (matched to SymbolType)
    
    private static readonly string[] WinLabels =
    {
        "🍒 CHERRY WIN!",    // Cherry = 0
        "🔔 BELL WIN!",      // Bell   = 1
        "📊 BAR WIN!",       // Bar    = 2
        "7️⃣  JACKPOT! 7️⃣"    // Seven  = 3
    };

    private Coroutine _messageCoroutine;

    
    //  Unity Lifecycle
    

    private void Start()
    {
        // Ensure panels are hidden at startup
        if (winPanel)           winPanel.SetActive(false);
        if (outOfCreditsPanel)  outOfCreditsPanel.SetActive(false);
        if (messageLabel)       messageLabel.text = "";
    }

    
    //  Public API — called by GameManager
    

    
    public void UpdateCreditsDisplay(int credits)
    {
        if (creditsLabel) creditsLabel.text = $"CREDITS: {credits}";
    }

    
    public void UpdateBetDisplay(int bet)
    {
        if (betLabel) betLabel.text = $"BET: {bet}";
    }

    
    public void SetSpinButtonInteractable(bool interactable)
    {
        if (spinButton) spinButton.interactable = interactable;
    }

    
    public void ShowWinMessage(SymbolType symbol, int amount)
    {
        if (winPanel == null) return;

        winPanel.SetActive(true);

        if (winAmountText)
            winAmountText.text = $"+{amount}";

        if (winTypeText)
            winTypeText.text = WinLabels[(int)symbol];

        // Trigger bounce animation
        StartCoroutine(BouncePanel(winPanel));
    }

   
    public void HideWinMessage()
    {
        if (winPanel) winPanel.SetActive(false);
    }

    
    public void ShowLoseMessage()
    {
        ShowTemporaryMessage("No win this time — try again!", 1.8f);
    }

    
    public void ShowMessage(string msg, float duration = 2f)
    {
        ShowTemporaryMessage(msg, duration);
    }

    
    public void ShowOutOfCreditsPrompt()
    {
        if (outOfCreditsPanel) outOfCreditsPanel.SetActive(true);
    }

    public void SetActiveoutOfCreditsPanel(bool active)
    {
        if (outOfCreditsPanel) outOfCreditsPanel.SetActive(active);
    }


    

    private void ShowTemporaryMessage(string msg, float duration)
    {
        if (messageLabel == null) return;
        if (_messageCoroutine != null) StopCoroutine(_messageCoroutine);
        _messageCoroutine = StartCoroutine(TemporaryMessageCoroutine(msg, duration));
    }

    private IEnumerator TemporaryMessageCoroutine(string msg, float duration)
    {
        messageLabel.text = msg;
        messageLabel.color = new Color(messageLabel.color.r,
                                       messageLabel.color.g,
                                       messageLabel.color.b, 1f);
        yield return new WaitForSeconds(duration - 0.5f);

        // Fade out
        float t = 0f;
        while (t < 0.5f)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / 0.5f);
            messageLabel.color = new Color(messageLabel.color.r,
                                           messageLabel.color.g,
                                           messageLabel.color.b, alpha);
            yield return null;
        }
        messageLabel.text = "";
    }

    private IEnumerator BouncePanel(GameObject panel)
    {
        Transform t   = panel.transform;
        float duration = 0.35f;
        float elapsed  = 0f;

        // Phase 1: scale up to 1.1
        while (elapsed < duration * 0.6f)
        {
            elapsed += Time.deltaTime;
            float s = Mathf.Lerp(0f, 1.1f, elapsed / (duration * 0.6f));
            t.localScale = Vector3.one * s;
            yield return null;
        }

        // Phase 2: settle to 1.0
        elapsed = 0f;
        while (elapsed < duration * 0.4f)
        {
            elapsed += Time.deltaTime;
            float s = Mathf.Lerp(1.1f, 1f, elapsed / (duration * 0.4f));
            t.localScale = Vector3.one * s;
            yield return null;
        }

        t.localScale = Vector3.one;
    }
}
