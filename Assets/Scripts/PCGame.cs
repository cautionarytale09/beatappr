using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PCGame : MonoBehaviour
{
    public DevicePlatform devicePlatformScript;
    public GameObject pcCanvasD;
    public GameObject standardCanvasD;
    public GameObject pcCanvasH;
    public GameObject standardCanvasH;
    // Start is called before the first frame update
    void Start()
    {
        pcCanvasD.active = true;
        standardCanvasD.active = false;
        pcCanvasH.active = true;
        standardCanvasH.active = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(devicePlatformScript.pc == true){
            pcCanvasD.active = true;
            standardCanvasD.active = false;
            pcCanvasH.active = true;
            standardCanvasH.active = false;
        }
        else
        {
            if (devicePlatformScript.pc == false){
                pcCanvasD.active = false;
                standardCanvasD.active = true;
                pcCanvasH.active = false;
                standardCanvasH.active = true;
            }
        }
    }
}
