using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using JetBrains.Annotations;

[CreateAssetMenu(fileName = "Enemy", menuName = "Scriptable Objects/Enemy")]
public class Enemy : ScriptableObject
{
    public Sprite image;
    public Sprite hitImage;
    public Sprite attackImage;

    public List<string> questionPool;
    //yes, maybe, no
    public List<int> correctAnswerPool;

    public List<string> attackInsultPool;
    public List<string> enemyLeavePool;

    public int questionsAsked;

    public float maxPatience;
    public float losePatienceRate;
    public float default_losePatienceRate;

    public void Reset()
    {
        questionsAsked = 0;
        losePatienceRate = default_losePatienceRate;
    }
}
