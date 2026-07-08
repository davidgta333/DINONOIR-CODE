using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    public float jumpForce = 5f;
   public Rigidbody2D rigid;
    public bool isGrounded = false;
    BoxCollider2D box;
    public bool isDead = false;
    public float points;
    public LevelSwitcher levelSwitcher;
    public bool didWinningEnemySpawn = false;
    public Animator animator;
  //  public bool hasArmor;
  //  public bool hasUnlockedArmor;
   // public GameObject Armor;
    public bool hasUnlockedLaser = false;
    public bool hasPropellerHat = false;
    public float propellerForce;
    public bool isJotaro = false;
    public GameObject jotaroHat;
    public GameObject jotaroFists;
    public SpriteRenderer SpriteRenderer;
    public bool iddqd = false;
    public GameObject gun;
    
    void Start()
    {
        Debug.Log("schimba la LevelSwitcher unlockedLevels la 0");
        levelSwitcher = FindFirstObjectByType<LevelSwitcher>();
       rigid = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        SpriteRenderer = GetComponent<SpriteRenderer>();
       
    }

    // Update is called once per frame
    void Update()
    {
      if(levelSwitcher.currentLevel ==5)
        {
            gun.SetActive(true);
        }
        else
        {
            gun.SetActive(false);
        }
        //codes

        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            isJotaro = true;
        }
        if(iddqd)
        {
            SpriteRenderer.material.color = Color.yellow;
        }
        else
        {
            SpriteRenderer.material.color = Color.white;
        }


       /* if (hasArmor)
        {
            Armor.SetActive(true);
        }
        else
        {
            Armor.SetActive(false);
        }*/

        if (!isDead && levelSwitcher.currentLevel != 0)
        {
            points += Time.deltaTime * 30;
            

        }
        
        
       if(Keyboard.current.upArrowKey.wasPressedThisFrame && isGrounded && !isDead && !hasPropellerHat)
        {
            rigid.AddForce(Vector2.up *jumpForce);
            isGrounded = false;
            
        }
       else if(Keyboard.current.upArrowKey.isPressed && isGrounded && !isDead)
        {
            rigid.AddForce(Vector2.up * propellerForce);

            
            rigid.gravityScale = 4f;
        }
       if(isGrounded)
        {
            rigid.gravityScale = 2f;
        }

        if (Keyboard.current.downArrowKey.isPressed && isGrounded && !isDead)
        {
           
            box.size = new Vector2(1.403502f, 1.186201f);
            box.offset = new Vector2(0.2017508f, -0.7261306f);
            animator.SetBool("isDucking", true);
        }
        else
        {
            box.size = new Vector2(1.403502f, 1.819231f);
            box.offset = new Vector2(0.2017508f, -0.4096156f);
            animator.SetBool("isDucking", false);
        }

       
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") && !iddqd)
        {
            isGrounded = true;
        }
        Debug.Log("ai intrat in" + collision.gameObject);
    }
   public void UnleashStarPlatinum()
    {
        jotaroHat.SetActive(true);
        jotaroFists.SetActive(true);
    }
    public void IDDQD()
    {
        // fa-l galben ba prostule idiot ce esti nu uita sa-l faci galben; SpriteRenderer
        SpriteRenderer.material.color = Color.yellow;
    }
   private void HasCheats()
    {
        if (iddqd || isJotaro)
        {
            print("the more you know");
        }
    }
    
   
}
