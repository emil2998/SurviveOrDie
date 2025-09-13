using TMPro;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Transform playerTarget;
    [SerializeField] private Transform[] spawnPoint;
    [SerializeField] private float spawnInterval = 10f;
    private float spawnTimer;
    private int waveCount=0;
    private int enemyCount=0;
    [SerializeField] private TMP_Text waveText;

    private void Start()
    {
        spawnTimer = spawnInterval;
        waveText.text = "Wave: " + waveCount.ToString() + "Enemies left: "+ enemyCount.ToString();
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
                    Vector3 randomOffset = new(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));
                    GameObject enemyObject = ObjectPoolController.Instance.GetEnemyFromPool(spawn.position+=randomOffset, spawn.rotation);
                    EnemyMovement enemyMovement = enemyObject.GetComponentInChildren<EnemyMovement>();
                    enemyMovement.playerTarget = playerTarget;
                    Enemy enemy = enemyMovement.gameObject.GetComponentInChildren<Enemy>();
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
