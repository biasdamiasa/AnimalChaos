using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public int timePass;
    public int maxTime = 60;
    public Image timerFill;

    public bool timeIsOver = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(DisplayTimer());
    }

    IEnumerator DisplayTimer()
    {
        while (timePass < maxTime)
        {                        
            timePass++;
            int currentTime = maxTime - timePass;

            if (currentTime < 0) currentTime = 0;

            timerFill.fillAmount = (float) currentTime / maxTime;

            yield return new WaitForSeconds(1);
        }
        timeIsOver = true;
    }

}
