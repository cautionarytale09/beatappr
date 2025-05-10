using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Death : MonoBehaviour
{
    public TapDetection tapDetectionScript;
    public Timer timerScript;
    string message;
    public float TimerDefault;
    public GameObject deathCanvas;
    public GameObject indicator;
    public TimeManager timeManager;
    public GameObject colourHelper;
    public bool colourHelperActive;
    public GameObject colourTick;
    public GameObject colourCross;
    public Save saveScript;
    public bool resetTimeOnRestart;
    // Start is called before the first frame update
    void Start()
    {
        deathCanvas.active = false;
        StartCoroutine(timeManager.StandardSpeed());
        if (saveScript.LoadHelperSettings() ==  1){
            colourHelperActive = true;
        } else{
            colourHelperActive = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (colourHelperActive == false){
            colourHelper.active = false;
        }
    }

    public void OnDeath(){
        // StartCoroutine(timeManager.FreezeTime());
        deathCanvas.active = true;
        indicator.active = false;
        timerScript.timerEnabled = false;
        colourHelper.active = false;
        // indicator.active = false;
    }
    
    public void Restart(){
        // StartCoroutine(timeManager.StandardSpeed());
        deathCanvas.active = false;
        tapDetectionScript.score = 0;
        timerScript.runTimer = 0f;
        // indicator.active = true;
        colourHelper.active = true;
        colourCross.active = false;
        colourTick.active = false;
        indicator.active = true;
        timerScript.timer = TimerDefault;
        timerScript.timerEnabled = true;
        if (resetTimeOnRestart == true){
            timeManager.StandardSpeed();
        }
    }
}