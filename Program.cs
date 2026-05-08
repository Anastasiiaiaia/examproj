namespace QUIIIZZZ
{
    using System.Text.Json;


    class User
    {
        public string? Login { get; set; }
        public string? Password { get; set; }
        public DateTime BirthDate { get; set; }
    }

    class Answer
    {
        public string? Text { get; set; }
        public bool IsCorrect { get; set; }
    }

    class Question
    {
        public string? Text { get; set; }
        public List<Answer> Answers { get; set; }
    }

    class Quiz
    {
        public string? Name { get; set; }
        public List<Question> Questions { get; set; }
    }

    class Result
    {
        public string? UserLogin { get; set; }
        public string? QuizName { get; set; }
        public int Score { get; set; }
        public DateTime Date { get; set; }
    }

    static class Data
    {
        public static List<User> Users = new List<User>();
        public static List<Result> Results = new List<Result>();

        public static string UserFile = "Data/users.json";
        public static string ResultFile = "Data/results.json";

        public static string QuizFolder =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "quizzes");
    }

    class Program
    {
        static User? currentUser;

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            LoadData();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Вхід");
                Console.WriteLine("2. Реєстрація");
                Console.WriteLine("0. Вихід");

                string c = Console.ReadLine();

                if (c == "1") Login();
                else if (c == "2") Register();
                else break;
            }
        }

        static void Register()
        {
            Console.Write("Login: ");
            string login = Console.ReadLine();

            if (Data.Users.Any(u => u.Login == login))
            {
                Console.WriteLine("Логін зайнятий!");
                Console.ReadKey();
                return;
            }

            Console.Write("Password: ");
            string pass = Console.ReadLine();

            Console.Write("Birth date (yyyy-mm-dd): ");
            DateTime bd = DateTime.Parse(Console.ReadLine());

            Data.Users.Add(new User { Login = login, Password = pass, BirthDate = bd });
            SaveUsers();

            Console.WriteLine("Успішна реєстрація!");
            Console.ReadKey();
        }

        static void Login()
        {
            Console.Write("Login: ");
            string login = Console.ReadLine();

            Console.Write("Password: ");
            string pass = Console.ReadLine();

            currentUser = Data.Users.FirstOrDefault(u => u.Login == login && u.Password == pass);

            if (currentUser == null)
            {
                Console.WriteLine("Невірні дані!");
                Console.ReadKey();
                return;
            }

            Menu();
        }

        static void Menu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Вітаємо, {currentUser.Login}!");
                Console.WriteLine("1. Нова вікторина");
                Console.WriteLine("2. Мої результати");
                Console.WriteLine("3. Top-20");
                Console.WriteLine("4. Налаштування");
                Console.WriteLine("5. Адмін");
                Console.WriteLine("0. Вихід");

                string c = Console.ReadLine();

                if (c == "1") StartQuiz();
                else if (c == "2") ShowResults();
                else if (c == "3") Top20();
                else if (c == "4") Settings();
                else if (c == "5") Admin();
                else break;
            }
        }


        static void StartQuiz()
        {
            var quizzes = LoadQuizzes();

            if (quizzes.Length == 0)
            {
                Console.WriteLine("Немає вікторин!");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            Console.WriteLine("Оберіть вікторину:");

            for (int i = 0; i < quizzes.Length; i++)
                Console.WriteLine($"{i + 1}. {quizzes[i].Name}");

            Console.WriteLine("0. Змішана");

            if (!int.TryParse(Console.ReadLine(), out int choice))
                return;

            List<Question> questions;
            string quizName;

            if (choice == 0)
            {
                quizName = "Mixed";

                questions = quizzes
                    .SelectMany(q => q.Questions)
                    .OrderBy(x => Guid.NewGuid())
                    .Take(20)
                    .ToList();
            }
            else
            {
                quizName = quizzes[choice - 1].Name;
                questions = quizzes[choice - 1].Questions.Take(20).ToList();
            }

            int score = 0;

            foreach (var q in questions)
            {
                Console.Clear();
                Console.WriteLine(q.Text);

                for (int i = 0; i < q.Answers.Count; i++)
                    Console.WriteLine($"{i + 1}. {q.Answers[i].Text}");

                Console.WriteLine("Якщо кілька, введіть відповіді через пробіл:");

                var user = Console.ReadLine()
                    .Split(' ')
                    .Select(int.Parse)
                    .ToList();

                var correct = q.Answers
                    .Select((a, i) => new { a, i })
                    .Where(x => x.a.IsCorrect)
                    .Select(x => x.i + 1)
                    .ToList();

                if (!correct.Except(user).Any() && !user.Except(correct).Any())
                    score++;
            }

            Console.WriteLine($"Результат: {score}/20");

            Data.Results.Add(new Result
            {
                UserLogin = currentUser.Login,
                QuizName = quizName,
                Score = score,
                Date = DateTime.Now
            });

            SaveResults();
            Console.ReadKey();
        }


        static void ShowResults()
        {
            Console.Clear();

            foreach (var r in Data.Results.Where(r => r.UserLogin == currentUser.Login))
                Console.WriteLine($"{r.Date} | {r.QuizName} | {r.Score}");

            Console.ReadKey();
        }

        static void Top20()
        {
            Console.Clear();

            Console.WriteLine("Введіть назву вікторини для Top-20:");
            string quizName = Console.ReadLine();

            var top = Data.Results
                .Where(r => r.QuizName == quizName)
                .OrderByDescending(r => r.Score)
                .Take(20);

            Console.WriteLine($"\nTop-20 для: {quizName}\n");

            foreach (var r in top)
                Console.WriteLine($"{r.UserLogin}, {r.Score}, {r.Date}");

            Console.ReadKey();
        }

        static void Settings()
        {
            Console.Clear();
            Console.WriteLine("1. Змінити пароль");
            Console.WriteLine("2. Змінити дату народження");

            string c = Console.ReadLine();

            if (c == "1")
            {
                currentUser.Password = Console.ReadLine();
                SaveUsers();
            }
            else if (c == "2")
            {
                currentUser.BirthDate = DateTime.Parse(Console.ReadLine());
                SaveUsers();
            }
        }

        static void Admin()
        {
            Console.Clear();

            Console.Write("Назва вікторини: ");
            string name = Console.ReadLine();

            Quiz quiz = new Quiz
            {
                Name = name,
                Questions = new List<Question>()
            };

            for (int i = 0; i < 20; i++)
            {
                Console.WriteLine($"Питання {i + 1}:");
                string text = Console.ReadLine();

                List<Answer> answers = new List<Answer>();
                for (int j = 0; j < 3; j++)
                {
                    Console.Write("Варіант: ");
                    string a = Console.ReadLine();

                    Console.Write("Правильна? (y/n): ");
                    bool correct = Console.ReadLine() == "y";

                    answers.Add(new Answer { Text = a, IsCorrect = correct });
                }

                quiz.Questions.Add(new Question
                {
                    Text = text,
                    Answers = answers
                });
            }

            SaveQuiz(quiz);

            Console.WriteLine("Збережено!");
            Console.ReadKey();
        }

        static void SaveQuiz(Quiz quiz)
        {
            Directory.CreateDirectory(Data.QuizFolder);

            string json = JsonSerializer.Serialize(quiz, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(Path.Combine(Data.QuizFolder, quiz.Name + ".json"), json);
        }

        static Quiz[] LoadQuizzes()
        {
            Directory.CreateDirectory(Data.QuizFolder);

            var files = Directory.GetFiles(Data.QuizFolder, "*.json");

            List<Quiz> quizzes = new();

            foreach (var f in files)
                quizzes.Add(JsonSerializer.Deserialize<Quiz>(File.ReadAllText(f)));

            return quizzes.ToArray();
        }

        static void SaveUsers()
        {
            Directory.CreateDirectory("Data");

            File.WriteAllText(Data.UserFile,
                JsonSerializer.Serialize(Data.Users, new JsonSerializerOptions { WriteIndented = true }));
        }

        static void SaveResults()
        {
            File.WriteAllText(Data.ResultFile,
                JsonSerializer.Serialize(Data.Results, new JsonSerializerOptions { WriteIndented = true }));
        }

        static void LoadData()
        {
            Directory.CreateDirectory("Data");

            if (File.Exists(Data.UserFile))
                Data.Users = JsonSerializer.Deserialize<List<User>>(File.ReadAllText(Data.UserFile)) ?? new();

            if (File.Exists(Data.ResultFile))
                Data.Results = JsonSerializer.Deserialize<List<Result>>(File.ReadAllText(Data.ResultFile)) ?? new();
        }
    }
}