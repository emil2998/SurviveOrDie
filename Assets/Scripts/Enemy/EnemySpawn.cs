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
    [SerializeField] private int numberOfEnemysSpawningIncrement = 1;
    private int numberOfEnemysSpawningNextWave;
    [SerializeField] private TMP_Text waveText;
    private bool waveCleared;
    private void Start()
    {
        waveCleared = false;
       
        numberOfEnemysSpawningNextWave = numberOfEnemysSpawningFirstWave;
        waveText.text = "FIRST WAVE STARTING IN " + spawnDelay.ToString() + " SECONDS";
        Invoke(nameof(SpawnFirstWave), spawnDelay);
    }

    public int GetCurrentWaveNumber()
    {
        return waveCount;
    }

    private void SpawnFirstWave()
    {
        SpawnWave(numberOfEnemysSpawningNextWave);
    }

    private void UpdateUI()
    {  
            waveText.text = "WAVE: " + waveCount.ToString() + " ENEMIES LEFT: " + enemysAlive.ToString();         
    }

    private void CalculateNumberOfEnemiesSpawningNextWave()
    {
        numberOfEnemysSpawningNextWave += numberOfEnemysSpawningIncrement;
    }

    private IEnumerator WaveSpawnDelay()
    {
       
        yield return new WaitForSeconds(spawnDelay);
        CalculateNumberOfEnemiesSpawningNextWave();
        SpawnWave(numberOfEnemysSpawningNextWave); 
    }

    private void SpawnWave(int amountOfEnemys)
    {
        for (int i = 0; i < amountOfEnemys; i++)
        {
            int randomSpawnIndex = Random.Range(0, spawnPoint.Length);
            
            Vector3 randomPositionOffset = new(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));
 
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
      if (waveCleared)
        {
            waveCleared = false;
            StartCoroutine(WaveSpawnDelay());
        }
        
    }
    private void FixedUpdate()
    {
        if (waveCleared)
        {
            waveText.text = "WAVE " + waveCount.ToString() + " CLEARED! PREPARE FOR THE NEXT WAVE IN " + spawnDelay.ToString() + " SECONDS.";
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
