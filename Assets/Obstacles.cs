using Unity.VisualScripting;
using UnityEngine;

public class Obstacles : MonoBehaviour
{
    public Movement movement;
    public float Speed;
    void Update()
        {
        transform.position += Vector3.left * Speed * Time.deltaTime;

        }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        movement = collision.gameObject.GetComponent<Movement>();

        if (collision.gameObject.CompareTag("Player"))// && movement.hasArmor == false)
        {
            
            movement.isDead = true;
            
        }
       /* else if (collision.gameObject.CompareTag("Player"))
        {
            movement.hasArmor = false;
            Destroy(gameObject);
            
        }*/

        

        
    }
  

}
