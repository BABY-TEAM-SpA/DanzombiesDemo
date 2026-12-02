using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(SpriteRenderer))]
public class UI_SpriteRendererDeviceReplacer : UI_DeviceReplacer
{
    [SerializeField] private SpriteRenderer _targetRenderer;

    private void Awake()
    {
        _targetRenderer = GetComponent<SpriteRenderer>();
    }

    protected override void ApplySprite(Sprite sprite)
    {
        if (_targetRenderer != null)
            _targetRenderer.sprite = sprite;
    }
}