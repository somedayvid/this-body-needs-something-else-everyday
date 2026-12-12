using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class EnemyList : MonoBehaviour
{
    public List<Enemy> list;
    public Enemy GetRandomEnemy()
    {
        return list[Random.Range(0, list.Count - 1)];
    }
}
