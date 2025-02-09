using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class UIManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public Timer timer;
    public TapDetection score;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timerText.text = "Timer: " + timer.timer.ToString();
        scoreText.text = "Score: " + score.score.ToString();
    }
}