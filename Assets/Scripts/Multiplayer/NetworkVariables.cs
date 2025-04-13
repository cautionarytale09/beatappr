using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.Linq;

public class NetworkVariables : MonoBehaviour
{
    public string[] players = {"name1"};
    public float[] scores = {1f};
    public int playernum = 1;
    public int currentPlayerNum;
    public float currentScore;
    public int place;
    public float name;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        Array.Reverse(scores);
        scores[currentPlayerNum] = currentScore;
        for (int i = 0; i < playernum; i++){
            
        }
    }
}
