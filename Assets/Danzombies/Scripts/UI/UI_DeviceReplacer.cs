using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.XInput;
using UnityEngine.InputSystem.Switch;

public abstract class UI_DeviceReplacer : MonoBehaviour
{
    [Serializable]
    public class InputStateTracker
    {
        private bool state;
        
        public bool HasChanged(bool currentState)
        {
            if (state != currentState)
            {
                state = currentState;
                return true;
            }
            return false;
        }

        public bool CurrentState => state;
    }

    [Serializable]
    public class UI_Scheme
    {
        public string schemeName;
        public Sprite active;
        public Sprite pressed;
    }

    [SerializeField] private bool debug;
    public List<UI_Scheme> schemes;
    
    
    [SerializeField] private InputActionReference actionRef;
    private InputStateTracker tracker = new InputStateTracker();
    
    protected UI_Scheme CurrentSchemeData { get; private set; }
    private string currentScheme;
    private PlayerInput _playerInput;
    private InputAction _runtimeAction;

    private void OnEnable()
    {
        _playerInput = PlayerInput.all.FirstOrDefault();
        if (_playerInput != null)
        {
            _playerInput.controlsChangedEvent.AddListener(HandleControlsChanged);
            PrepareUI();
        }

        SubscribeAction();
    }

    private void OnDisable()
    {
        if (_playerInput != null)
        {
            _playerInput.controlsChangedEvent.RemoveListener(HandleControlsChanged);
        }

        UnsubscribeAction();
    }

    private void SubscribeAction()
    {
        if (actionRef == null || actionRef.action == null) return;
        
        _runtimeAction = _playerInput != null ? _playerInput.actions.FindAction(actionRef.action.id) : actionRef.action;

        if (_runtimeAction != null)
        {
            _runtimeAction.performed += OnActionPerformed;
            _runtimeAction.canceled += OnActionCanceled;
        }
    }

    private void UnsubscribeAction()
    {
        if (_runtimeAction != null)
        {
            _runtimeAction.performed -= OnActionPerformed;
            _runtimeAction.canceled -= OnActionCanceled;
            _runtimeAction = null;
        }
    }

    private void OnActionPerformed(InputAction.CallbackContext ctx)
    {
        if (tracker.HasChanged(true))
            SetPressedState(true);
    }

    private void OnActionCanceled(InputAction.CallbackContext ctx)
    {
        if (tracker.HasChanged(false))
            SetPressedState(false);
    }

    private void HandleControlsChanged(PlayerInput input)
    {
        PrepareUI();
    }

    public void PrepareUI()
    {
        if (_playerInput == null) return;

        currentScheme = GetDetailedSchemeName();
        if (debug) Debug.Log($"PrepareUI {currentScheme}");

        CurrentSchemeData = schemes.FirstOrDefault(x => x.schemeName == currentScheme);
        
        if (CurrentSchemeData != null) SetPressedState(tracker.CurrentState);
    }
    
    public void SetPressedState(bool isPressed)
    {
        if (CurrentSchemeData == null) return;
        
        Sprite targetSprite = isPressed && CurrentSchemeData.pressed != null ? CurrentSchemeData.pressed : CurrentSchemeData.active;
        ApplySprite(targetSprite);
    }
    
    protected abstract void ApplySprite(Sprite sprite);

    private string GetDetailedSchemeName()
    {
        string baseScheme = _playerInput.currentControlScheme;
        if (debug) Debug.Log($"Debug scheme name: {baseScheme}");

        if (baseScheme == "Gamepad")
        {
            var gamepad = _playerInput.devices.OfType<Gamepad>().FirstOrDefault() ?? Gamepad.current;
            if (debug) Debug.Log($"Gamepad Setted with: {gamepad} controll");

            switch (gamepad)
            {
                case DualShockGamepad:
                    return "PlayStation";
                case XInputController:
                    return "Xbox";
                case SwitchProControllerHID:
                    return "Switch";
                default:
                    return "Xbox";
            }
        }
        return baseScheme;
    }
}
