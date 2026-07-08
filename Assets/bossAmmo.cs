using UnityEngine;

public class bossAmmo : MonoBehaviour
{
    private Rigidbody2D rigid;
    public float speed = 7f;
    private float destroyTimer =7f;
    private Movement movement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        movement = FindFirstObjectByType<Movement>();
    }

    // Update is called once per frame
    void Update()
    {

        transform.position += Vector3.left * speed * Time.deltaTime;
        if(destroyTimer<=0)
        {
            Destroy(gameObject);

        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            movement.isDead = true;
        }
    }
}
