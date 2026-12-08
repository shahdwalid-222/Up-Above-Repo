using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.SceneManagement;
public class PuzzleBoard : MonoBehaviour
{

    public PuzzlePieceUI[] pieces;            
    public string nextSceneName = "Level 6";  
    public float loadDelay = 1.5f;            

    public float xRange = 700f;
    public float yRange = 300f;
    public float minDistance = 250f;          

    private bool scrambled = false;
    private int lockedCount = 0;

    void Awake()
    {
        foreach (PuzzlePieceUI p in pieces)
        {
            if (p != null) p.Init(this);
        }
    }


    void OnEnable()
    {
        if (!scrambled)
        {
            scrambled = true;
            Scramble();
        }
    }

  void Scramble()
    {
        foreach (PuzzlePieceUI p in pieces)
        {
            if (p == null) continue;
            p.Init(this);

            Vector2 pos;
            int tries = 0;
            do
            {
                pos = new Vector2(Random.Range(-xRange, xRange), Random.Range(-yRange, yRange));
                tries++;
            }
            while (Vector2.Distance(pos, p.targetPos) < minDistance && tries < 50);

            p.GetComponent<RectTransform>().anchoredPosition = pos;
        }
    }


    public void PieceLocked()
    {
        lockedCount++;
        if (lockedCount >= pieces.Length)
        {
            Invoke("LoadNext", loadDelay);
        }
    }

    public int nextScene = 14;     // Level 5 to 6 cutscene in Build Settings (then Level6)
    public int completedScene = 4; // Level Completed screen

    void LoadNext()
    {
        // puzzle solved: Level 5 is complete
        NavigationControllerL1.nextLevel = nextScene;
        SceneManager.LoadScene(completedScene);
    }

    void Start()
    {
        
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
