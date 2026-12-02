using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public enum DamageMode { None, ModificaFlow}

public class DanceZone : Dancer
{
    #region [VARIABLES]
    #region Inspector
    public bool ActivateOnEnablePuzzle = false;
    private bool isActive;
    //[SerializeField] protected PlayerInputEvent[] playerInputs;

    [Header("Dance Zone - Settings")]
    public DamageMode DamageMode => damageMode;
    [SerializeField] private DamageMode damageMode;
    [SerializeField] private List<Dancer> dancers = new List<Dancer>();

    [Header("Dance Zone - Events")]
    public UnityEvent OnPlayerEntered;
    public UnityEvent OnPlayerExited;
    #endregion

    #region Interns
    public RhythmPuzzle puzzle { private set; get; }
    public PlayerManager playersInside { private set; get; }
    protected DanceEventBuffer danceEventBuffer = new DanceEventBuffer(); // <- Dancers dentro de la DanceZone
    protected DanceStepEvaluator evaluator = new DanceStepEvaluator();

    public UnityEvent<BeatReciever.BeatFeedback> OnPlayerFeedback;
    #endregion
    #endregion

    #region [UNITY]
    public void Start()
    {
        if (dancers.Count > 0)
            SetZone();
    }

    private void OnEnable() => evaluator.OnFeedback += ReactToFeedback;
    private void OnDisable() => evaluator.OnFeedback -= ReactToFeedback;//danceEventBuffer.RemoveAllListeners();

    #region Trigger
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<PlayerManager>(out PlayerManager player))
            PlayerEnter(player);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent<PlayerManager>(out PlayerManager player))
            PlayerLeave(player);
    }
    #endregion
    #endregion

    #region [METHODS]
    #region API - Zone
    public void SetZone()
    {
        if (dancers.Count > 0) 
            foreach (Dancer dancer in dancers) 
                danceEventBuffer.AddListener(dancer);
    }

    public void React(ExpressionType exp)
    {
        Debug.Log($"[DanceZone] {name} reacting {exp}");
        foreach (Dancer dancer in dancers)
            dancer.React(exp);
    }

    public void React(FlowState flowState)
    {
        React((ExpressionType)(int)flowState);
    }

    public void CompleteZone()
    {
        Debug.Log($"[DanceZone] {name} completed.");
        OnCompleted?.Invoke();
    }
    #endregion

    #region API - Player Input
    public void SetPlayerInput(int beatTimeMs, DanceStep step, out BeatReciever.BeatFeedback bf)
    {
        bf = BeatReciever.BeatFeedback.Ignored;
        if (!isActive) return;
        evaluator.AddPlayer(step, beatTimeMs);
    }
    #endregion

    #region API - Enter/Exit
    public void PlayerEnter(PlayerManager player)
    {
        player.AddTargetPuzzle(this);
        playersInside = player;
        evaluator.Clear();
        OnPlayerEntered?.Invoke();
        
    }

    public virtual void PlayerLeave(PlayerManager player)
    {
        playersInside = null;
        player.RemoveTargetPuzzle(this);
        evaluator.Clear();
        OnPlayerExited?.Invoke();
        
    }
    #endregion

    #region API - Listeners
    // [Frco] <¬ Para poder añadir/remover un Dancer de una DanceZone desde un UnityEvent
    public void AddListener(Dancer dancer)
    {
        if (dancer != null)
            danceEventBuffer.AddListener(dancer);
    }
    public void RemoveListener(Dancer dancer)
    {
        if (dancer != null)
            danceEventBuffer.RemoveListener(dancer);
    }
    #endregion

    #region Dancer - Enable/Disable
    public override void OnEnablePuzzle(RhythmPuzzle puz)
    {
        puzzle = puz;
        base.OnEnablePuzzle(puz);
        if (ActivateOnEnablePuzzle) Activate();
    }

    public void Activate()
    {
        isActive = true;
        danceEventBuffer.InvokeEnablePuzzle(puzzle);
    }

    public override void OnDisablePuzzle(RhythmPuzzle puz)
    {
        base.OnDisablePuzzle(puz);
        Unactivate();
        
    }

    public void Unactivate()
    {
        isActive = false;
        danceEventBuffer.InvokeDisablePuzzle(puzzle);
    }

    public override void OnReseatPuzzle(RhythmPuzzle puz)
    {
        base.OnReseatPuzzle(puz);
        evaluator.Clear();
    }
    #endregion

    #region Dancer - Step Actions
    public override void OnPreDanceStepAction(int beat, BeatManager.BeatType beatType, DanceStep danceStep)
    {
        danceEventBuffer.InvokePreDance(beat, beatType);
    }

    public override void OnDanceStepAction(int beatCounter, BeatManager.BeatType beatType, int beatTimeMs, DanceStep danceStep)
    {
        if (!isActive) return;

        if (playersInside != null)
        {
            if (danceStep != DanceStep.None) evaluator.AddExpected(danceStep, beatTimeMs);
            evaluator.Tick(beatTimeMs);
        }

        currentDanceStep = danceStep;
        danceEventBuffer.InvokeDance(beatCounter, beatType, beatTimeMs, danceStep);
        onDance?.Invoke(beatType,danceStep);
    }

    public override void OnSetNextSetAction(int nextBeat, BeatManager.BeatType beatType, DanceStep nextDanceStep)
    {
        danceEventBuffer.InvokeNextStep(nextBeat, beatType, nextDanceStep);
    }
    #endregion

    #region Helpers
    protected virtual void ReactToFeedback(BeatReciever.BeatFeedback bf)
    {
        playersInside?.ApplyDanceFeedback(bf);
        puzzle.ReactToFeedback(bf);
        //PlayerInputEvent e = playerInputs.FirstOrDefault(p => p.feedback == bf);
        //e?.OnPlayerSuccess?.Invoke();
        if(damageMode!= DamageMode.None) OnPlayerFeedback?.Invoke(bf);
    }

    public void RefreshZombies()
    {
        dancers.Clear();

        foreach (Transform child in transform)
            if (child.TryGetComponent<Dancer>(out Dancer zombie))
                dancers.Add(zombie);
        foreach (Dancer dancer in dancers)
            if (TryGetComponent<Position3D>(out Position3D pos))
                pos.SetLayerOnSprites();
        if (TryGetComponent<Position3DGlobal>(out Position3DGlobal posGlobal))
        {
            posGlobal.FindChildrenPosition3D();
            posGlobal.RefreshRenderers();
        }
    }
    #endregion
    #endregion
}

[Serializable]
public class PlayerInputEvent
{
    public BeatReciever.BeatFeedback feedback;
    public UnityEvent OnPlayerSuccess;
}