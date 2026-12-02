using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UI_ImageDeviceReplacer : UI_DeviceReplacer
{
    [SerializeField] private Image _targetImage;

    private void Awake()
    {
        _targetImage = GetComponent<Image>();
    }

    protected override void ApplySprite(Sprite sprite)
    {
        if (_targetImage != null)
            _targetImage.sprite = sprite;
    }
}