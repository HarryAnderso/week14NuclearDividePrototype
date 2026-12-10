using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    TMP_Text timeDisplay;
    float t = 150;
    void Start()
    {
        timeDisplay = GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        t -= Time.deltaTime;
        timeDisplay.text = ("Time: " + t.ToString("F0"));
    }
}
