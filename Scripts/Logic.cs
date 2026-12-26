using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Logic : MonoBehaviour
{
    public bool wasAWolfCaught = false; 
    int wolfsInScene = 0;
    private int caughtSheep = 0;
    private int shotWolfs;
    public int shotSheep = 0;
    public bool didTheWolfAttack = false;
    int currentScene;
    GameObject sheepPrefab;
    GameObject wolfPrefab;
    public List<Transform> spawnPoints; // list of spawn points
    public int sheepCount = 0; // number of sheep to spawn
    public int wolfCount = 0;



    private void Awake()
    {
        spawnPoints = new List<Transform>();
        GameObject[] spawnPointObjects = GameObject.FindGameObjectsWithTag("SpawnPoint");
        if (spawnPointObjects != null)
        {
            foreach (GameObject obj in spawnPointObjects)
            {
                spawnPoints.Add(obj.transform);
            }
        }
     sheepPrefab = Resources.Load<GameObject>("Sheep"); 
     wolfPrefab = Resources.Load<GameObject>("Wolf"); 
      currentScene = SceneManager.GetActiveScene().buildIndex;
        SetLevelSettings();
        SpawnEntities(); 
    }

    private void SetLevelSettings()
    {
        switch (currentScene)
        {
            case 1:
                sheepCount = 2; 
                wolfCount = 1;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                break;
            case 3:
                sheepCount = 3;
                wolfCount = 1;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                break;
            case 5:
                sheepCount = 3;
                wolfCount = 2;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                break;
            case 7:
                sheepCount = 3;
                wolfCount = 3;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                break;
            case 9:
                sheepCount = 3;
                wolfCount = 4;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                break;
            case 11:
                sheepCount = 1;
                wolfCount = 5;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                break;

            default:
                sheepCount = 0;
                wolfCount = 0;
              
               Cursor.lockState = CursorLockMode.None;
               Cursor.visible = true;
                

                break; 
        }
    }
    private void Update()
    {

        if (didTheWolfAttack || shotSheep > 0 || wasAWolfCaught)
            LoseLevel(); 
    }

    private void WinLevel()
    {
        currentScene = SceneManager.GetActiveScene().buildIndex; 
      SceneManager.LoadScene(currentScene + 1);

    }

    public void IncrementCaughtSheep()
    {
        caughtSheep++;
        CheckWinCondition();
    }

    public void IncrementShotWolfs()
    {
        shotWolfs++;
        CheckWinCondition();
    }

    private void CheckWinCondition()
    {
        if (caughtSheep == sheepCount && shotWolfs == wolfCount)
        {
            Invoke(nameof(WinLevel), 3.5f);
        }
    }

    private void LoseLevel ()
    {
        SceneManager.LoadScene(13);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void SpawnEntities()
    {
        SpawnSheep();
        SpawnWolves();
    }

    private void SpawnSheep()
    {

        for (int i = 0; i < sheepCount; i++)
        {
            int randomY = Random.Range(0, 360);
            Vector3 randomRotation = new Vector3(0, randomY, 0);
            Transform spawnPoint = GetRandomSpawnPoint();
            if (spawnPoint != null)
            {
                Instantiate(sheepPrefab, spawnPoint.position, Quaternion.Euler(randomRotation));
            }
        }
    }

    private void SpawnWolves()
    {
        for (int i = 0; i < wolfCount; i++)
        {
            int randomY = Random.Range(0, 360);
            Vector3 randomRotation = new Vector3(0, randomY, 0);
            Transform spawnPoint = GetRandomSpawnPoint();
            if (spawnPoint != null)
            {
                Instantiate(wolfPrefab, spawnPoint.position, Quaternion.Euler(randomRotation));
            }
        }
    }

    private Transform GetRandomSpawnPoint()
    {
        if (spawnPoints.Count == 0) return null;

        int randomIndex = Random.Range(0, spawnPoints.Count);
        Transform point = spawnPoints[randomIndex];
        spawnPoints.RemoveAt(randomIndex); // prevents using the same point twice
        return point;
    }
}
