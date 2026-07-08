using Unity.VisualScripting;
using UnityEngine;

public class backgroundMover : MonoBehaviour
{
    private Rigidbody2D rigid;
    public float speed = 5f;
    public float coordX = 0f;
    public float coordY = 1f;
    private SpriteRenderer spriteRenderer;
    private float backgroundWidth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        backgroundWidth = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    // Update is called once per frame
    void Update()
    {
        rigid.linearVelocity = Vector2.left * speed ;
        if(transform.position.x <= -backgroundWidth)
        {
            transform.position += new Vector3(backgroundWidth * 2f, 0f, 0f);
        }

    }
    
}
