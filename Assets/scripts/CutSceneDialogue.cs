using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CutSceneDialogue", menuName = "Scriptable Objects/CutSceneDialogue")]
public class CutSceneDialogue : ScriptableObject
{
    public List<string> textList;
}
