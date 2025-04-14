using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public float timer = 60;
    public float runTimer = 0;
    public float interval;
    public bool timerEnabled = true;
    public TapDetection tapDetectionScript;
    public TextMeshProUGUI runTimeTextM;
    public TextMeshProUGUI runTimeTextD;
    // Start is called before the first frame update
    void Start()
    {
        AddRepeat();
    }
    
    public void AddRepeat(){
        InvokeRepeating("TimerFunction", 0f, interval);
    }

    // Update is called once per frame
    void Update()
    {
        if (timer <= 0){
            tapDetectionScript.BadTap();
        }
        runTimeTextM.text = "Run Time:\n" + runTimer.ToString();
        runTimeTextD.text = "Run Time:\n" + runTimer.ToString();
    }

    void TimerFunction(){
        if(timerEnabled == true){
            timer = timer - interval;
            runTimer = runTimer + interval;
        }
    }
}
