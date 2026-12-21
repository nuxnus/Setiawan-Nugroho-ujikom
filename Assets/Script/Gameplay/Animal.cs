using UnityEngine;

public enum AnimalType
{
    Dog,
    Cow,
    Deer,
    Horse
}
[System.Serializable]
public struct Animal
{
    public AnimalType animalType;
    public GameObject prefab;
    public float speed;
}
