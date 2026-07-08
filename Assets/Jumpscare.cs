using System.Collections;
using Unity.Collections.LowLevel.Unsafe;

using UnityEngine;

public class Jumpscare : MonoBehaviour
{
    public float timer = 10f;
    public GameObject jumpscare;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int randomIndex = Random.Range(0, 10001);
        timer -= Time.deltaTime;

        if (timer <= 0 && randomIndex == 10000)
        {
            jumpscare.SetActive(true);
            timer = 10f;
           
        }
        else
        {
            
            jumpscare.SetActive(false);
            timer = 10f;
        }
      
    }
  
}
