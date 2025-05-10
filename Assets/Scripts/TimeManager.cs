using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public bool startTimescaleReset;
    // Start is called before the first frame update
    void Start()
    {
        if(startTimescaleReset == true){
            StandardSpeed();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator TimeScale(float scale){
        yield return Time.timeScale = scale;
    }
    public IEnumerator FreezeTime(){
        yield return Time.timeScale = 0.0f;
    }
    public IEnumerator StandardSpeed(){
        yield return Time.timeScale = 1.0f;
    }
}
