using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;


public class Reel : MonoBehaviour
{
    //  Inspector References
    [Header("Reel Strip")]
  
    public RectTransform symbolStrip;

      public Sprite[] symbolSprites;           // Drag sprites in Inspector

    public Image[] symbolCells;             // Drag cell Images in Inspector

    [Header("Spin Settings")]

    public float spinSpeed = 1800f;

    public float minSpinDuration = 0.5f;

    public float stopEaseDuration = 0.25f;
    public float cellHeight = 120f;

    [Header("Win Effect")]
    public GameObject winGlowOverlay;

    //  Private State
    private bool        _isSpinning = false;
    private SymbolType  _currentSymbol;         // Result of this reel
    private float       _currentY;              // Current strip Y position
    private Coroutine   _spinCoroutine;

    // The weighted reel strip — symbols appear multiple times to set odds
    // Cherry=6, Bell=4, Bar=3, Seven=1 → out of 14 possible stops
    private static readonly SymbolType[] ReelStrip =
    {
        SymbolType.Cherry, SymbolType.Bell,   SymbolType.Cherry, SymbolType.Bar,
        SymbolType.Cherry, SymbolType.Bell,   SymbolType.Cherry, SymbolType.Cherry,
        SymbolType.Bell,   SymbolType.Cherry, SymbolType.Bar,    SymbolType.Bell,
        SymbolType.Bar,    SymbolType.Seven
    };

    
    //  Unity Lifecycle
    

    private void Awake()
    {
        // Hide win glow by default
        if (winGlowOverlay != null)
            winGlowOverlay.SetActive(false);

        // Randomise initial display so reels don't all look the same at start
        ShuffleVisibleCells();
    }

    
    //  Public API
    
    public void StartSpin()
    {
        if (_spinCoroutine != null) StopCoroutine(_spinCoroutine);
        _isSpinning = true;
        if (winGlowOverlay != null) winGlowOverlay.SetActive(false);
        _spinCoroutine = StartCoroutine(SpinLoop());
    }

    public void StopSpin()
    {
        if (!_isSpinning) return;
        _isSpinning = false;   // The SpinLoop coroutine will detect this and snap
    }

    public SymbolType GetCurrentSymbol() => _currentSymbol;
    public void PlayWinEffect()
    {
        StartCoroutine(WinEffectCoroutine());
    }

    
    //  Spin Coroutines
    
    private IEnumerator SpinLoop()
    {
        float elapsed = 0f;

        while (_isSpinning || elapsed < minSpinDuration)
        {
            elapsed += Time.deltaTime;

            // Move strip downward
            float delta = spinSpeed * Time.deltaTime;
            _currentY -= delta;

            // Wrap: when we've scrolled one cell height, recycle the top cell to bottom
            if (_currentY <= -cellHeight)
            {
                _currentY += cellHeight;
                RecycleTopCellToBottom();
            }

            symbolStrip.anchoredPosition = new Vector2(
                symbolStrip.anchoredPosition.x, _currentY);

            yield return null;
        }

        int randomIndex     = Random.Range(0, ReelStrip.Length);
        _currentSymbol      = ReelStrip[randomIndex];

        // Load the correct symbols into the visible cells
        // Centre cell (index 1 in a 3-cell viewport) = the result
        SetCenterSymbol(_currentSymbol);

        // Ease to a clean stop
        yield return StartCoroutine(EaseToStop());

        // Notify GameManager this reel is done
        GameManager.Instance.OnReelStopped();
    }

    private IEnumerator EaseToStop()
    {
        // Target position = 0 (cells perfectly aligned to slots)
        float startY    = _currentY;
        float targetY   = 0f;
        float t         = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / stopEaseDuration;
            float eased = 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f); // Cubic ease-out
            symbolStrip.anchoredPosition = new Vector2(
                symbolStrip.anchoredPosition.x,
                Mathf.Lerp(startY, targetY, eased));
            yield return null;
        }

        symbolStrip.anchoredPosition = new Vector2(
            symbolStrip.anchoredPosition.x, targetY);
        _currentY = 0f;
    }

    
    //  Win Effect Coroutine
    

    private IEnumerator WinEffectCoroutine()
    {
        if (winGlowOverlay == null) yield break;

        // Flash the glow overlay 4 times
        for (int i = 0; i < 4; i++)
        {
            winGlowOverlay.SetActive(true);
            yield return new WaitForSeconds(0.12f);
            winGlowOverlay.SetActive(false);
            yield return new WaitForSeconds(0.10f);
        }
        winGlowOverlay.SetActive(true);   // Leave it on after win
    }

    
    //  Symbol Cell Helpers

    private void RecycleTopCellToBottom()
    {
        if (symbolCells == null || symbolCells.Length == 0) return;

        // The top cell moves to the bottom
        Image topCell = symbolCells[0];

        // Shift the array: [0,1,2] → [1,2,0]
        for (int i = 0; i < symbolCells.Length - 1; i++)
            symbolCells[i] = symbolCells[i + 1];
        symbolCells[symbolCells.Length - 1] = topCell;

        // Physically move it to the bottom
        topCell.rectTransform.anchoredPosition = new Vector2(
            topCell.rectTransform.anchoredPosition.x,
            -(symbolCells.Length - 1) * cellHeight);

        // Assign a random symbol sprite
        int ri = Random.Range(0, ReelStrip.Length);
        topCell.sprite = symbolSprites[(int)ReelStrip[ri]];
    }

    private void SetCenterSymbol(SymbolType symbol)
    {
        if (symbolCells == null || symbolCells.Length < 3) return;

        // Find neighbours in the reel strip for a natural look
        int idx = System.Array.IndexOf(ReelStrip, symbol);
        int above = (idx - 1 + ReelStrip.Length) % ReelStrip.Length;
        int below = (idx + 1) % ReelStrip.Length;

        // Three visible cells: top / center / bottom
        symbolCells[0].sprite = symbolSprites[(int)ReelStrip[above]];
        symbolCells[1].sprite = symbolSprites[(int)symbol];
        symbolCells[2].sprite = symbolSprites[(int)ReelStrip[below]];

        // Reset strip position to aligned state
        for (int i = 0; i < symbolCells.Length; i++)
        {
            symbolCells[i].rectTransform.anchoredPosition =
                new Vector2(0, -i * cellHeight);
        }
    }

    private void ShuffleVisibleCells()
    {
        if (symbolCells == null) return;
        foreach (Image cell in symbolCells)
        {
            int ri = Random.Range(0, ReelStrip.Length);
            cell.sprite = symbolSprites[(int)ReelStrip[ri]];
        }
    }
}
