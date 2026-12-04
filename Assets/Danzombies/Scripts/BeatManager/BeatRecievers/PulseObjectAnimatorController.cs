using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PulseObjectAnimatorController : BeatReciever
{
    [SerializeField] bool activeOnStart = false;
    [SerializeField] Animator animator ;
    [SerializeField] AnimatorOverrideController animatorOverrideController;
    [SerializeField]  BeatManager.BeatType beatMode = BeatManager.BeatType.FullBeat;
    
    public void Awake()
    {
        animator = GetComponent<Animator>();
        if (animatorOverrideController != null)animator.runtimeAnimatorController = animatorOverrideController;
    }

    private void Start()
    {
        if(activeOnStart) isActive = true;
    }

    public  void PreBeatAction(int beat, BeatManager.BeatType type)
    {
        //throw new System.NotImplementedException();
    }

    public override void BeatAction(int beat, BeatManager.BeatType type, int beatTimeMs)
    {
        if(type == beatMode) animator.SetTrigger("Pulse");
        //Debug.Log(counter);
    }

    public  void PostBeatAction(int beat, BeatManager.BeatType type)
    {
        animator.ResetTrigger("Pulse");
    }

    public override void OnUpdateSongAction(double barDuration)
    {
        animator.enabled=true;
        double duration = barDuration;
        float value = (float)(1f / duration);
        animator.SetFloat("Beat",value);
    }
    

   
}
