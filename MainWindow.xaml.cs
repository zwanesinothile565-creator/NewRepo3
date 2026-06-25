using System.Windows;
using CyberSecurityBotGUI.Models;
using CyberSecurityBotGUI.Services;

namespace CyberSecurityBotGUI
{
    public partial class MainWindow : Window
    {
        private Chatbot bot = new Chatbot();
        private TaskManager taskManager = new TaskManager();
        private QuizManager quiz = new QuizManager();
        private NLPProcessor nlp = new NLPProcessor();

        private string userName = "";
        private bool initialized = false;
        private bool quizMode = false;

        private System.Timers.Timer reminderTimer;

        public MainWindow()
        {
            InitializeComponent();
            AddBot("Welcome to Cybersecurity Awareness Bot!");
            AddBot("What is your name?");
            StartReminderSystem();
        }

        // ================= CHAT =================
        private void btnSend_Click(object sender, RoutedEventArgs e)
        {
            string input = txtUserInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(input))
                return;

            AddUser(input);
            txtUserInput.Clear();

            if (!initialized)
            {
                userName = input;
                initialized = true;
                AddBot($"Nice to meet you {userName}.");
                AddBot("Ask me about Passwords, Phishing, Malware, VPNs, Firewalls, or take the Quiz.");
                return;
            }

            // Quiz Mode
            if (quizMode)
            {
                string response = quiz.Answer(input);
                AddBot(response);

                if (response.Contains("Quiz Finished"))
                    quizMode = false;

                return;
            }

            string intent = nlp.DetectIntent(input);

            switch (intent)
            {
                case "quiz":
                    btnQuiz_Click(null, null);
                    break;

                case "add_task":
                    btnAddTask_Click(null, null);
                    break;

                case "view_tasks":
                    btnViewTasks_Click(null, null);
                    break;

                default:
                    AddBot(bot.GetResponse(input));
                    break;
            }
        }

        // ================= TASKS =================
        private void btnAddTask_Click(object sender, RoutedEventArgs e)
        {
            TaskItem task = new TaskItem
            {
                TaskID = taskManager.Tasks.Count + 1,
                Title = "Cybersecurity Revision",
                Description = "Study cybersecurity concepts",
                ReminderDate = System.DateTime.Now.AddMinutes(1)
            };

            taskManager.Add(task);
            AddBot("Task added successfully.");
        }

        private void btnViewTasks_Click(object sender, RoutedEventArgs e)
        {
            if (taskManager.Tasks.Count == 0)
            {
                AddBot("No tasks found.");
                return;
            }

            foreach (var task in taskManager.Tasks)
            {
                AddBot($"{task.TaskID}. {task.Title} - {(task.IsCompleted ? "Completed" : "Pending")}");
            }
        }

        // ================= QUIZ =================
        private void btnQuiz_Click(object sender, RoutedEventArgs e)
        {
            quizMode = true;
            quiz.Reset();
            AddBot("Quiz Started!");
            AddBot(quiz.Question);
        }

        // ================= LOGS =================
        private void btnLog_Click(object sender, RoutedEventArgs e)
        {
            if (ActivityLogger.Logs.Count == 0)
            {
                AddBot("No activity logs found.");
                return;
            }

            foreach (var log in ActivityLogger.Logs)
            {
                AddBot(log);
            }
        }

        // ================= REMINDER SYSTEM =================
        private void StartReminderSystem()
        {
            reminderTimer = new System.Timers.Timer(60000);

            reminderTimer.Elapsed += (s, e) =>
            {
                Dispatcher.Invoke(() =>
                {
                    foreach (var task in taskManager.Tasks)
                    {
                        if (!task.IsCompleted &&
                            task.ReminderDate <= System.DateTime.Now)
                        {
                            AddBot("🔔 Reminder: " + task.Title);
                        }
                    }
                });
            };

            reminderTimer.Start();
        }

        // ================= UI HELPERS =================
        private void AddBot(string msg)
        {
            ChatBox.AppendText("\nBOT: " + msg);
            ChatBox.ScrollToEnd();
        }

        private void AddUser(string msg)
        {
            ChatBox.AppendText("\nYOU: " + msg);
            ChatBox.ScrollToEnd();
        }
    }
}