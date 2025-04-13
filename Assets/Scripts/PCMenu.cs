using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PCMenu : MonoBehaviour
{
    public DevicePlatform devicePlatformScript;
    public GameObject pcCanvas;
    public GameObject standardCanvas;
    public bool autoPcMode;
    
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(Screen.currentResolution);
        if (autoPcMode == true){
            pcCanvas.active = true;
            standardCanvas.active = false;
        } else{
            pcCanvas.active = false;
            standardCanvas.active = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(devicePlatformScript.pc == true){
            pcCanvas.active = true;
            standardCanvas.active = false;
        }
        else
        {
            if (devicePlatformScript.pc == false){
                pcCanvas.active = false;
                standardCanvas.active = true;
            }
        }
    }
}
