using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomGen : MonoBehaviour
{
    public bool beatenabled = false;
    public float beatLength;
    public float beatInterval;
    float rndNum;
    public GameObject indicator;
    public SpriteRenderer spriteRenderer;
    public Save saveScript;
    public Color beaton;
    public Color beatoff;
    public float beatProbability;
    public bool scored = false;
    public GameObject beatCheck;
    public GameObject beatCross;
    bool colourHelperEnabled;
    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1.0f;
        InvokeRepeating("ChooseRND", 0f, beatInterval);
        if (saveScript.LoadHelperSettings() == 0){
            colourHelperEnabled = false;
        } else{
            colourHelperEnabled = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (rndNum == 1.0f){
            StartCoroutine(enumerator());
        }
        if (scored == true || beatenabled == false){
            spriteRenderer.color = beatoff;
            if (colourHelperEnabled == true){
                beatCheck.active = false;
                beatCross.active = true;
            }
        }
    }

    void ChooseRND(){
        rndNum = Mathf.Round(UnityEngine.Random.Range(0.0f, beatProbability) * 1f) * 1f;
        // Debug.Log(rndNum);
    }

    IEnumerator enumerator(){
        beatenabled = true;
        scored = false;
        spriteRenderer.color = beaton;
        if (colourHelperEnabled == true){
            beatCheck.active = true;
            beatCross.active = false;
        }
        // Debug.Log(beaton);
        yield return new WaitForSeconds(beatLength);
        spriteRenderer.color = beatoff;
        beatenabled = false;
        if (colourHelperEnabled == true){
            beatCheck.active = false;
            beatCross.active = true;
        }
    }
}