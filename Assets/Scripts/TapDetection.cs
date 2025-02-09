using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class TapDetection : MonoBehaviour
{
    public RandomGen indicatorRnd;
    public Timer timer;
    public int score = 0;
    public float timerBonus;
    public int scoreBonus;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        foreach (Touch touch in Input.touches) {
            if (touch.fingerId == 0) {
                TapDetected();
            }

            if (touch.fingerId == 1) {
                TapDetected();
            }
        }
    }

    void TapDetected(){
        if (indicatorRnd.beatenabled){
            timer.timer = timer.timer + timerBonus;
            score = score + scoreBonus;
        } else{
            BadTap();
        }
    }

    void BadTap(){
        Time.timeScale = 0;
    }
}
