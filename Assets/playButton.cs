using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;
using System.Runtime.CompilerServices;

public class playButton : MonoBehaviour
{
    
   
    // Update is called once per frame
    void Update()
    {
        
        
      
      
       
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(1);
        }
       
    }
   
   
}
