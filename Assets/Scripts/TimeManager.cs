using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator TimeScale(float scale){
        yield return Time.timeScale = scale;
    }
    public IEnumerator FreezeTime(){
        yield return Time.timeScale = 0;
    }
    public IEnumerator StandardSpeed(){
        yield return Time.timeScale = 1;
    }
}
