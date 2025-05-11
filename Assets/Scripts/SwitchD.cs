using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SwitchD : MonoBehaviour
{
    public Save saveScript;
    // public Toggle colourBlindToggleM;
    public Toggle colourBlindToggleD;
    public Menu menuScript;

    // void Start(){
    //     if(saveScript.LoadHelperSettings() == 1){
    //         colourBlindToggleM.isOn = true;
    //         colourBlindToggleD.isOn = true;
    //     } else{
    //         colourBlindToggleM.isOn = false;
    //         colourBlindToggleD.isOn = false;
    //     }
    // }
    public void ChangeScene(string sceneName){
        SceneManager.LoadScene(sceneName);
    }
    
    public void Play(){
        // if (menuScript.mobile = true){
        //     if (colourBlindToggleM.isOn == true){
        //         saveScript.SaveHelperSettings(1);
        //     } else{
        //         saveScript.SaveHelperSettings(0);
        //     }
        // } else{
            if (colourBlindToggleD.isOn == true){
                saveScript.SaveHelperSettings(1);
            } else{
                saveScript.SaveHelperSettings(0);
            }
        // }
        SceneManager.LoadScene("Game", LoadSceneMode.Single);
    }
}