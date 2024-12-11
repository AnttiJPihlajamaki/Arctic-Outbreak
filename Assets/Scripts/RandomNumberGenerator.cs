using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public static class RandomNumberGenerator
{

    private static int seed = 0;

    public static int Range(int from, int to)
    {
        seed = Convert.ToInt32((DateTime.Now.Ticks - new DateTime(GetStartOfCentury(DateTime.Now.Year), 1, 1).Ticks) / 2000000);

        UnityEngine.Random.InitState(seed);

        return UnityEngine.Random.Range(from, to);
    }

    public static int Range(int from, int to, int offset)
    {
        seed = Convert.ToInt32((DateTime.Now.Ticks - new DateTime(GetStartOfCentury(DateTime.Now.Year), 1, 1).Ticks) / 2000000);

        seed = seed + offset;

        UnityEngine.Random.InitState(seed);

        return UnityEngine.Random.Range(from, to);
    }

    public static float Range(float from, float to)
    {
        seed = Convert.ToInt32((DateTime.Now.Ticks - new DateTime(GetStartOfCentury(DateTime.Now.Year), 1, 1).Ticks) / 2000000);

        UnityEngine.Random.InitState(seed);

        return UnityEngine.Random.Range(from, to);
    }

    public static float Range(float from, float to, int offset)
    {
        seed = Convert.ToInt32((DateTime.Now.Ticks - new DateTime(GetStartOfCentury(DateTime.Now.Year), 1, 1).Ticks) / 2000000);

        seed = seed + offset;

        UnityEngine.Random.InitState(seed);

        return UnityEngine.Random.Range(from, to);
    }

    public static int GetStartOfCentury(int i)
    {
        while(i % 10 != 0)
        {
            i -= 1;
        }

        return i;
    }
}
