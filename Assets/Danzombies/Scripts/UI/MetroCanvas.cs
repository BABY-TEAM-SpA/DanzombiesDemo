using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class MetroCanvas : MonoBehaviour
{
    [SerializeField] private InputActionReference sprintRef;
    [SerializeField] private InputActionReference moveRef;
    private UI_DeviceReplacer.InputStateTracker comboTracker = new UI_DeviceReplacer.InputStateTracker();

    public UnityEvent OnSprintPlusMove;

    private void OnEnable()
    {
        sprintRef?.action?.Enable();
        moveRef?.action?.Enable();
    }

    private void LateUpdate()
    {
        if (sprintRef == null || moveRef == null) return;

        bool isSprinting = sprintRef.action.IsPressed();
        bool isMovingRight = moveRef.action.ReadValue<Vector2>().x > 0.1f;

        bool isComboActive = isSprinting && isMovingRight;

        
        if (comboTracker.HasChanged(isComboActive) && isComboActive)
        {
            OnSprintPlusMove?.Invoke();
        }
    }
}