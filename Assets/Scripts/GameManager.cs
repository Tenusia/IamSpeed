using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject startFloor;
    [SerializeField] List<GameObject> floorsToLoad;
    [SerializeField] GameObject endFloor;
    [SerializeField] List<GameObject> enemyCars;
    [SerializeField] List<GameObject> spawnEnemyPoints;
    [SerializeField] float floorRemoveDistance = -160f;
    [SerializeField] float floorSpeed = 10f;
    [SerializeField] float floorSpeedupTime = 5f;
    // [SerializeField] float enemyMinSpawnDistance = 200f;
    [SerializeField] float enemySpeedModifier = 0.5f;
    [SerializeField] float enemySpawnTime = 5f;

    List<GameObject> currentFloors = new List<GameObject>();
    List<GameObject> currentEnemies = new List<GameObject>();

    private bool isFloorSpeedUpdating = false;
    private bool isEnemySpawning = false;
    private int indexLastFloor = 0;
    private float maxSpawnDistance = 700f;

    private int[] spawnPoints = new int[] {-3, -1, 1, 3};

    void Awake()
    {
        SetupLevel();
    }

    private void SetupLevel()
    {    
        foreach (GameObject floor in floorsToLoad)
        {
            currentFloors.Add(Instantiate(floor, new Vector3(0, 0, 0), Quaternion.identity));
            currentFloors[currentFloors.Count-1].SetActive(false);
        }

        LoadInitialFloors();
    }

    private void LoadInitialFloors()
    {
        if (startFloor != null)
        {
            Instantiate(startFloor, new Vector3(0, 0, 120), Quaternion.identity);
        }
        else
        {
            SpawnRandomFloor(0);
        }
        SpawnRandomFloor(180);
        SpawnRandomFloor(360);
        SpawnRandomFloor(540);
        SpawnRandomFloor(720);
    }

    void Update()
    {
        CheckFloors();

        if (!isFloorSpeedUpdating)
        {
            StartCoroutine(FloorUpdateSpeed());
        }

        if (!isEnemySpawning)
        {
            StartCoroutine(SpawnEnemy());
        }

        UpdateUI();
    }

    private void UpdateUI()
    {
        int currentSpeed = (int)currentFloors[indexLastFloor].GetComponent<FloorMovement>().GetCurrentFloorSpeed();
        int currentScore = (int)FindObjectOfType<PointCounter>().GetCurrentScore();

        GetComponent<UIManager>().UpdateSpeed(currentSpeed);
        GetComponent<UIManager>().UpdateScore(currentScore);
    }

    IEnumerator FloorUpdateSpeed()
    {
        isFloorSpeedUpdating = true;
        yield return new WaitForSeconds(floorSpeedupTime);
        
        foreach (GameObject floor in currentFloors)
        {
            floor.GetComponent<FloorMovement>().UpdateSpeed(floorSpeed);
        }

        isFloorSpeedUpdating = false;
    }

    // Make the speedup a counter -> IE every car you pass. Of in tijd. Dus voor iedere seconden krijg je punten, en met ieder punt ga je sneller. Spawnen autos sneller ed

    IEnumerator SpawnEnemy()
    {
        isEnemySpawning = true;
        yield return new WaitForSeconds(enemySpawnTime);
        // MAKE SPAWN TIME FASTER DEPENDING ON POINTS
        SpawnRandomEnemy();
        isEnemySpawning = false;
    }

    private void CheckFloors()
    {
        if (currentFloors == null) return;

        foreach (GameObject floor in currentFloors)
        {   
            if (floor.transform.position.z <= floorRemoveDistance)
            {
                floor.SetActive(false);
                SpawnRandomFloor(FindLastEndpoint(indexLastFloor));
            }
        }
    }

    private float FindLastEndpoint(int lastFloor)
    {
        Transform childTransform = currentFloors[indexLastFloor].transform.Find("EndArea");

        if (childTransform != null)
        {
            return childTransform.position.z;
        }

        else
        {
            return maxSpawnDistance;
        }
    }

    private void SpawnRandomFloor(float distance)
    {
        int randomIndex = UnityEngine.Random.Range(0, currentFloors.Count - 1);

        while (currentFloors[randomIndex].activeSelf)
        {
            randomIndex = UnityEngine.Random.Range(0, currentFloors.Count - 1);
            if (!currentFloors[randomIndex].activeSelf) continue;
        }

        currentFloors[randomIndex].SetActive(true);
        currentFloors[randomIndex].transform.position = new Vector3(0, 0, distance);
        indexLastFloor = randomIndex;
    }

    private void SpawnRandomEnemy()
    {
        // Speed kan nu verschillen tussen NPC -> Dus is raar als ze door elkaar heen klippen
        float enemySpeed = currentFloors[indexLastFloor].GetComponent<FloorMovement>().GetCurrentFloorSpeed();

        int randomCar = UnityEngine.Random.Range(0, enemyCars.Count - 1);
        int randomSpawnIndex = UnityEngine.Random.Range(0, spawnEnemyPoints.Count);
        
        Transform childTransform = currentFloors[indexLastFloor].transform.Find(spawnEnemyPoints[randomSpawnIndex].name);
        if (childTransform != null)
        {
            if (childTransform.position.x < 0)
            {
                currentEnemies.Add(Instantiate(enemyCars[randomCar], childTransform.position, Quaternion.Euler(0f, 180f, 0f)));
                currentEnemies[currentEnemies.Count - 1].GetComponent<EnemyMovement>().UpdateSpeed(enemySpeed*enemySpeedModifier);
            }
            else
            {
                currentEnemies.Add(Instantiate(enemyCars[randomCar], childTransform.position, Quaternion.Euler(0f, 0f, 0f)));
                currentEnemies[currentEnemies.Count - 1].GetComponent<EnemyMovement>().UpdateSpeed(enemySpeed*-enemySpeedModifier);
            }

        }
    }
}

