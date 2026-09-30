using UnityEngine;

public class InıtialTrafficSpawner : MonoBehaviour
{   
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] private EnemyPool enemyPool;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnEnemy();
    }

    private void SpawnEnemy(){
        for(int i = 0; i < spawnPoints.Length; i++){
            GameObject enemy = enemyPool.GetPooledObject(spawnPoints[i].position,spawnPoints[i].rotation);
            EnemyMover.Register(enemy.GetComponent<Rigidbody>());
        }

    }
}
