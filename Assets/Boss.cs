using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class Boss : MonoBehaviour
{
    private Movement movement;
    public SpriteRenderer SpriteRenderer;
    private Rigidbody2D rigid;
    public Transform laserSpawnpoint;
    public Transform laserSpawnpoint2;
    public int health= 100;
    public GameObject laser;
    private float laserTimer = 0.85f;
    public float laserTimerNumber = 0.85f;
    public bool isPhase2 = false;
    public float winningTimer = 8f;
    public bool isDead = false;
    public GameObject gun;
    public GameObject spawner;
        
    //public GameObject LavaFallingFromCeiling;
    //public Transform lavaSpawnpoint;
  //  private bool lavaHasSpawned = false;
    public GameObject winningText;
    private LevelSwitcher levelSwitcher;  
    void Start()
    {
        movement = FindFirstObjectByType<Movement>();
        SpriteRenderer = GetComponent<SpriteRenderer>();
        rigid = GetComponent<Rigidbody2D>();
        levelSwitcher = FindFirstObjectByType<LevelSwitcher>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isPhase2)
        {
            
            gun.SetActive(true);
        }
        // int randomIndex = Random.Range(0, 2);
        laserTimer -= Time.deltaTime;
        if (laserTimer <= 0 && !isDead && isPhase2 /*&& randomIndex ==0*/)
        {
            Instantiate(laser, laserSpawnpoint.position, Quaternion.identity);
            laserTimer = laserTimerNumber;
            
        }
      /*  else if (laserTimer <=0 && !isPhase2 && randomIndex ==1)
        {
            Instantiate(laser, laserSpawnpoint2.position, Quaternion.identity);
            laserTimer = laserTimerNumber;
        }*/

       
       
       /* if (health <= 50)
        {
            isPhase2 = true;
            Debug.Log("a intrat in phase 2");
        }*/
       /* if(isPhase2&& !lavaHasSpawned)
        {
            Instantiate(LavaFallingFromCeiling, lavaSpawnpoint.position, Quaternion.identity);
          
            lavaHasSpawned = true;
   
        }*/

        if (health <= 0 )
        {
            isPhase2 = true;
            levelSwitcher.DestroyRemains();
          //  spawner.SetActive(false);
            isDead = true;
            winningTimer -= Time.deltaTime;
            winningText.SetActive(true);
            //levelSwitcher.Wins();
           
            print(winningTimer);
            

           

            if(winningTimer <=0 ||winningTimer<=0 && movement.isDead)
            {
                movement.points += 10000;

                winningText.SetActive(false);
                levelSwitcher.currentDialogue = 15;
                levelSwitcher.Wins();
                
                gameObject.SetActive(false);
            }
            

                // levelSwitcher.Wins(); fa ba un win screen ceva
                print("fa ba un win screen ceva credits");
            
        }
       
    }
    private void OnEnable()
    {
        health = 50;
        winningTimer = 4f;
        print("good luck lmao");
        if(isPhase2)
        {
            isPhase2 = true;
        }
        else
        {
            isPhase2 = false;
        }
            
        gun.SetActive(false);
    }

}
