using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Laser : MonoBehaviour
{
    private Rigidbody2D rigid;
    public float speed = 15f;
    public Boss Boss;
    private float destroyTimer=20f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        Boss = FindFirstObjectByType<Boss>();
        
    }

    // Update is called once per frame
    void Update()
    {
        rigid.transform.position += Vector3.right * speed * Time.deltaTime;
        destroyTimer -= Time.deltaTime;
        if (destroyTimer <= 0)
        {
            Destroy(gameObject);
           
        }
            
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Boss"))
        {
            Boss.health--;
            Destroy(gameObject);
            
        }
    }
}
