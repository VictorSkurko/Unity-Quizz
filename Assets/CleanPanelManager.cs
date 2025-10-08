using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class CleanPanelManager : MonoBehaviour
{
    [Header("Панели")]
    public GameObject panel1;
    public GameObject panel2;
    public GameObject panel3;

    [Header("Кнопки")]
    public Button button1;
    public Button button2;
    public Button button3;

    //[Header("Текст времени")]
    //public TextMeshProUGUI timeText;

    void Start()
    {
        // Простое переключение панелей
        button1.onClick.AddListener(() => ShowPanel(1));
        button2.onClick.AddListener(() => ShowPanel(2));
        button3.onClick.AddListener(() => ShowPanel(3));

        ShowPanel(1);
    }

    void Update()
    {
        //// Простое обновление времени на активной панели 1
        //if (panel1.activeInHierarchy && timeText != null)
        //{
        //    timeText.text = DateTime.Now.ToString("HH:mm:ss");
        //}
    }

    void ShowPanel(int panelNumber)
    {
        // Простое переключение
        panel1.SetActive(panelNumber == 1);
        panel2.SetActive(panelNumber == 2);
        panel3.SetActive(panelNumber == 3);
    }
}