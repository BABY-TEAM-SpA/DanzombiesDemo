using UnityEngine;
using UnityEngine.Localization;
using System;
using System.Collections.Generic;


public enum DialogExpression
{
    Normal,
    Relax,
    Think,
    Fear,
    Excited
    //Sad,
}

[Serializable]
public class DialogText
{
    //public Languages language;
    public string text;
}

[Serializable]
public class Dialog
{
    public Sprite profile;
    public string Character;
    public DialogExpression expression;
    public List<DialogText> texts = new List<DialogText>();
    public LocalizedString localizedText;
}


[CreateAssetMenu(fileName = "newDialogData", menuName = "Danzombies/DialogDataSO")]
public class DialogDataSO : ScriptableObject
{
    public List<Dialog> dialogs = new List<Dialog>();
}
