using System.Collections;
using System.Runtime.CompilerServices;

using UnityEngine;
using UnityEngine.InputSystem;

public class LevelSwitcher : MonoBehaviour
{
    public int currentLevel;
    public GameObject[] gameObjects;
    private Movement movement;
    public GameObject retryScreen;
    public GameObject retryMessage;
    public GameObject[] remains;
    public bool isHub= true;
    public Rigidbody2D selecter;
    private winningEnemyScript winningEnemyScript;
    public int unlockedLevels = 0;
    //cutscene
    private Dialogue Dialogue;
    public int cutscene;
    public GameObject dialogueBox;
    public int currentDialogue = 0;
    public bool cutscenePlaying = false;
    public GameObject[] dialogueSprites;
    private bool didDialogueEnd = false;
    public bool is1Talking;
    public GameObject dialogueBackground;
    //cutscene end
    public GameObject[] groundRemover;
    public GameObject[] levelUnlockedPopup;
    private int positionChecker = 0;
    private Boss Boss;
    public GameObject[] backgrounds;
    public GameObject notUnlocked;
   
    //modifiers

    //wind
    private bool wind = false;
    public float windForce = 0.3f;
    //random speed
    private bool randomSpeed = false;
    public float randomSpeedSpeed;
    //moon gravity
    private bool moonGravity = false;
    public float MoonGravity = 5f;
    //meteorit
    private bool meteorite = false;
    public GameObject meteoriteObject;
    public Transform meteoriteSpawnpoint;

