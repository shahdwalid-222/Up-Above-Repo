using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HouseStatsLvL6 : MonoBehaviour
{
    public int balloons,shields;
    public bool defeatStarted = false;
    private HouseControllerLvL6 houseController;
    public TextMeshProUGUI ballonsUI,shieldUI;

    // Start is called before the first frame update
    void Start()
    {
        houseController = GetComponent<HouseControllerLvL6>();
    }

    // Update is called once per frame
    void Update()
    {
        shieldUI.text = "" + shields;
        ballonsUI.text = "" + balloons;
        if (balloons <= 0 && !defeatStarted){
            balloons = 0;
            defeatStarted = true;
            houseController.canControl = false;
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (defeatStarted)
        return;

        if (other.tag == "Fireball"){
        GameObject shield = GetComponent<HouseControllerLvL6>().shield;
            if (!shield.activeInHierarchy || !shield.GetComponent<Collider2D>().enabled){
                balloons -= 2;
                Destroy(other.gameObject);
            }
        }
        else if (other.tag == "Shield"){
            shields++;
            Destroy(other.gameObject);
        }
    }
}
