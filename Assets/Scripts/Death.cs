using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Death : MonoBehaviour
{
    public TapDetection tapDetectionScript;
    public Timer timerScript;
    string message;
    public float TimerDefault;
    public Canvas deathCanvas;
    public GameObject indicator;
    public TimeManager timeManager;
    // Start is called before the first frame update
    void Start()
    {
        deathCanvas.enabled = false;
        StartCoroutine(timeManager.StandardSpeed());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnDeath(){
        // StartCoroutine(timeManager.FreezeTime());
        deathCanvas.enabled = true;
        indicator.active = false;
        timerScript.timerEnabled = false;
        // indicator.enabled = false;
    }
    
    public void Restart(){
        // StartCoroutine(timeManager.StandardSpeed());
        
        tapDetectionScript.score = 0;
        timerScript.runTimer = 0f;
        // indicator.enabled = true;
        deathCanvas.enabled = false;
        indicator.active = true;
        timerScript.timer = TimerDefault;
        timerScript.timerEnabled = true;
        timerScript.AddRepeat();
    }
}