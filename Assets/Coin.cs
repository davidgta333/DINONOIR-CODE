using UnityEngine;

public class Coin : MonoBehaviour
{
 
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
           
        /*    coinManager = FindFirstObjectByType<CoinManager>();
            coinManager.coins++;
            Destroy(gameObject);
            Debug.Log("a intrat");
       */ }
    }
}
