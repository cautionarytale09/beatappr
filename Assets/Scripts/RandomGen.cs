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
    MeshRenderer gameObjectRenderer;
    Material beaton;
    Material beatoff;
    // Start is called before the first frame update
    void Start()
    {
        beaton = new Material(Shader.Find("BeatOn"));
        beatoff = new Material(Shader.Find("BeatOff"));
        gameObjectRenderer = indicator.GetComponent<MeshRenderer>();
        InvokeRepeating("ChooseRND", 0f, beatInterval);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void ChooseRND(){
        rndNum = Random.value;
        if (rndNum == 0f){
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
}
