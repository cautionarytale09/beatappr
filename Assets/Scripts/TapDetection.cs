using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class TapDetection : MonoBehaviour
{
    public RandomGen indicatorRnd;
    public Timer timer;
    public float score = 0;
    public float timerBonus;
    public float scoreBonus;
    SwitchScene sceneSwitch;
    public Death death;
    public float highScore; 
    public Save saveScript;
    public KeyCode key;
    // Start is called before the first frame update
    void Start()
    {
        highScore = saveScript.LoadScore();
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
        if (Input.GetKeyDown(key)){
            TapDetected();
        }
        if (Input.GetMouseButtonDown(0)){
            TapDetected();
        }
    }
    void TapDetected(){
        if (indicatorRnd.beatenabled){
            if (indicatorRnd.scored == false){
                timer.timer = timer.timer + timerBonus;
                score = score + scoreBonus;
                indicatorRnd.scored = true;
            }
        } else{
            BadTap();
        }
    }

    public void BadTap(){
        if (score > highScore){
            saveScript.SaveScore(score);
            highScore = score;
        }
        death.OnDeath();
    }
    // public void LoadData( ){
    //     this.highScoreTime = data.BestScoreTime;
    //     this.highScoreScore = data.BestScoreScore;
    //     // FileDataHandler.Save(data);
    // }

    // public void SaveData(ref GameData data){
    //     if (timer.timer > highScoreTime){
    //         data.BestScoreTime = timer.timer;
    //     }
    //     if (score > highScoreScore){
    //         data.BestScoreScore = score;
    //     }
    // }
}