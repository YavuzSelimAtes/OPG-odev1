using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnArena : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] GameObject meteorPrefab;
    [SerializeField] GameObject gunnerPrefab;
    [SerializeField] float height = 2f; 
    [SerializeField] Vector2 enemySpawnTime = new Vector2(1f, 2f); 
    [SerializeField] Vector2 meteorSpawnTime = new Vector2(5f, 10f);
    [SerializeField] Vector2 gunnerSpawnTime = new Vector2(10f, 20f);

    [SerializeField] Transform player;
    void Start()
    {
        StartCoroutine(SpawnRoutine(enemyPrefab, enemySpawnTime.x, enemySpawnTime.y));
        StartCoroutine(SpawnRoutine(meteorPrefab, meteorSpawnTime.x, meteorSpawnTime.y));
        StartCoroutine(SpawnGunnerRoutine());
    }

    IEnumerator SpawnRoutine(GameObject prefab, float minTime, float maxTime)
    {
        while (true) 
        {
            float waitTime = Random.Range(minTime, maxTime);
            yield return new WaitForSeconds(waitTime);

            float randomY = Random.Range(-height / 2, height / 2);
            Vector2 spawnPosition = new Vector2(transform.position.x, randomY);

            Instantiate(prefab, spawnPosition, Quaternion.identity);
        }
    }

    IEnumerator SpawnGunnerRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(gunnerSpawnTime.x, gunnerSpawnTime.y);
            yield return new WaitForSeconds(waitTime);

            Vector2 spawnPosition = new Vector2(transform.position.x, 0f);
            GameObject currentGunner = Instantiate(gunnerPrefab, spawnPosition, Quaternion.identity);

            Gunner gunnerScript = currentGunner.GetComponent<Gunner>();
            if (gunnerScript != null)
            {
                gunnerScript.player = player;
            }

            yield return new WaitUntil(() => currentGunner == null);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector2(0.2f, height));
    }
}
