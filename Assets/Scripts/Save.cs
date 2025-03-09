using UnityEngine;
public class Save : MonoBehaviour
{
    public void SaveScore(float score){
        PlayerPrefs.SetFloat("highscore", score);
    }
    public float LoadScore(){
        return PlayerPrefs.GetFloat("highscore");
    }
}