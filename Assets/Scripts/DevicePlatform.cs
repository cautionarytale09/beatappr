using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DevicePlatform : MonoBehaviour
{
    // Start is called before the first frame update
    public bool pc = true;
    public RuntimePlatform fakePlatform;
    public RuntimePlatform platform;
    void Start()
    {
        platform = Application.platform;
        #if UNITY_EDITOR
            platform = fakePlatform;
            Debug.Log(platform);
        #endif
        if (platform == RuntimePlatform.Android){
           pc = false;
        }
        if (platform == RuntimePlatform.IPhonePlayer){
            pc = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}