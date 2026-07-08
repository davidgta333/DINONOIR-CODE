using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public TMP_Text coinText;
    public int coins;
    public Movement Movement;
    public LevelSwitcher LevelSwitcher;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LevelSwitcher = FindFirstObjectByType<LevelSwitcher>();
        Movement = FindFirstObjectByType<Movement>();
       
    }

    // Update is called once per frame
    void Update()
    {
        coinText.text = "Points: " + Mathf.FloorToInt(Movement.points). ToString();
        if(LevelSwitcher.isHub == true)
        {
            coinText.enabled = false;
           
        }
        if(LevelSwitcher.isHub == false)
        {
            coinText.enabled = true;
           
        }


    }
}
