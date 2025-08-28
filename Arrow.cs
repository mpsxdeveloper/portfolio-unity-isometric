using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Arrow : MonoBehaviour
{

    public GameObject panel;
    public GameObject quitButton;
    public TextMeshProUGUI panelText;
    public ScrollRect viewport;
    public bool direction;
    public int textIndex;
    private float maxTime = 0.15f;
    private float increaseTime = 0.8f;
    private float currentTime = 0f;
    private float speed = 0.3f;
    private string[] infoList0 = new string[] {"Informações Pessoais", "", "", "", "", ""};
    private string[] infoList1 = new string[] {
        "Cursos", "", "", "", "", "", "", "", "", "", ""
    };
    private string[] infoList2 = new string[] {
        "Formação", "", "", "", "", ""
    };
    private string[] infoList3 = new string[] { "Estudos/Interesses", "", "", "", "", "", "", "", "", "", "" };

    // Start is called before the first frame update
    void Start()
    {        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(currentTime < maxTime) {
            currentTime += increaseTime * Time.deltaTime;
        }
        else {
            currentTime = 0f;
            direction = !direction;
        }
        Vector3 move = new Vector3(0f, speed * Time.deltaTime, 0f);
        if(direction) {
            transform.position += move;
        }
        else {
            transform.position -= move;
        }        
    }

    void OnTriggerEnter2D(Collider2D other) {        
        if(other.name == "Player") {
            panelText.text = "";
            panel.SetActive(true);
            panelText.text += "\n\n\n";
            string[] lista = null;
            switch(textIndex) {
                case 0:
                    lista = infoList0;
                break;
                case 1:
                    lista = infoList1;
                break;
                case 2:
                    lista = infoList2;
                break;
                case 3:
                    lista = infoList3;
                break;
            }
            for(int i = 0; i < lista.Length; i++) {
                if(i == 0) {
                    panelText.text += "\t" + lista[i] + "\n\n";
                }
                else {
                    panelText.text += lista[i] + "\n\n";
                }                
            }            
        }

    }

    void OnTriggerExit2D(Collider2D other) {
        if(gameObject != null) {
            Destroy(gameObject);
        }
        panel.SetActive(false);
        int i = GameObject.FindGameObjectsWithTag("Arrows").Length;
        if(i == 1) {
            quitButton.SetActive(true);
            panelText.text = "";
            panelText.text = "";            
            panel.SetActive(true);            
        }
    }

}