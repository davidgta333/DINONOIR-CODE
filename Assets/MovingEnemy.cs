
using UnityEngine;

public class MovingEnemy : MonoBehaviour
{
    private Rigidbody2D rigid;
    public float speed = 5f;
    private float timer;
    public bool isGoingUp = true;
    public Movement movement;
   
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     
        rigid = GetComponent<Rigidbody2D>(); 
        movement = FindFirstObjectByType<Movement>();
        timer = 0.6f;

       
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        rigid.transform.position += Vector3.left * speed * Time.deltaTime;

       
        if(timer > 0 && isGoingUp)
        {
            rigid.transform.position += Vector3.up * speed * Time.deltaTime;
         
        }
        else if(timer > 0 && !isGoingUp)
        {
            rigid.transform.position += Vector3.down * speed * Time.deltaTime;
        }
        
        if(timer <=0 && isGoingUp)
        {
            timer = 0.6f;
            isGoingUp = false;
        }
        else if(timer <=0 && !isGoingUp)
        {
            timer = 0.6f;
            isGoingUp = true;
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))//&& movement.hasArmor == false)
        {
            movement.isDead = true;
        }
        /*else if(collision.gameObject.CompareTag("Player"))
        {
            movement.hasArmor = false;
            Destroy(gameObject);
        }*/
    }




}
