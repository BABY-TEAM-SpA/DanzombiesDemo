using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_Focus : MonoBehaviour
{
    private void OnEnable()
    {
        FocusElement();
    }

    public void FocusElement()
    {
        EventSystem.current.SetSelectedGameObject(this.gameObject);
    }

    private void Update()
    {
        if(EventSystem.current.currentSelectedGameObject == null) FocusElement();
    }
}
