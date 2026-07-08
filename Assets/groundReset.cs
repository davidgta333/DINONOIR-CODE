using UnityEngine;

public class groundReset : MonoBehaviour
{
    private Rigidbody2D rigid;
    public float coordX;
    public float coordY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
   public void OnEnterCollision2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            rigid.transform.position = new Vector2(coordX, coordY);
        }
    }

}
