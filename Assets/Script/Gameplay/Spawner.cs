using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public Animal[] animals = new Animal[]
    {
        new Animal{ animalType = AnimalType.Dog, speed = 300},
        new Animal{ animalType = AnimalType.Cow, speed = 150},
        new Animal{ animalType = AnimalType.Deer, speed = 250},
        new Animal{ animalType = AnimalType.Horse, speed = 300}
        
    };
    public float spawnRangeX = 8f;
    public float spawnRangeY = 0f;
    public float spawnRangeZ = 10f;
    private float timer;
    
    private float spawnInterval = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (Animal animal in animals )
        {
            if (animal.prefab != null)
            {
                StartCoroutine(SpawnAnimalRoutine(animal));
            }
        
        }
    }

    // Update is called once per frame
    void Update()
    {
        timer +=  Time.deltaTime;
        if (timer > 3)
        {
            timer = 0;
           
        }
    }
    private IEnumerator SpawnAnimalRoutine(Animal animal) 
    {
        yield return new WaitForSeconds(spawnInterval);
        
        int randonIndex = Random.Range(0, animals.Length);
        Animal SelectedAnimal = animals[randonIndex];
        if (SelectedAnimal.prefab != null)
        {
            Vector3 spawnPosition = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 1f, 10f);
            GameObject spawnedAnimal = Instantiate(SelectedAnimal.prefab, spawnPosition, Quaternion.identity);
            if (spawnedAnimal.TryGetComponent(out EnemySpeed moveEnemySpeed))
            {
                moveEnemySpeed.speed = animal.speed;
            }
        }
    }
}
