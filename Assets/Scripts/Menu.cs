using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Menu : MonoBehaviour
{
    public GameObject mobileCanvas;
    public GameObject pcCanavas;
    public Vector2 pcRes;
    public Vector2 mobileRes;
    public Vector2 res;
    public bool mobile;
    // Start is called before the first frame update
    void Start()
    {
        Screen.autorotateToLandscapeLeft = false;
        Screen.autorotateToLandscapeRight = false;
        mobileCanvas.active = false;
        pcCanavas.active = true;
        mobile = false;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(Screen.currentResolution);
        res = new Vector2(Screen.currentResolution.width, Screen.currentResolution.height);
        if (Vector2.Distance(mobileRes, res) < Vector2.Distance(pcRes, res)){
            pcCanavas.active = false;
            mobileCanvas.active = true;
            mobile = true;
        } else{
            mobileCanvas.active = false;
            pcCanavas.active = true;
            mobile = false;
        }
    }
}
