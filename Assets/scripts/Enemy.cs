using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using JetBrains.Annotations;

[CreateAssetMenu(fileName = "Enemy", menuName = "Scriptable Objects/Enemy")]
public class Enemy : ScriptableObject
{
    public Sprite defaultimage;
    public Sprite upsetImage;
    public Sprite leaveImage;

    public List<string> questionPool;
    //yes, maybe, no
    public List<int> correctAnswerPool;

    public List<string> attackInsultPool;
    public List<string> enemyLeavePool;

    public float maxPatience;
    public float losePatienceRate;
}
