using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NetworkScoreManager : MonoBehaviour
{
    public NetworkVariables networkVariables;
    public TapDetection tapDetectionScript;
    string[] players;
    float[] scores;
    int place = 0;
    int playernum;
    public TextMeshProUGUI placeText;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        playernum = networkVariables.playernum;
        players = networkVariables.players;
        float[] scores = networkVariables.scores;
        networkVariables.currentScore = tapDetectionScript.score;
    }
}
