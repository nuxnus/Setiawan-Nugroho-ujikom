using System;
using UnityEngine;

public class FoodProjectile : MonoBehaviour
{
    public float speed = 5;
    public float targetz = 15f;

    private ScoreManager  scoreManager;

    public void Start()
    {
        scoreManager = GetComponent<ScoreManager>();
    }

    // Update is called once per frame
    void Update()
    {
       transform.Translate(Vector3.forward * speed * Time.deltaTime);
       if (transform.position.z >= targetz)
       {
           Destroy(gameObject);
       }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Animal"))
        {
            scoreManager.score++;
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}
