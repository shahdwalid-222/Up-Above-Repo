using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManagerLvL6 : MonoBehaviour
{
    public HouseControllerLvL6 house;
    public AircraftController aircraft;
    public CameraFollowLvL6 cameraFollow;
    public HouseStatsLvL6 houseStats;
    public AircraftStats aircraftStats;

    public GameObject combatShields, aircraftHealthUI,russellLetter,dialoguePanel;

    public bool bossStarted, combatStarted,levelCompleted;  

    public GameObject CurrentCheckpoint,checkpoint1, checkpoint2;

    public static int checkpointNumber, savedShields;

    public Transform takeoffPoint;
    public float takeoffDuration = 5f;
    private bool isTakingOff;

    public AudioSource bgMusic;
    public AudioClip explorationMusic;
    public AudioClip bossMusic;
    
    // Start is called before the first frame update
    void Start()
    {
        if (checkpointNumber > 0){
            RespawnPlayer();
        }
        else{
            StartTakeoff();
        }

        bgMusic.clip = explorationMusic;
        bgMusic.Play();
    }

    // Update is called once per frame
    void Update()
    {
        // Press P to skip Russell's letter (same as Level 1's dialogue skip)
        if (isTalking && Input.GetKeyDown(KeyCode.P)){
            ContinueGame();
        }

        if (levelCompleted){return;}
        if (isTakingOff){Takeoff();return;}

        if(houseStats.balloons <=0){
            Defeat();
            return;
        }

        if (aircraftStats != null && aircraftStats.health <= 0){
            Victory();
            return;
        }


        if (bossStarted && !combatStarted && !aircraft.canApproach){StartFight();}

        if (combatStarted && aircraftStats.health == 2 && checkpointNumber == 1){
            CurrentCheckpoint = checkpoint2;
            checkpointNumber = 2;
            savedShields = houseStats.shields;
            }
    }

    void StartTakeoff(){
        isTakingOff = true;
        house.canControl = false;
    }

    void Takeoff(){
        Rigidbody2D rb = house.GetComponent<Rigidbody2D>();

        rb.velocity = new Vector2(0, 2f);

        if (house.transform.position.y >= takeoffPoint.position.y){
            house.transform.position = takeoffPoint.position;
            rb.velocity = Vector2.zero;

            isTakingOff = false;
            russellLetter.GetComponent<RusselLetter>().DropLetter();  
            }
    }

    public void BossEntrance(){
        bossStarted = true;
        aircraft.StartApproach();
        checkpointNumber = 1;
        savedShields = houseStats.shields;
    }


    void StartFight(){
        combatStarted = true;
        house.combatMode = true;

        cameraFollow.followAircraft = true;

        aircraftHealthUI.SetActive(true);
        combatShields.SetActive(true);

        aircraft.StartCombat();
        bgMusic.clip = bossMusic;
        bgMusic.Play();
    }

    void StopGameplay(){
        levelCompleted = true;

        house.canControl = false;
        house.combatMode = false;

        house.GetComponent<Rigidbody2D>().velocity = Vector2.zero;

        aircraft.StopCombat();

        cameraFollow.followAircraft = false;
    }

    void Victory(){
        StopGameplay();
        checkpointNumber = 0;
        savedShields = 0;
        Debug.Log("Victory");
        Invoke("ShowLevelCompleted", 2f);
    }

    public int nextScene = 15;      // last level: Next plays the Final Cutscene (then the End Screen)
    public int completedScene = 4; // Level Completed screen

    void ShowLevelCompleted(){
        NavigationControllerL1.nextLevel = nextScene;
        SceneManager.LoadScene(completedScene);
    }

    void Defeat(){
        StopGameplay();
        Debug.Log("Defeat");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        // SceneManager.LoadScene("GameOver");
    }

    public void RespawnPlayer(){
        if (checkpointNumber == 1){
            CurrentCheckpoint = checkpoint1;
            aircraftStats.health = 5;
            }
        else{
            CurrentCheckpoint = checkpoint2;
            aircraftStats.health = 2;
            }

        house.transform.position = CurrentCheckpoint.transform.position;

        aircraft.transform.position = new Vector3(house.transform.position.x + aircraft.distance,house.transform.position.y,0);

        houseStats.balloons = 10;
        houseStats.shields = savedShields;

        bossStarted = true;
        combatStarted = true;
    
        house.canControl = true;
        house.combatMode = true;

        cameraFollow.followAircraft = true;

        aircraftHealthUI.SetActive(true);
        combatShields.SetActive(true);

        aircraft.canTrack = true;
        aircraft.UpdateDifficulty();
        aircraft.StartCombat();
    }

    public void LetterCollected()
    {
        house.canControl = false;
        dialoguePanel.SetActive(true);
        isTalking = true;
    }

    public bool isTalking = false;

public void ContinueGame()
{
    dialoguePanel.SetActive(false);
    house.canControl = true;
    isTalking = false;
}
}

