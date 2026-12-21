using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    private float timer=60;
    [SerializeField]
    public TextMeshProUGUI time;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //time = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        time.text = ((int)timer).ToString();
        timer -=  Time.deltaTime;
        
    }
}
