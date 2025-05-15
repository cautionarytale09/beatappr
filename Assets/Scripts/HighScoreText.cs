using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HighScoreText : MonoBehaviour
{
    public TextMeshProUGUI text;
    public Save saveScript;
    float score;
    // Start is called before the first frame update
    void Start()
    {
        score = saveScript.LoadScore();
    }

    // Update is called once per frame
    void Update()
    {
        text.text = "Personal Best: " + score;
    }
}
