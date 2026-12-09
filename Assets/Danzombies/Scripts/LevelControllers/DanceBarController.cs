using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class DanceBarController : MonoBehaviour
{
    #region [VARIABLES]
    [SerializeField] private Sprite iconDefaultState;
    [SerializeField] private DanceBarState[] states;
    [Serializable]
    private class DanceBarState
    {
        public FlowState state;
        public Sprite icon;
        public Color color;
    }

    [Header("References")]
    [SerializeField] private Image iconImage;
    [SerializeField] private List<Image> flowBars = new List<Image>();
    [SerializeField] private List<Image> beatBars = new List<Image>();
    [SerializeField] private Material beatBarMaterial;
    [SerializeField] private Animator uiAnimator;
    private bool materialReady;
    #endregion

    #region [UNITY]
    private void Start() => EnsureMaterial();
    #endregion

    #region [METHODS]
    
    public void Show(FlowState state)
    {
        RefreshIcon(state); 
        uiAnimator?.SetBool("isOpen",true); 
        RefreshIcon(state); 
        //RefreshRainbow();
         
    }
    public void Hide()
    {
        uiAnimator?.SetBool("isOpen",false); 
        RefreshIcon(); 
         //RefreshRainbow();
    }

    #region Updates
    public void UpdateBars(float fill,FlowState state = FlowState.Normal)
    {
        Color color = StateColor(state);
        foreach (Image bar in flowBars)
        {
            bar.fillAmount = fill;
            bar.color = color;
        }
        RefreshIcon(state);
        //RefreshRainbow();
    }
    #endregion

    #region Helpers
    private void RefreshIcon(FlowState state = FlowState.None)
    {
        if (iconImage != null) iconImage.sprite = StateIcon(state);
    }

    /*private void RefreshRainbow()
    {
        EnsureMaterial();
        beatBarMaterial.SetFloat("_RainbowEnabled", isActive && isFilled ? 1f : 0f);
    }*/

    private DanceBarState GetState(FlowState state) => states.FirstOrDefault(s => s.state == state);
    private Sprite StateIcon(FlowState state) => GetState(state)?.icon ?? iconImage?.sprite ?? iconDefaultState;
    private Color StateColor(FlowState state) => GetState(state)?.color ?? Color.white;

    private void EnsureMaterial()
    {
        if (materialReady) return;
        beatBarMaterial = new Material(beatBarMaterial);
        foreach (Image bar in beatBars) bar.material = beatBarMaterial;
        materialReady = true;
    }
    #endregion
    #endregion
}
