using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    private float timer=60;
    [SerializeField]
    public TextMeshProUGUI time;
 

    // Update is called once per frame
    void Update()
    {
        time.text = ((int)timer).ToString();
        timer -=  Time.deltaTime;
    }
}
