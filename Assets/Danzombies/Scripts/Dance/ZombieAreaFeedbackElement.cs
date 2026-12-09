using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ZombieAreaFeedbackElement : Dancer
{
    [SerializeField] Color HappyColor;
    [SerializeField] Color NormalColor;
    [SerializeField]  Color AngryColor;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] Material materialPrefab;
    private float elapsed = 0f;
    private float durationSec = 0f;
    private bool  pulsing = false;
    [SerializeField] private float ActiveAlpha;
    [SerializeField] private float UnActiveAlpha;

    private void OnEnable()
    {
        Material copy = new Material(materialPrefab);
        _spriteRenderer.material = copy;
    }
    
    public override void OnEnablePuzzle(RhythmPuzzle puzzl)
    {
        
        
    }

    public void Activate(bool isActive)
    {
        if(isActive)onActivated?.Invoke();
        else onDeactivated?.Invoke();
        _spriteRenderer.material.SetFloat("_ActiveState", isActive? 1f : 0f);
    }

    public override void OnDanceStepAction(int beatCounter, BeatManager.BeatType beatType, int beatTimeMs, DanceStep danceStep)
    {
        if(beatType == BeatManager.BeatType.FullBeat) Pulse();
    }
    
    public void Pulse()
    {
        elapsed = 0f;
        pulsing = true;
        durationSec = BeatManager.Instance.BeatDurationMs/1000f;
        _spriteRenderer.material.SetFloat("_BeatPulse", 10f);
        _spriteRenderer.material.SetFloat("_Alpha", ActiveAlpha);
    }

    public void Update()
    {
        if (!pulsing) return;
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / durationSec);
        _spriteRenderer.material.SetFloat("_BeatPulse", Mathf.Lerp(10f, 0f, t));
        _spriteRenderer.material.SetFloat("_Alpha",  Mathf.Lerp(ActiveAlpha, UnActiveAlpha, t));
        if (t >= 1f) pulsing = false;
    }

    public override void React(ExpressionType exp)
    {
        Debug.Log($"React with expression type {exp}");
        switch (exp)
        {
            case ExpressionType.Normal:
                _spriteRenderer.material.SetColor("_RainbowColor", NormalColor);
                break;
            case ExpressionType.Angry:
                _spriteRenderer.material.SetColor("_RainbowColor", AngryColor);
                break;
            case ExpressionType.Happy:
                _spriteRenderer.material.SetColor("_RainbowColor", HappyColor);
                break;
        }
    }
}
