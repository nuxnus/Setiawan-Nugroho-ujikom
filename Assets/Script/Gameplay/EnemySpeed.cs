using UnityEngine;

public class EnemySpeed : MonoBehaviour
{
    public float speed;
    private GameObject target;
    public float targetz = -5f;

    // Update is called once per frame
    void Update()
    {
        
        transform.Translate(Vector3.back * speed * Time.deltaTime);
        if (transform.position.z <= targetz)
        {
            Destroy(gameObject);
        }
        
    }
}
