using UnityEngine;
using UnityEngine.InputSystem;
public class CoinMovement : MonoBehaviour
{
    public float speed;
  void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;
    }
}
