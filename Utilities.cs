using System.Collections;
using System;
using UnityEngine;

public class Utilities : MonoBehaviour
{
    public static Utilities instance { get; private set; }

    public static event Action OnCleanUp;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject); 
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject); 
        }
    }

    void Start()
    {
        Debug.Log(SystemInfo.graphicsDeviceName);
    }

    //Clean up Function -------------------------------------------------------------------------
    /// <summary>
    /// This is for cleaning up at end of levels or panic modes. End of level before switching clean it up.
    /// </summary>
    public void CleanUp()
    {
        StopAllCoroutines();
        OnCleanUp?.Invoke();
    }

    //Return nummbers ----------------------------------------------------------------------------
    /// <summary>
    /// Please remeber that the high number is - 1 aka(10 == 9) To fix this please add 1 to int high in your function
    /// </summary>
    /// <param name="low"></param>
    /// <param name="high"></param>
    /// <returns></returns>
    public int RandomInt(int low, int high)
    {
        return UnityEngine.Random.Range(low, high);
    }

    /// <summary>
    /// Please remeber that the high number is - 1 aka(10 == 9) To fix this please add 1 to int high in your function
    /// </summary>
    /// <param name="low"></param>
    /// <param name="high"></param>
    /// <returns></returns>
    public float RandomFloat(float low, float high)
    {
        return UnityEngine.Random.Range(low, high);
    }

    //Wait Timers ---------------------------------------------------------------------------------
    /// <summary>
    /// Wait timer so I don't have to write these in every script. Add your function and the time you want to wait. The time is counted in seconds.
    /// </summary>
    /// <param name="function"></param>
    /// <param name="time"></param>
    /// <returns></returns>
    public Coroutine WaitTimer(Action function, float time)
    {
        return StartCoroutine(WaitTimerFunction(function, time));
    }
    private IEnumerator WaitTimerFunction(Action function, float time)
    {
        yield return new WaitForSeconds(time);
        function?.Invoke();
    }
}
