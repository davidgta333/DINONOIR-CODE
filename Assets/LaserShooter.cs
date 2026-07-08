using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

public class LaserShooter : MonoBehaviour
{
    public GameObject laserObject;
    public Transform laserSpawn;
    public Movement movement;
    public float timer = 0.5f;
    private Boss boss;
    private LevelSwitcher levelSwitcher;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movement = GetComponent<Movement>();
        boss = FindFirstObjectByType<Boss>();
        levelSwitcher = FindFirstObjectByType<LevelSwitcher>();
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if(Keyboard.current.zKey.isPressed && levelSwitcher.currentLevel==5 && timer <= 0)
        {
            Instantiate(laserObject, laserSpawn.position, Quaternion.identity);
            
            timer = 0.5f;
        }
        
       
    }

}
