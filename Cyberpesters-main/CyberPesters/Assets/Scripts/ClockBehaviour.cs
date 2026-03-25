using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Make sure to use TextMeshPro

public class ClockBehaviour : MonoBehaviour
{
    public TextMeshProUGUI clockText;

    void Update()
    {
        System.DateTime currentTime = System.DateTime.Now;
        string timeString = currentTime.ToString("HH:mm:ss"); // 24-hour format
        // Use "hh:mm:ss tt" for 12-hour format with AM/PM
        clockText.text = timeString;
    }
}
