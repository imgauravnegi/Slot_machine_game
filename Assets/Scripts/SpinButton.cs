using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

[RequireComponent(typeof(Button))]
public class SpinButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Visual State Sprites")]
    public Sprite normalSprite;

    public Sprite pressedSprite;

    public Sprite hoverSprite;

    public Sprite disabledSprite;

    private Image  _buttonImage;
    private Button _button;

    private void Awake()
    {
        _buttonImage = GetComponent<Image>();
        _button      = GetComponent<Button>();
    }

  
    //  Pointer Event Handlers
  

    public void OnPointerDown(PointerEventData data)
    {
        if (!_button.interactable) return;
        if (pressedSprite) _buttonImage.sprite = pressedSprite;
        AudioManager.Instance?.PlayButtonClick();

        // Tiny scale-down press effect
        transform.localScale = Vector3.one * 0.94f;
    }

    public void OnPointerUp(PointerEventData data)
    {
        if (!_button.interactable) return;
        if (normalSprite) _buttonImage.sprite = normalSprite;
        transform.localScale = Vector3.one;
    }

  
    //  Update disabled visual each frame
  
    private void Update()
    {
        if (!_button.interactable && disabledSprite)
            _buttonImage.sprite = disabledSprite;
        else if (_button.interactable && !IsPointerOver() && normalSprite)
            _buttonImage.sprite = normalSprite;
    }

    private bool IsPointerOver()
    {
        return EventSystem.current != null &&
               EventSystem.current.IsPointerOverGameObject();
    }
}
