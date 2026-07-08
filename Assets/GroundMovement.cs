using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class GroundMovement : MonoBehaviour
{
    private Rigidbody2D rigid;
    public float speed;
    public float coordX = 18f;
    public float coordY = -4.35f;
    private SpriteRenderer spriteRenderer;
    private float groundWidth;
    private float timerIEnumerator = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer= GetComponent<SpriteRenderer>();
        groundWidth = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    // Update is called once per frame
    void Update()
    {
        rigid.linearVelocity = Vector2.left * speed;
        if(transform.position.x <= -groundWidth)
        {
            transform.position += new Vector3(groundWidth * 2f, 0f, 0f);
            Debug.Log("o fi mers ba baiatule ba");
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("resetGround"))
        {
            rigid.transform.position = new Vector2(coordX, coordY);
        }
       

    }
    private void GroundMover()
    {
        for(int i =0;i <((char)groundWidth);i++)
        {
            StartCoroutine(Moving());
        }
        





        IEnumerator Moving()
        {
            Debug.Log("cevacacat");
            yield return new WaitForSeconds(timerIEnumerator);
        }
    }
}
