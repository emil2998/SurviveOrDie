using TMPro;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Transform playerTarget;
    [SerializeField] private EnemyMovement enemyPrefab;
    [SerializeField] private Transform[] spawnPoint;
    [SerializeField] private float spawnInterval = 10f;
    private float spawnTimer;
    private int waveCount=0;
    private int enemyCount=0;
    [SerializeField] private TMP_Text waveText;

    private void Start()
    {
        spawnTimer = spawnInterval;
        waveText.text = "Wave: " + waveCount.ToString();
    }
    private void Update()
    {
        if (spawnTimer > 0)
        {
            spawnTimer -= Time.deltaTime;
        }
       
        if (spawnTimer <= 0)
        {
            
            if(enemyCount<= 0)
            {
                
                foreach (Transform spawn in spawnPoint)
                {
                    //EnemyMovement enemyMovement = Instantiate(enemyPrefab, spawn.position, spawn.rotation);
                    GameObject enemyObject = ObjectPoolController.Instance.GetEnemyFromPool(spawn.position, spawn.rotation);
                    EnemyMovement enemyMovement = enemyObject.GetComponent<EnemyMovement>();
                    enemyMovement.playerTarget = playerTarget;
                    Enemy enemy = enemyMovement.gameObject.GetComponent<Enemy>();
                    enemy.spawnerTarget = this;
                    enemyCount++;
                }
                waveCount++;
                waveText.text = "Wave: " + waveCount.ToString();
                
            }
            spawnTimer = spawnInterval;
        }
    }

    public void EnemyKilled()
    {
        enemyCount--;
    }
}
