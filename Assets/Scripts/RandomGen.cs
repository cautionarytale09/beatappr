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
    SpriteRenderer gameObjectRenderer;
    public Material beaton;
    public Material beatoff;
    public float beatProbability;
    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1.0f;
        gameObjectRenderer = indicator.GetComponent<SpriteRenderer>();
        InvokeRepeating("ChooseRND", 0f, beatInterval);
    }

    // Update is called once per frame
    void Update()
    {
        if (rndNum == 1.0f){
            beatenabled = true;
            gameObjectRenderer.material = beaton;
            new WaitForSeconds(beatLength);
            gameObjectRenderer.material = beatoff;
            beatenabled = false;
        } else{
            gameObjectRenderer.material = beatoff;
            beatenabled = false;
        }
    }

    void ChooseRND(){
        rndNum = Mathf.Round(UnityEngine.Random.Range(0.0f, beatProbability) * 1f) * 1f;
        Debug.Log(rndNum);
    }
}
