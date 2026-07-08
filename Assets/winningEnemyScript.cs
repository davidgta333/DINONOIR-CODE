using UnityEngine;

public class winningEnemyScript : MonoBehaviour
{
    public float speed;
    public LevelSwitcher levelSwitcher;
    public Movement Movement;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelSwitcher = FindFirstObjectByType<LevelSwitcher>();
        Debug.Log("am schimbat aici logica de unlockedLevel btw");
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //uite aicia ma
        if (collision.gameObject.CompareTag("Player") && levelSwitcher.unlockedLevels <= levelSwitcher.currentLevel)
        {
            levelSwitcher.unlockedLevels = levelSwitcher.currentLevel;
            print(levelSwitcher.unlockedLevels);
            if (levelSwitcher.unlockedLevels == 0)
            {
                levelSwitcher.currentDialogue = 0;
            }
            if (levelSwitcher.unlockedLevels == 1)
            {
                levelSwitcher.currentDialogue = 3;
            }
            if (levelSwitcher.unlockedLevels == 2)
            {
                levelSwitcher.currentDialogue = 6;
            }
            if (levelSwitcher.unlockedLevels == 3)
            {
                levelSwitcher.currentDialogue = 9;
            }
            if (levelSwitcher.unlockedLevels == 4)
            {
                levelSwitcher.currentDialogue = 12;
            }

        }
        if (collision.gameObject.CompareTag("Player") && levelSwitcher.currentLevel>=1)
        {
     
            levelSwitcher.Wins();
           // GoToHub();
        }
       

    }
    private void GoToHub()
    {
        levelSwitcher.groundRemover = GameObject.FindGameObjectsWithTag("Ground");
        levelSwitcher.remains = GameObject.FindGameObjectsWithTag("Obstacle");
        levelSwitcher.currentLevel = 0;

       

        for (int i = 0; i < levelSwitcher.remains.Length; i++)
        {
            levelSwitcher.remains[i].SetActive(false);    
        }
        for (int i = 0; i < levelSwitcher.gameObjects.Length; i++)
        {
            levelSwitcher.gameObjects[0].SetActive(true);
        }
        for(int i = 0; i <levelSwitcher.groundRemover.Length; i++)
        {
            levelSwitcher.groundRemover[i].SetActive(false);
        }


        Movement = FindFirstObjectByType<Movement>();
        Movement.rigid.transform.position = new Vector2(0f, 0f);
    }
  
}
