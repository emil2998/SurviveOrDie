using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolController : MonoBehaviour
{
    public static ObjectPoolController Instance;

    public Transform playerTarget;
    
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform enemyParent;
    [SerializeField] private int enemyPoolSize = 10;
    List<GameObject> enemyPooledObjects = new();
   
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletParent;
    [SerializeField] private int bulletPoolSize = 100;
    List<GameObject> bulletPooledObjects = new();
   
    [SerializeField] private int bulletCasePoolSize = 100;
    [SerializeField] private GameObject bulletCase;
    [SerializeField] private Transform bulletCaseParent;
    List<GameObject> bulletCasePooledObjects = new();
    private Vector3 spawnLocationEnemy;
    private Vector3 spawnLocationBullet;
    private Vector3 spawnLocationCase;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    private void Start()
    {
        spawnLocationEnemy = enemyParent.position;
        spawnLocationBullet = bulletParent.position;
        spawnLocationCase = bulletCaseParent.position;
        InitializeEnemyPool();
        InitializeBulletPool();
        InitializeBulletCasePool();
    }
    
    private void InitializeEnemyPool()
    {
        
        for (int i = 0; i < enemyPoolSize; i++)
        {
            Vector3 randomOffset = new(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));
            GameObject obj = Instantiate(enemyPrefab, spawnLocationEnemy += randomOffset, enemyParent.rotation);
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
            GameObject obj = Instantiate(bulletPrefab, spawnLocationBullet += Vector3.right, bulletParent.rotation);  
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

    private void InitializeBulletCasePool()
    {
        for (int i = 0; i < bulletCasePoolSize; i++)
        {
            GameObject obj = Instantiate(bulletCase, spawnLocationCase += Vector3.right, bulletCaseParent.rotation);
            obj.transform.SetParent(bulletCaseParent);
            obj.SetActive(false);
            bulletCasePooledObjects.Add(obj);
        }
    }

    public GameObject GetBulletCaseFromPool(Vector3 position, Quaternion rotation)
    {
        if (bulletCasePooledObjects.Count == 0) return null;
        GameObject obj = bulletCasePooledObjects[0];
        obj.transform.position = position;
        obj.transform.rotation = rotation;
        bulletCasePooledObjects[0].SetActive(true);
        bulletCasePooledObjects.RemoveAt(0);
        return obj;
    }

    public void ReturnBulletCaseToPool(GameObject obj)
    {
        obj.SetActive(false);
        bulletCasePooledObjects.Add(obj);

    }
}
