using TMPro;
using UnityEngine;

public class JokesPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI jokeText;
    // Можно сразу заложить структуру для JSON
    [System.Serializable]
    public class JokeData
    {
        public string[] jokes;
    }
    // Позже заменим статичный текст на загрузку из JSON

    void Start()
    {
        // Временный тестовый анекдот
        jokeText.text = "Первый анекдот:\n\nПочему программисты путают Хэллоуин и Рождество?\nПотому что Oct 31 == Dec 25!\n\n(скоро здесь будут анекдоты из JSON!)";
    }
}