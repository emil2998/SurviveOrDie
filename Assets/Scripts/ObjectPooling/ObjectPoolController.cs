using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolController : MonoBehaviour
{
    public static ObjectPoolController Instance;

    public Transform playerTarget;

    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform enemyParent;
    [SerializeField] private int enemyPoolSize = 10;
    List<GameObject> enemyPooledObjects = new();

    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletParent;
    [SerializeField] private int bulletPoolSize = 10;
    List<GameObject> bulletPooledObjects = new();
   
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    private void Start()
    {
        InitializeEnemyPool();
        InitializeBulletPool();
    }

    private void InitializeEnemyPool()
    {
        for (int i = 0; i < enemyPoolSize; i++)
        {
            GameObject obj = Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
            obj.transform.SetParent(enemyParent);          
            obj.SetActive(false);
            enemyPooledObjects.Add(obj);
        }
    }
    public GameObject GetEnemyFromPool(Vector3 position, Quaternion rotation)
    {
        if (enemyPooledObjects.Count == 0) return null;
        GameObject obj = enemyPooledObjects[0];
        obj.transform.position = position;
        obj.transform.rotation = rotation;
        enemyPooledObjects[0].SetActive(true);
        enemyPooledObjects.RemoveAt(0);
        return obj;
    }

    public void ReturnEnemyToPool(GameObject obj)
    {
        obj.SetActive(false);
        enemyPooledObjects.Add(obj);
    }

    private void InitializeBulletPool()
    {
        for (int i = 0; i < bulletPoolSize; i++)
        {
            GameObject obj = Instantiate(bulletPrefab, spawnPoint.position, spawnPoint.rotation);  
            obj.transform.SetParent(bulletParent);
            obj.SetActive(false);
            bulletPooledObjects.Add(obj);
       
        }
    }

    public GameObject GetBulletFromPool(Vector3 position , Quaternion rotation)
    {
        if (bulletPooledObjects.Count == 0) return null;
        GameObject obj = bulletPooledObjects[0];
        obj.transform.position = position;
        obj.transform.rotation = rotation;
        bulletPooledObjects[0].SetActive(true);
        bulletPooledObjects.RemoveAt(0);   
        return obj;
    }

    public void ReturnBulletToPool(GameObject obj)
    {
        obj.SetActive(false);
        bulletPooledObjects.Add(obj);
       
    }    
}
