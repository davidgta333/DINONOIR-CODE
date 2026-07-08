using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
public class quitButton : MonoBehaviour
{
   

   /* [TextArea(3, 10)]
    private GameObject[] remains;
    private float width;
    public TMP_Text dialogueText;
    private LevelSwitcher levelSwitcher;
    public float dialogueTimer = 0.1f;
    public string[] lines;*/
   //DE CE DA ASTA EROARE AICI DA NU SUS [TextArea(3, 10)] 
    void Start()
    {

      //  levelSwitcher = FindFirstObjectByType<LevelSwitcher>();
//width = GetComponent<SpriteRenderer>().bounds.size.x;
       // CeNuStiu();
       
    }

    // Update is called once per frame
    void Update()
    {

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Application.Quit();
            Debug.Log("ai dat quit :(");
        }
        
    }
  /*  void CeNuStiu()
    {
        //asta cu destroy remains
        remains = GameObject.FindGameObjectsWithTag("Obstacle");
        for(int i =0;i < remains.Length;i++)
        {
            remains[i].gameObject.SetActive(false);
            Destroy(remains[i]);
        }
        //

        //asta cu sprite length
        if(transform.position.x <= -width)
        {
            transform.position = new Vector3(width * 2f, 0f, 0f);
            print("ce cacat");
        }
        //

        //asta cu dialogu
        IEnumerator Dialogue()
        {
            dialogueText.text = "";
            string currentLine = lines[levelSwitcher.currentDialogue];
            for(int i =0; i <lines.Length;i++)
            {
                dialogueText.text += lines[i];
                yield return new WaitForSeconds(dialogueTimer);
            }
        }
        print("man inca mai am multe de invatat");
        Debug.Log("de ce exista debug log daca deja era print idk");
        StartCoroutine(Dialogue());
    }
    private Key[] cod =
        {
        Key.Space,
            Key.S,
            Key.A
        };

        

    
    */
   }


