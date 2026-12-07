using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HouseStats : MonoBehaviour
{
    public int balloons,shields;
    public TextMeshProUGUI ballonsUI,shieldUI;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        shieldUI.text = "" + shields;
        ballonsUI.text = "" + balloons;
        if (balloons <= 0){
            Destroy(gameObject);
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Fireball"){
            if (GetComponent<HouseController>().shield.activeInHierarchy == false){
                balloons--;
                Destroy(other.gameObject);
            }
        }
        else if (other.tag == "Shield"){
            shields++;
            Destroy(other.gameObject);
        }
    }
}
