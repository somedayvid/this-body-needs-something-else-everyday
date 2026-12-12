using UnityEngine;

public class DayCounter : MonoBehaviour
{
    public static DayCounter instance;
    public static DayCounter Get()
    {
        return instance;
    }

    private void Awake()
    {
        instance = this;
    }

    public int day = 0;

    public void IterateDay()
    {
        day++;
    }
}
