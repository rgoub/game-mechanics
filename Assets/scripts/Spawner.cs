using UnityEngine;

public class Spawner : MonoBehaviour
{
    public int enemiesLeft = 4;
    public GameObject EnemyPrefab;
    public GameObject GemPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnEnemy();
    }

    public void SpawnEnemy()
    {
        if (enemiesLeft > 0)
        {
            GameObject enemy = Instantiate(EnemyPrefab, new Vector3(Random.Range(-5f,8f), 0, 0), transform.rotation);
            enemy.GetComponent<Enemy>().spawner = this;

            enemiesLeft--;
        }
        else { 
            GameObject gem = Instantiate(GemPrefab, transform.position, transform.rotation);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
        
    }
}
