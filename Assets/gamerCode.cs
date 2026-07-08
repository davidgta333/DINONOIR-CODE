
using System.Collections;

using UnityEngine;
using UnityEngine.InputSystem;

public class gamerCode : MonoBehaviour
{
    private Movement movement;
    private LevelSwitcher levelSwitcher;
    public int currentStep=0;
    public int currentStepIDDQD = 0;

    private void Start()
    {
        movement = FindFirstObjectByType<Movement>();
    }

    private Key[] cod =
        {
        Key.UpArrow,
        Key.UpArrow,
        Key.DownArrow,
        Key.DownArrow,
        Key.LeftArrow,
        Key.RightArrow,
        Key.LeftArrow,
        Key.RightArrow,
        Key.B,
        Key.A,
        Key.Enter
        };

    private Key[] codIDDQD =
        {
          Key.I,
          Key.D,
          Key.D,
          Key.Q,
          Key.D
        };

    private void Update()
    {

        //primu cod
        if (Keyboard.current[cod[currentStep]].wasPressedThisFrame)
        {
            currentStep++;
            if (currentStep >= cod.Length)
            {
               
                movement.hasPropellerHat = true;
                    currentStep = 0;
            }
        }
        else
        {
            currentStep = 0;
        }



//cod iddqd 

        if (Keyboard.current[codIDDQD[currentStepIDDQD]].wasPressedThisFrame)
        {
            currentStepIDDQD++;
        if(currentStepIDDQD >= codIDDQD.Length)
            {
                
                movement.iddqd = true;
                currentStepIDDQD = 0;
            }
        }
        else
        {
            currentStepIDDQD = 0;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created

}
