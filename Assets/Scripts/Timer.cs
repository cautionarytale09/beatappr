using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public float timer = 60;
    public float interval;
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("TimerFunction", 0f, interval);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void TimerFunction(){
        timer = timer - interval;
    }
}
