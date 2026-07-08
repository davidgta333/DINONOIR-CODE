using TMPro;
using UnityEngine;
using System.Collections;

public class Dialogue : MonoBehaviour
{
    public float TypeSpeed=0.2f;
    [TextArea(3, 10)]
    public string[] lines;
    private LevelSwitcher levelSwitcher;
    public TMP_Text dialogueText;
    private Movement movement;
    
    void Start()
    {
       
        levelSwitcher = FindFirstObjectByType<LevelSwitcher>();
       
        //StartCoroutine(typeDialogue());
    }
    private void Update()
    {
       

       /* if (levelSwitcher.cutscenePlaying == true && levelSwitcher.isHub == true)
        {
            StartCoroutine(typeDialogue());
       Debug.Log("da ma chiar a inceput cred sper ca sa si oprit");
        }*/
    }
    // Update is called once per frame

    public IEnumerator typeDialogue()
    {


        /*  Debug.Log("a inceput dialogu");
          if(levelSwitcher.cutscenePlaying)
          {
              levelSwitcher.dialogueBox.SetActive(true);
          }
          else
          {
              levelSwitcher.dialogueBox.SetActive(false);
          }*/


      
            dialogueText.text = "";
        string currentLine = lines[levelSwitcher.currentDialogue];
        

       // bool is1Talking = true;

       /* if (is1Talking)
        {
            levelSwitcher.dialogueSprites[2].SetActive(true);
            levelSwitcher.dialogueSprites[1].SetActive(false);
        }
        else
        {
            levelSwitcher.dialogueSprites[1].SetActive(true);
            levelSwitcher.dialogueSprites[2].SetActive(false);
        }*/

            for (int i = 0; i < currentLine.Length; i++)
            {
                dialogueText.text += currentLine[i];
                yield return new WaitForSeconds(TypeSpeed);

            }
        
        print(levelSwitcher.is1Talking);
       
    }
   
   
}
