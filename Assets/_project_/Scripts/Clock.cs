using TMPro;
using UnityEngine;

public class Clock : MonoBehaviour
{   
    [SerializeField] private TextMeshProUGUI timeText;
    private float elapsedTime = 0f;
    private void Update()
    {
        elapsedTime += Time.deltaTime;
        int minutes = (int)(elapsedTime / 60f);
        int seconds = (int)(elapsedTime % 60f);
        timeText.text = $"{minutes:D2}:{seconds:D2}";
    }
}
