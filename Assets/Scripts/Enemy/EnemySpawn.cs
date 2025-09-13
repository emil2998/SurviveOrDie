using System.Collections;
using TMPro;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Transform playerTarget;
    [SerializeField] private Transform[] spawnPoint;
    [SerializeField] private float spawnDelay;
    private int waveCount=0;
    private int enemysAlive=0;
    [SerializeField] private int numberOfEnemysSpawningFirstWave=4;
    [SerializeField] private int numberOfEnemysSpawningIncrement = 4;
    private int numberOfEnemysSpawningNextWave;
    [SerializeField] private TMP_Text waveText;
    private bool waveCleared;
    private bool isCoroutineRunning;
    private void Start()
    {
        waveCleared = false;
        isCoroutineRunning = false;
       
        numberOfEnemysSpawningNextWave = numberOfEnemysSpawningFirstWave;
        waveText.text = "First wave starting in " + spawnDelay.ToString() + " seconds";
        Invoke(nameof(SpawnFirstWave), spawnDelay);
      


    }

    private void SpawnFirstWave()
    {
        SpawnWave(numberOfEnemysSpawningNextWave);
    }

    private void UpdateUI()
    {  
            waveText.text = "Wave: " + waveCount.ToString() + " Enemies left: " + enemysAlive.ToString();         
    }

    private void CalculateNumberOfEnemiesSpawningNextWave()
    {
        numberOfEnemysSpawningNextWave += numberOfEnemysSpawningIncrement;
    }

    private IEnumerator WaveSpawnDelay()
    {
        isCoroutineRunning=true;
        yield return new WaitForSeconds(spawnDelay);
        waveCleared = false;
        CalculateNumberOfEnemiesSpawningNextWave();
        SpawnWave(numberOfEnemysSpawningNextWave);
        isCoroutineRunning=false;   
    }

    private void SpawnWave(int amountOfEnemys)
    {
        for (int i = 0; i < amountOfEnemys; i++)
        {
            int randomSpawnIndex = Random.Range(0, spawnPoint.Length);
            Debug.Log(spawnPoint.Length);
            Vector3 randomPositionOffset = new(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));
            Debug.Log(spawnPoint[randomSpawnIndex].position);
            GameObject enemyObject = ObjectPoolController.Instance.GetEnemyFromPool(spawnPoint[randomSpawnIndex].position += randomPositionOffset , spawnPoint[randomSpawnIndex].rotation);
            EnemyMovement enemyMovement = enemyObject.GetComponent<EnemyMovement>();
            enemyMovement.playerTarget = playerTarget;
            Enemy enemy = enemyMovement.gameObject.GetComponent<Enemy>();
            enemy.spawnerTarget = this;
            enemysAlive++;
        }
        waveCount++;
        UpdateUI();
    }
    private void Update()
    {
      if (waveCleared && !isCoroutineRunning)
        {
            StartCoroutine(WaveSpawnDelay());
        }
        
    }
    private void FixedUpdate()
    {
        if (waveCleared)
        {
            waveText.text = "Wave " + waveCount.ToString() + " cleared! Prepare for the next wave in " + spawnDelay.ToString() + " seconds.";
        }
    }

    public void EnemyKilled()
    {
        enemysAlive--;
        if (enemysAlive <= 0)
        {
            waveCleared = true;
            enemysAlive = 0;
        }
        UpdateUI();
    }
}
