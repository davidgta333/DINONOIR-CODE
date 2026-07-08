using UnityEngine;

public class Spawner : MonoBehaviour
{
    public Transform spawnpoint;
    public GameObject[] obstacles;
    public float timer;
    public GameObject winningEnemy;
    public float winningEnemyTimer;
    private Movement Movement;
    public float timerValue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
        Movement = FindFirstObjectByType<Movement>();
        
    }
    // Update is called once per frame
    void Update()
    {
        int randomIndex = Random.Range(0, obstacles.Length);

        timer -= Time.deltaTime;
        winningEnemyTimer -= Time.deltaTime;
        if (timer <= 0 && !Movement.didWinningEnemySpawn)
        {
            timer = timerValue;
         Instantiate(obstacles[randomIndex], spawnpoint.position, Quaternion.identity);
        }
        if(winningEnemyTimer <=0)
        {
            Movement.didWinningEnemySpawn =true;
            winningEnemyTimer = 40f;
            LoadWinningEnemy();
        }
    }
    void LoadWinningEnemy()
    {
        Instantiate(winningEnemy, spawnpoint.position, Quaternion.identity);
    }
   


}