    public GameObject soundHub;
    public GameObject soundGame;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Dialogue = FindFirstObjectByType<Dialogue>();
        Boss = FindFirstObjectByType<Boss>();
        winningEnemyScript = FindFirstObjectByType<winningEnemyScript>();
        movement = FindFirstObjectByType<Movement>();
    } 
    void LoadCutscene()
    {
  
        StartCoroutine(Dialogue.typeDialogue());

    }
    void Update()
    {
       if(isHub)
        {
            soundGame.SetActive(false);
            soundHub.SetActive(true);
            
        }
        if(!isHub)
        {
            soundHub.SetActive(false);
            soundGame.SetActive(true);

        }

        if (cutscenePlaying)
        {
            dialogueBox.SetActive(true);
            dialogueBackground.SetActive(true);

        }
        else
        {
            dialogueBox.SetActive(false);
            dialogueBackground.SetActive(false);
            dialogueSprites[0].SetActive(false);
            dialogueSprites[1].SetActive(false);
        }

        if (cutscenePlaying && currentDialogue == 2)//tine minte ideea cu spackey apasat aici in if
        {
            currentDialogue = 0;
            cutscenePlaying = false;

        }
        if (cutscenePlaying && currentDialogue == 5)
        {
            currentDialogue = 3;
            cutscenePlaying = false;
        }
        if(cutscenePlaying&& currentDialogue == 8)
        {
            currentDialogue = 6;
            cutscenePlaying = false;
        }
        if(cutscenePlaying && currentDialogue ==11)
        {
            currentDialogue = 9;
            cutscenePlaying =false;
        }
        if(cutscenePlaying && currentDialogue ==14)
        {
            currentDialogue = 12;
            cutscenePlaying = false;
        }
        if (cutscenePlaying && currentDialogue == 17)
        {
            currentDialogue = 15;
            cutscenePlaying = false;
        }
       
       /* if (unlockedLevels == 0)
        {
            currentDialogue = 0;
        }
        if (unlockedLevels == 1)
        {
            currentDialogue = 3;
        }
        if (unlockedLevels == 2)
        {
            currentDialogue = 6;
        }
        if(unlockedLevels == 3)
        {
            currentDialogue = 9;
        }
        if (unlockedLevels ==4)
        {
            currentDialogue = 12;
        }
        
            
        }*/
        //cutscene player
        if (cutscenePlaying && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            currentDialogue++;
            is1Talking = !is1Talking;
            LoadCutscene();
           
        }
        if (isHub && Keyboard.current.spaceKey.wasPressedThisFrame && positionChecker == 0 && !cutscenePlaying)
        {
            is1Talking = false;
            cutscenePlaying = true;
            LoadCutscene();

        }
        if (is1Talking && cutscenePlaying)
        {
            dialogueSprites[0].SetActive(true);
            dialogueSprites[1].SetActive(false);
        }
        else if (!is1Talking && cutscenePlaying)
        {
            dialogueSprites[0].SetActive(false);
            dialogueSprites[1].SetActive(true);
        }

        //while in hub
        if (currentLevel == 0)
        {
            isHub = true;
            /*backgrounds[0].SetActive(true);
            backgrounds[1].SetActive(true);
            backgrounds[2].SetActive(true);
            backgrounds[3].SetActive(true);
            */
        }
        else
        {
            isHub = false;
           /* backgrounds[0].SetActive(false);
            backgrounds[1].SetActive(false);
            backgrounds[2].SetActive(false);
            backgrounds[3].SetActive(false);*/
        }

        //level selecter
        if (isHub && Keyboard.current.rightArrowKey.wasPressedThisFrame && positionChecker <= 4 && !cutscenePlaying)
        {
            selecter.transform.localPosition += new Vector3(2.5f, 0f, 0f);
            positionChecker++;
            Debug.Log(positionChecker);
        }

        if(isHub && Keyboard.current.leftArrowKey.wasPressedThisFrame && positionChecker >= 1 && !cutscenePlaying)
        {
            selecter.transform.localPosition += new Vector3(-2.5f, 0f, 0f);
            positionChecker--;
            Debug.Log(positionChecker);
        }

        //level switches
        if (isHub && Keyboard.current.spaceKey.wasPressedThisFrame && positionChecker == 1 && unlockedLevels >= 0 && !cutscenePlaying)
        {
            currentLevel =1;
            LoadLevel();

        }
        if (isHub && Keyboard.current.spaceKey.wasPressedThisFrame && positionChecker == 2 && unlockedLevels >= 1 && !cutscenePlaying)
        {
            currentLevel = 2;
            LoadLevel();
        }
        if(isHub && Keyboard.current.spaceKey.wasPressedThisFrame && positionChecker ==3 && unlockedLevels >=2 && !cutscenePlaying)
        {
            currentLevel = 3;
            LoadLevel();
        }
        if(isHub &&Keyboard.current.spaceKey.wasPressedThisFrame && positionChecker ==4 && unlockedLevels >=3 && !cutscenePlaying)
        {
            currentLevel = 4;
            LoadLevel();
        }
        if(isHub && Keyboard.current.spaceKey.wasPressedThisFrame && positionChecker ==5 && unlockedLevels >=4 && !cutscenePlaying)
        {
            currentLevel = 5;
            LoadLevel();
          
        }
        if(isHub && unlockedLevels<positionChecker-1)
        {
            notUnlocked.SetActive(true);

        }
        else
        {
            notUnlocked.SetActive(false);
        }





        //retry
        if (movement.isDead)
        {
            Dies();
        }
        if(movement.isDead && Keyboard.current.rKey.wasPressedThisFrame)
        {
            Restarts();               
        }

        /*if(unlockedLevels == 3)
        {
            movement.hasUnlockedArmor = true;
           
        */
      

        

       
        
    }
    public void Dies()
    {
        retryScreen.SetActive(true);
       // retryMessage.SetActive(true);
        gameObjects[currentLevel].SetActive(false);
        DestroyRemains();
        movement.didWinningEnemySpawn = false;

    }

    public void Restarts()
    {
        movement.isDead = false;
        retryScreen.SetActive(movement.isDead = false);
       // retryMessage.SetActive(false);
        currentLevel = 0;
        gameObjects[currentLevel].SetActive(true);
        movement.points = 0;
        movement.hasPropellerHat = false;
        movement.isJotaro = false;
        
    }
    public void Wins()
    {
        gameObjects[currentLevel].SetActive(false);
        DestroyRemains();
        movement.didWinningEnemySpawn = false;
        currentLevel = 0;
        gameObjects[currentLevel].SetActive(true);
        levelUnlockedPopup[unlockedLevels].SetActive(true);
        movement.hasPropellerHat = false;
        movement.isJotaro = false;
        movement.iddqd = false;
        
        
    }



    public void LoadLevel()
    {
      
        for (int i = 0; i < gameObjects.Length; i++)
        {
            gameObjects[i].SetActive(false);
        }

        movement.rigid.transform.position = new Vector2(-7f, -2.367f);
            gameObjects[currentLevel].SetActive(true);

       /* if(movement.hasUnlockedArmor)
        {
            movement.hasArmor = true;
        }*/
    //nu prea stiu ce e cu eroarea asta   levelUnlockedPopup[unlockedLevels].SetActive(false);
        if(unlockedLevels ==5 && currentLevel == 5)
        {
            movement.hasUnlockedLaser = true;
        }
        else
        {
            movement.hasUnlockedLaser = false;
        }
        if(movement.isJotaro)
        {
            movement.UnleashStarPlatinum();
        }
        else
        {
            movement.isJotaro = false;
            movement.jotaroFists.SetActive(false);
            movement.jotaroHat.SetActive(false);
        }
        if (movement.iddqd)
        {
            movement.IDDQD();
        }
        else
        {
            movement.iddqd = false;
        }
      //  ModifierRoulette();

    }
   public void DestroyRemains()
    {
        remains = GameObject.FindGameObjectsWithTag("Obstacle");

        for(int i = 0; i < remains.Length; i++)
        {
            remains[i].SetActive(false);
            Destroy(remains[i]);
        }
    }

   

    //modifiers

    private void ModifierRoulette()
    {
        int randomNumber = Random.Range(0, 101);

        if (randomNumber > 3)
        {
            DeactivateModifiers();
           
        }
        else if (randomNumber == 0)
        {
            Wind();
        }
        else if (randomNumber == 1)
        {
            RandomSpeed();
        }
        else if (randomNumber == 2)
        {
            MoonGravityActivation();
        }
        else if ( randomNumber ==3)
        {
            Meteorite();
        }
        
            
        
    }

    private void Meteorite()
    {
        Instantiate(meteoriteObject, meteoriteSpawnpoint.position, Quaternion.identity);
        
    }
    private void MoonGravityActivation()
    {
        movement.rigid.gravityScale = MoonGravity;
       
    }
    private void RandomSpeed()
    {
       
        movement.jotaroFists.SetActive(true);
        for(int i =0; i <unlockedLevels; i++)
        {
            currentLevel++;
        }
       
        
    }
    private void Wind()
    {
       
        movement.rigid.transform.position += Vector3.right * windForce * Time.deltaTime;
    }

    private void DeactivateModifiers()
    {
        windForce = 0;
        movement.rigid.gravityScale = 2f;
       
    }
   
}
