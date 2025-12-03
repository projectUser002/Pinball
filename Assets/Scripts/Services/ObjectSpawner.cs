using UnityEngine;
using System.Collections.Generic;

public class ObjectSpawner : MonoBehaviour
{
    [System.Serializable]
    public class SpawnPoint
    {
        public Transform point;
        public GameObject spawnedObject;
    }
    
    [Header("Spawn Settings")]
    [SerializeField] private List<SpawnPoint> spawnPoints = new List<SpawnPoint>();
    [SerializeField] private float spawnInterval = 2f;
    
    [Header("Pool Settings")]
    [SerializeField] private GameObject objectPrefab;
    [SerializeField] private int poolSize = 10;
    
    private Queue<GameObject> objectPool = new Queue<GameObject>();
    private float timer;
    
    private void Start()
    {
        InitializePool();
        timer = spawnInterval;
    }
    
    private void Update()
    {
        timer -= Time.deltaTime;
        
        if (timer <= 0f)
        {
            TrySpawnObject();
            timer = spawnInterval;
        }
    }
    
    private void InitializePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(objectPrefab);
            obj.SetActive(false);
            objectPool.Enqueue(obj);
        }
    }
    
    private void TrySpawnObject()
    {
        List<SpawnPoint> availablePoints = new List<SpawnPoint>();
        
        foreach (SpawnPoint point in spawnPoints)
        {
            if (point.spawnedObject == null)
            {
                availablePoints.Add(point);
            }
        }
        
        if (availablePoints.Count == 0 || objectPool.Count == 0)
        {
            return;
        }
        
        int randomIndex = Random.Range(0, availablePoints.Count);
        SpawnPoint selectedPoint = availablePoints[randomIndex];
        
        SpawnAtPoint(selectedPoint);
    }
    
    private void SpawnAtPoint(SpawnPoint spawnPoint)
    {
        if (objectPool.Count == 0) return;
        
        GameObject obj = objectPool.Dequeue();
        obj.transform.position = spawnPoint.point.position;
        obj.transform.rotation = spawnPoint.point.rotation;
        obj.SetActive(true);
        
        spawnPoint.spawnedObject = obj;
        
        PooledObject pooledObj = obj.GetComponent<PooledObject>();
        if (pooledObj == null)
        {
            pooledObj = obj.AddComponent<PooledObject>();
        }
        
        pooledObj.Initialize(this, spawnPoint);
    }
    
    public void ReturnToPool(GameObject obj, SpawnPoint spawnPoint)
    {
        foreach (SpawnPoint point in spawnPoints)
        {
            if (point.spawnedObject == obj)
            {
                point.spawnedObject = null;
                break;
            }
        }
        
        obj.SetActive(false);
        objectPool.Enqueue(obj);
    }
    
    public void AddSpawnPoint(Transform newPoint)
    {
        SpawnPoint spawnPoint = new SpawnPoint
        {
            point = newPoint,
            spawnedObject = null
        };
        
        spawnPoints.Add(spawnPoint);
    }
    
    public void RemoveSpawnPoint(Transform pointToRemove)
    {
        for (int i = spawnPoints.Count - 1; i >= 0; i--)
        {
            if (spawnPoints[i].point == pointToRemove)
            {
                if (spawnPoints[i].spawnedObject != null)
                {
                    ReturnToPool(spawnPoints[i].spawnedObject, spawnPoints[i]);
                }
                spawnPoints.RemoveAt(i);
            }
        }
    }
    
    public void ClearAllSpawnedObjects()
    {
        foreach (SpawnPoint point in spawnPoints)
        {
            if (point.spawnedObject != null)
            {
                ReturnToPool(point.spawnedObject, point);
            }
        }
    }
}

public class PooledObject : MonoBehaviour
{
    private ObjectSpawner spawner;
    private ObjectSpawner.SpawnPoint spawnPoint;
    
    public void Initialize(ObjectSpawner spawner, ObjectSpawner.SpawnPoint spawnPoint)
    {
        this.spawner = spawner;
        this.spawnPoint = spawnPoint;
    }
    
    private void OnDisable()
    {
        if (spawner != null && spawnPoint != null)
        {
            spawner.ReturnToPool(gameObject, spawnPoint);
        }
    }
}