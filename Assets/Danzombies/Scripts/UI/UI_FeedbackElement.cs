using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_FeedbackElement : FeedbackElement
{
    [SerializeField] private Image element;
    [SerializeField] private Sprite OnActiveSprite;
    [SerializeField] private Sprite OnHoverSprite;
    [SerializeField] private Sprite OnInactiveSprite;
    
    public override void Activate(bool isActive)
    {
        
    }

    public void OnActive()
    {
        element.sprite = OnActiveSprite;
    }

    public void OnHover()
    {
        element.sprite = OnHoverSprite;
    }

    public void OnInactive()
    {
        element.sprite = OnInactiveSprite;
    }
}
