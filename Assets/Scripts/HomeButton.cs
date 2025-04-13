using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeButton : MonoBehaviour
{
    public string scenename;
    public TapDetection tapDetectionScript;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void Home(){
        if (tapDetectionScript.score > tapDetectionScript.highScore){
            tapDetectionScript.saveScript.SaveScore(tapDetectionScript.score);
            tapDetectionScript.highScore = tapDetectionScript.score;
        }
        SceneManager.LoadScene(scenename);
    }
}
