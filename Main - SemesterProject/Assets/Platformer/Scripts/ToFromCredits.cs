using UnityEngine;
using UnityEngine.SceneManagement; // Required for scene switching

public class ToFromCredits : MonoBehaviour
{
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        saveState.controls.TransitionScreens.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if(saveState.controls.TransitionScreens.enabled){
            if(saveState.controls.TransitionScreens.credits.IsPressed()){
                
                saveState.controls.TransitionScreens.Disable(); 
                if(SceneManager.GetActiveScene().name != "Credits"){
                    SceneManager.LoadScene("Credits"); 
                }else{
                    SceneManager.LoadScene("Win");
                }
            }
        }
    }
}
