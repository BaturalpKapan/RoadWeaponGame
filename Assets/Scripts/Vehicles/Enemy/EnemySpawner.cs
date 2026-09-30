using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] float spawnRate = 2f;
    [SerializeField] private EnemyPool enemyPool;
    private int lastRandomIndex;

    private float spawnTimer = 0f;
    void Start()
    {
        spawnTimer = spawnRate;
        lastRandomIndex = -1;
    }

    // Update is called once per frame
    void Update()
    {
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnEnemy();
            spawnTimer = spawnRate;
        }

    }
    private void SpawnEnemy(){
        int randomIndex;
        do{
            randomIndex = Random.Range(0, spawnPoints.Length);
        }while(lastRandomIndex == randomIndex);

        
        GameObject enemy = enemyPool.GetPooledObject(spawnPoints[randomIndex].position,spawnPoints[randomIndex].rotation);
        EnemyMover.Register(enemy.GetComponent<Rigidbody>());
        lastRandomIndex = randomIndex;
    }
    private void OnDrawGizmosSelected()
    {
        if (spawnPoints == null)
            return;

        Gizmos.color = Color.red;

        foreach (Transform spawnPoint in spawnPoints)
        {
            if (spawnPoint != null)
            {
                Gizmos.DrawSphere(spawnPoint.position, 0.25f);
            }
        }
    }
}
