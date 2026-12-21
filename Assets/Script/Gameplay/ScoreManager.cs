using UnityEngine;
using TMPro;
public class ScoreManager : MonoBehaviour
{
    public int score;
    [SerializeField]
    public TextMeshProUGUI scoreText;
    // Update is called once per frame
    void Update()
    {
        scoreText.text = ((int)score).ToString();
    }
}
