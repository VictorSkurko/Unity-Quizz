using UnityEngine;
using System.Collections.Generic;

public class QuizManager : MonoBehaviour
{
    [System.Serializable]
    public class QuizData
    {
        public string theme;
        public Question[] questions;
    }

    [System.Serializable]
    public class Question
    {
        public string question;
        public string[] answers;
        public int correct;
        public string funFact;
    }

    private Dictionary<string, QuizData> quizzes = new Dictionary<string, QuizData>();
    private string currentTheme;
    private int currentQuestionIndex = 0;

    void Start()
    {
        LoadAllQuizzes();
    }

    void LoadAllQuizzes()
    {
        string[] quizNames = { "skazki", "space", "animals" };
        foreach (string name in quizNames)
        {
            TextAsset jsonFile = Resources.Load<TextAsset>(name);
            if (jsonFile != null)
            {
                QuizData data = JsonUtility.FromJson<QuizData>(jsonFile.text);
                quizzes.Add(name, data);
                Debug.Log($"Загружена викторина: {data.theme}");
            }
        }
    }

    public void StartQuiz(string theme)
    {
        if (quizzes.ContainsKey(theme))
        {
            currentTheme = theme;
            currentQuestionIndex = 0;
            ShowCurrentQuestion();
        }
    }

    void ShowCurrentQuestion()
    {
        QuizData quiz = quizzes[currentTheme];
        Question q = quiz.questions[currentQuestionIndex];
        // Здесь обновляем UI (вопрос, варианты ответов)
    }
}