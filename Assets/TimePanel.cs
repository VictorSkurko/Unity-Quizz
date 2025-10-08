using TMPro;
using UnityEngine;
using System;

public class TimePanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timeText;

    void Update()
    {
        if (timeText != null)
            timeText.text = DateTime.Now.ToString("HH:mm:ss");
    }
}