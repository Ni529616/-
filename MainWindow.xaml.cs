using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TestApp
{
    public partial class MainWindow : Window
    {
        // Структура для вопроса
        public class Question
        {
            public string Text { get; set; }
            public List<string> Options { get; set; }
            public int CorrectOptionIndex { get; set; }
        }

        private List<Question> questions = new List<Question>();
        private int currentQuestionIndex = 0;
        private int score = 0;

        public MainWindow()
        {
            InitializeComponent();
            LoadQuestions();
            ShowQuestion();
        }

        private void LoadQuestions()
        {
            questions.Add(new Question
            {
                Text = "Что такой черный ящик?",
                Options = new List<string> { "тестирование на основе кода", "без глубокого знания", "База данных", "Язык програмирования" },
                CorrectOptionIndex = 1
            });
            questions.Add(new Question
            {
                Text = "Что такой белый ящик?",
                Options = new List<string> { "тестирование на основе кода", "без глубокого знания", "Язык програмирования", "гидный тест" },
                CorrectOptionIndex = 0
            });
            questions.Add(new Question
            {
                Text = "Что такой серый ящик?",
                Options = new List<string> { "Язык програмирования", "тестирование на основе кода", "гидный тест", "Язык програмирования" },
                CorrectOptionIndex = 2
            });
            questions.Add(new Question
            {
                Text = "Что такой 3д макс?",
                Options = new List<string> { "Конструктор", "Язык програмирования", "Метод", "Программа для 3D-моделирования, анимации и рендеринга" },
                CorrectOptionIndex = 3
            });
            questions.Add(new Question
            {
                Text = "Что можно делать в 3д максе?",
                Options = new List<string> { "програмировать", "редактировать", "моделировать", "печатоть" },
                CorrectOptionIndex = 2
            });
            questions.Add(new Question
            {
                Text = "С каким предметом связан 3д макс",
                Options = new List<string> { "Алгибра", "информатика", "иностраный языки", "геометрия" },
                CorrectOptionIndex = 3
            });
            questions.Add(new Question
            {
                Text = "Кто такой программист ?",
                Options = new List<string> { "это специалист, который занимается разработкой программного обеспечения.", "это специалист, который занимается ремотом копьюторной техники.", "Повор кондитер", "войный" },
                CorrectOptionIndex = 0
            });
            questions.Add(new Question
            {
                Text = "Сколько час работают програмисты за капьютором?",
                Options = new List<string> { "10ч.", "20ч.", "48ч.", "96ч." },
                CorrectOptionIndex = 1
            });
            questions.Add(new Question
            {
                Text = "На каком полений ЭВН роботают програмисты?",
                Options = new List<string> { "2", "5", "3", "4" },
                CorrectOptionIndex = 1
            });
            questions.Add(new Question
            {
                Text = "Самкрай кто это?",
                Options = new List<string> { "Войн", "Термен", "Звания", "Асасин" },
                CorrectOptionIndex = 1
            });
            questions.Add(new Question
            {
                Text = "Как называется японская одежда?",
                Options = new List<string> { "Хиджаб", "Каори", "Хаори", "Сае" },
                CorrectOptionIndex = 2
            });
            questions.Add(new Question
            {
                Text = "Японская кухня?",
                Options = new List<string> { "Тэмпура", "Спагети", "Круасан", "Адыгески сыр" },
                CorrectOptionIndex = 0
            });
            questions.Add(new Question
            {
                Text = "Какий движки исползуют для разроботки игры?",
                Options = new List<string> { "Unite", "Cor", "Androt studia", "Roblok studia" },
                CorrectOptionIndex = 2
            });
            questions.Add(new Question
            {
                Text = "Какие используются движки для компьютерных игры?",
                Options = new List<string> { "CryEngine", "Androt studia", "BigWorld", "MonoGame" },
                CorrectOptionIndex = 0
            });
            questions.Add(new Question
            {
                Text = "Какие используются движки для мобильны игры?",
                Options = new List<string> { "Roblok studia", "Androt studia", "Unite", "Cor" },
                CorrectOptionIndex = 2
            });
        }

        private void ShowQuestion()
        {
            if (currentQuestionIndex >= questions.Count)
            {
                // Конец теста
                QuestionText.Visibility = Visibility.Collapsed;
                AnswersPanel.Visibility = Visibility.Collapsed;
                NextButton.Visibility = Visibility.Collapsed;
                ResultText.Text = $"Вы набрали {score} из {questions.Count}";
                ResultText.Visibility = Visibility.Visible;
                return;
            }

            var q = questions[currentQuestionIndex];
            QuestionText.Text = q.Text;

            AnswersPanel.Children.Clear();

            for (int i = 0; i < q.Options.Count; i++)
            {
                RadioButton rb = new RadioButton
                {
                    Content = q.Options[i],
                    Tag = i,
                    Margin = new Thickness(0, 5, 0, 5),
                    GroupName = "Answers"
                };
                AnswersPanel.Children.Add(rb);
            }
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            int selectedIndex = -1;
            foreach (var child in AnswersPanel.Children)
            {
                if (child is RadioButton rb && rb.IsChecked == true)
                {
                    selectedIndex = (int)rb.Tag;
                    break;
                }
            }

            if (selectedIndex == -1)
            {
                MessageBox.Show("Пожалуйста, выберите ответ.");
                return;
            }

            if (selectedIndex == questions[currentQuestionIndex].CorrectOptionIndex)
            {
                score++;
            }

            currentQuestionIndex++;
            ShowQuestion();
        }
    }
}
