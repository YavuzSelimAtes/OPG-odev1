using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlanetManager : MonoBehaviour
{
    [SerializeField] GameObject planet_1;
    [SerializeField] GameObject planet_2;
    [SerializeField] float speed_1 = 0.03f;
    [SerializeField] float speed_2 = 0.04f;

    float minSpawnStart = 0f;
    float maxSpawnStart = 3.5f;
    float spawnY_1 = -0.3f;
    float spawnY_2 = 0.7f;
    float minSpawnX = 5f;
    float maxSpawnX = 7f;
    float destroyX = -3.5f;
    float minSpawnRange = 2f;
    float maxSpawnRange = 5f;

    GameObject currentPlanet_1;
    GameObject currentPlanet_2;
    void Start()
    {
        float randomX = Random.Range(minSpawnStart, maxSpawnStart);
        Vector2 spawnPosition1 = new Vector2(randomX, spawnY_1);
        currentPlanet_1 = Instantiate(planet_1, spawnPosition1, Quaternion.identity);
        randomX = Random.Range(minSpawnStart, maxSpawnStart);
        Vector2 spawnPosition2 = new Vector2(randomX, spawnY_2);
        currentPlanet_2 = Instantiate(planet_2, spawnPosition2, Quaternion.identity);
    }

    void SpawnPlanet_1()
    {
        
        float randomX = Random.Range(minSpawnX, maxSpawnX);
        Vector2 spawnPosition1 = new Vector2(randomX, spawnY_1);
        
        currentPlanet_1 = Instantiate(planet_1, spawnPosition1, Quaternion.identity);
    }

    void SpawnPlanet_2()
    {
        float randomX = Random.Range(minSpawnX, maxSpawnX);
        Vector2 spawnPosition2 = new Vector2(randomX, spawnY_2);

        currentPlanet_2 = Instantiate(planet_2, spawnPosition2, Quaternion.identity);
    }

    void Update()
    {
        if (currentPlanet_1)
        {
            if(currentPlanet_1.transform.position.x <= destroyX)
            {
                currentPlanet_1.transform.position = Vector2.zero;
                Destroy(currentPlanet_1);

                float randomSpawn = Random.Range(minSpawnRange, maxSpawnRange);
                Invoke("SpawnPlanet_1", randomSpawn);
            }
            else
                currentPlanet_1.transform.Translate(Vector2.left * speed_1 * Time.deltaTime);
        }
        if (currentPlanet_2)
        {
            if(currentPlanet_2.transform.position.x <= destroyX)
            {
                currentPlanet_2.transform.position = Vector2.zero;
                Destroy(currentPlanet_2);

                float randomSpawn = Random.Range(minSpawnRange, maxSpawnRange);
                Invoke("SpawnPlanet_2", randomSpawn);
            }
            else
                currentPlanet_2.transform.Translate(Vector2.left * speed_2 * Time.deltaTime);
        }
    }
}
