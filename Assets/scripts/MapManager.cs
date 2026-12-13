using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class MapManager : MonoBehaviour
{
    public List<int> directionsPath;
    public int currentPathIndex = 0;

    public int pathLength = 5;

    public static MapManager instance;
    public static MapManager Get()
    {
        return instance;
    }
    private void Awake()
    {
        instance = this;
    }

    public void GenerateNewPath()
    {
        currentPathIndex = 0;
        directionsPath = new List<int>();
        for (int i = 0; i < pathLength; i++)
        {
            directionsPath.Add(Random.Range(0, 3));
        }
    }

    public void IncreasePathLength(int increase)
    {
        pathLength += increase;
    }

    public bool CheckMove(int direction)
    {

        if (direction == directionsPath[currentPathIndex])
        {
            currentPathIndex++;
            return true;
        }
        else return false;
    }

    public bool AreWeThere()
    {
        return currentPathIndex == pathLength;
    }
}
