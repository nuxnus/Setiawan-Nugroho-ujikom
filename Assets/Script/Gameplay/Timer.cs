using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    private float timer=5;
    public GameObject gameOver;
    [SerializeField]
    public TextMeshProUGUI time;
 

    // Update is called once per frame
    void Update()
    {
        
        timer -=  Time.deltaTime;
        if (timer >= 1)
        {
            ShowTime(timer);
        }
        if (timer <= 0)
        {
            gameOver.SetActive(true);
            ShowTime(timer);
            this.enabled = false;
        }
    }

    private void ShowTime(float timevalue)
    {
        time.text = ((int)timevalue).ToString();
    }

}
