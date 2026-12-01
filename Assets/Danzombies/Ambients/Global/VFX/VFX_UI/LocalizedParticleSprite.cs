using UnityEngine;
using UnityEngine.Localization;

[RequireComponent(typeof(ParticleSystem))]
public class LocalizedParticleSprite : MonoBehaviour
{
    public LocalizedSprite localizedSprite;
    private ParticleSystem ps;

    private void Awake()
    {
        ps = GetComponent<ParticleSystem>();
    }

    private void OnEnable()
    {
        localizedSprite.AssetChanged += OnSpriteChanged;
    }

    private void OnDisable()
    {
        localizedSprite.AssetChanged -= OnSpriteChanged;
    }

    private void OnSpriteChanged(Sprite newSprite)
    {
        if (newSprite != null && ps != null)
        {
            var sheet = ps.textureSheetAnimation;
            sheet.SetSprite(0, newSprite);
        }
    }
}