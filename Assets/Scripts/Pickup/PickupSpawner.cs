using UnityEngine;
using System.Collections.Generic;

public class PickupSpawner : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private GameObject[] pickupPrefabs;          
    [SerializeField] private List<Transform> spawnPoints;      
    [SerializeField] private int activePickups = 5;
    [SerializeField] private Transform pickupsActiveParent;
    private List<GameObject> activeObjects = new List<GameObject>();

    void Start()
    {
        for (int i = 0; i < activePickups; i++)
        {
            SpawnPickupAtRandom();
        }
    }

    void SpawnPickupAtRandom()
    {

        List<Transform> available = new List<Transform>(spawnPoints);
  
        //remove spawns in use
        foreach (GameObject obj in activeObjects)
        {
            if (obj != null)
            {
                available.RemoveAll(s => Vector3.Distance(s.position, obj.transform.position) < 0.1f);
            }
        }

        // If we have free spawn spots
        if (available.Count > 0)
        {
            int randomIndex = Random.Range(0, pickupPrefabs.Length);
            Transform chosen = available[Random.Range(0, available.Count)];
            GameObject newPickup = Instantiate(pickupPrefabs[randomIndex], chosen.position, chosen.rotation, pickupsActiveParent);
            newPickup.GetComponent<Pickup>().spawner = this; // tell it who spawned it
            activeObjects.Add(newPickup);
        }
    }

    // Called by the pickup when collected
    public void OnPickupCollected(GameObject pickup)
    {
        activeObjects.Remove(pickup);
        Destroy(pickup);

        // Spawn new one somewhere else
        SpawnPickupAtRandom();
    }
}
