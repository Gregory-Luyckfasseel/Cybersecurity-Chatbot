using System;
using System.Collections.Generic;
using System.Windows.Forms;
using NAudio.Wave;

namespace ST10441344_PROG6221_GUI_POE
{
    public partial class Form1 : Form
    {
        //initialise all global variables/lists/etc.
        string userName = "";
        string userInterest = "";
        string lastTopic = "";
        HashSet<string> previousTopics = new HashSet<string>();
        Random rand = new Random();
        List<Task> tasks = new List<Task>();
        string taskTitle = "";
        string description = "";
        List<QuizQuestion> quizQuestions = new List<QuizQuestion>();
        int currentQuestionIndex = 0;
        int quizScore = 0;
        bool quizActive = false;
        List<string> activityLog = new List<string>();
        const int maxLogEntries = 10;  // Keep only the 10 most recent entries

        //dictionary for topic responses
        static Dictionary<string, string[]> topicResponses = new Dictionary<string, string[]>
        {
            ["phishing"] = new string[]
            {
                "Phishing is when attackers trick you into giving up personal information by posing as a legitimate entity.",
                "Avoid clicking on suspicious links or attachments—phishing often imitates trusted companies.",
                "Never share personal info over email unless you're sure of the sender’s identity.",
                "Be wary of urgent-sounding messages—they're a common phishing tactic."
            },
            ["password"] = new string[]
            {
                "Use strong, unique passwords and enable two-factor authentication.",
                "Avoid using personal info in passwords. Use a password manager if needed.",
                "Change your passwords regularly to stay secure.",
                "Combine uppercase, lowercase, numbers, and symbols for strong passwords."
            },
            ["malware"] = new string[]
            {
                "Malware is harmful software. Always keep antivirus software up to date.",
                "Avoid downloading unknown files or visiting shady websites.",
                "Use a firewall and scan devices regularly.",
                "Only download software from trusted sources to avoid malware."
            },
            ["spoofing"] = new string[]
            {
                "Spoofing is when someone pretends to be someone else online. Be cautious.",
                "Verify the sender’s email address—spoofing can make it look legit.",
                "Spoofers can fake caller ID or domains. Don’t trust appearances alone.",
                "Don’t respond to strange requests—spoofing often tricks people into sending data."
            }
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //play audio greeting
            try
            {
                var waveOut = new WaveOutEvent();
                var reader = new AudioFileReader(@"C:\Users\user-pc\Documents\GitHub\prog6221-poe-Gregory-Luyckfasseel\ST10441344_PROG6221_GUI_POE\ST10441344_PROG6221_GUI_POE\greeting.wav");
                txtChat.AppendText(GetAsciiBanner() + "\n\n");
                waveOut.Init(reader);
                waveOut.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error playing greeting audio: " + ex.Message);
            }

            quizQuestions = new List<QuizQuestion>
{
            //quiz questions, with answers and feedback
            new QuizQuestion
            {
                QuestionText = "What should you do if you receive an email asking for your password?",
                Options = new[] { "Reply with your password", "Delete the email", "Report the email as phishing", "Ignore it" },
                CorrectOptionIndex = 2,
                Explanation = "Reporting phishing emails helps prevent scams."
            },
            new QuizQuestion
            {
               QuestionText = "What should you do if you receive an email asking for your password?",
               Options = new[] { "Reply with your password", "Delete the email", "Report the email as phishing", "Ignore it" },
               CorrectOptionIndex = 2,
               Explanation = "Reporting phishing emails helps prevent scams."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: Using '123456' as a password is safe.",
                Options = new[] { "True", "False" },
                CorrectOptionIndex = 1,
                Explanation = "Common passwords like '123456' are very insecure."
            },
            new QuizQuestion
            {
                QuestionText = "Which of the following is the **most secure** password?",
                Options = new[] { "password2023", "letmein", "P@55w0rd!", "123abc" },
                CorrectOptionIndex = 2,
                Explanation = "Strong passwords use symbols, numbers, and upper/lowercase letters."
            },
            new QuizQuestion
            {
                QuestionText = "What does a **padlock icon** in a browser’s address bar mean?",
                Options = new[] { "The website is secure", "The website has ads", "The site is dangerous", "It is bookmarked" },
                CorrectOptionIndex = 0,
                Explanation = "A padlock means the website uses HTTPS encryption."
            },
            new QuizQuestion
            {
                QuestionText = "Which of these is an example of **phishing**?",
                Options = new[] { "A slow computer", "A fake email asking for login info", "An antivirus update", "A blue screen error" },
                CorrectOptionIndex = 1,
                Explanation = "Phishing often involves fake emails that try to steal personal info."
             },
             new QuizQuestion
             {
                 QuestionText = "True or False: You should update your software regularly.",
                 Options = new[] { "True", "False" },
                 CorrectOptionIndex = 0,
                 Explanation = "Updates fix security holes and keep your system safe."
             },
             new QuizQuestion
             {
                 QuestionText = "What should you do if your device is infected with malware?",
                 Options = new[] { "Restart it", "Ignore it", "Run a trusted antivirus scan", "Unplug your keyboard" },
                 CorrectOptionIndex = 2,
                 Explanation = "Running a trusted antivirus scan helps remove malware."
             },
            new QuizQuestion
            {
                QuestionText = "What is **spoofing**?",
                Options = new[] { "A virus", "A prank", "Pretending to be someone else online", "A firewall tool" },
                CorrectOptionIndex = 2,
                Explanation = "Spoofing is when someone impersonates another user or system."
            },
            new QuizQuestion
            {
                QuestionText = "Which of these helps prevent unauthorized access to your accounts?",
                Options = new[] { "Public Wi-Fi", "Using your birthdate as a password", "Two-factor authentication", "Sharing your password" },
                CorrectOptionIndex = 2,
                Explanation = "Two-factor authentication adds an extra layer of security."
            },
            new QuizQuestion
            {
                QuestionText = "True or False: You should never share your password, even with friends.",
                Options = new[] { "True", "False" },
                CorrectOptionIndex = 0,
                Explanation = "Passwords should always remain private."
            }
};
            //get user name 
            userName = UserNamePrompt.ShowDialog("What is your name?", "Welcome to CyberBot!");
            txtChat.AppendText($"Bot: Welcome, {userName}! Ask me anything about cybersecurity.\n\n");
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text.Trim();
            //ensure name is entered
            if (string.IsNullOrWhiteSpace(userName))
            {
                MessageBox.Show("Please enter your name before chatting.");
                return;
            }
            //check that input is valid
            if (!IsValidInput(input))
            {
                MessageBox.Show("Please enter valid input (letters, digits, spaces, punctuation).");
                return;
            }
            //chat formatting
            txtChat.AppendText($"You: {input}\n");
            string response = GetBotResponse(input.ToLower());
            txtChat.AppendText($"Bot: {response}\n\n");

            txtInput.Clear();
            txtInput.Focus();
        }

        string GetBotResponse(string input)
        {
            //show activity log
            if (input == "show activity log" || input == "what have you done for me")
                return ShowActivityLog();

            //quiz commands
            if (input == "start quiz")
                return StartQuiz();

            if (quizActive && input == "exit quiz")
            {
                quizActive = false;
                AddToActivityLog($"Quiz completed. Score: {quizScore}/{quizQuestions.Count}.");
                return $"You exited the quiz. Your score was {quizScore}/{quizQuestions.Count - 1}.";
            }

            if (quizActive && int.TryParse(input, out int answer))
                return HandleQuizAnswer(answer - 1);  // Convert user input from 1-based to 0-based

            //task commands
            if (input.StartsWith("delete task"))
                return DeleteTask(input);

            if (input.StartsWith("complete task"))
                return CompleteTask(input);

            if (input.Contains("change") || input.Contains("task") || input.Contains("update") || input.Contains("enable"))
            {
                return DetectAndAddTask(input);
            }

            // Handle user interest, topics and other conversation
            if (UserInterest(input, out string interestResponse))
                return interestResponse;

            if (HandleTopic(input, rand, out string topicResponse))
                return topicResponse;

            if (FollowUp(input, rand, out string followUpResponse))
                return followUpResponse;

            string emotionResponse = GetEmotionAwareTopicResponse(input);
            if (!string.IsNullOrEmpty(emotionResponse))
                return emotionResponse;

            if (BasicQuestions(input, out string generalResponse))
                return generalResponse;

            if (GreetingsAndExit(input, out string specialResponse))
                return specialResponse;

            return "I didn’t quite catch that. Try asking about phishing, spoofing, malware, safe browsing, or strong passwords.";
        }

        bool UserInterest(string input, out string response)
        {
            response = "";
            //check for user interest
            if (input.Contains("interested in"))
            {
                //extract interest from input
                int index = input.IndexOf("interested in") + "interested in".Length;
                if (index < input.Length)
                {
                    userInterest = input.Substring(index).Trim();
                    response = $"Great! I'll remember that you're interested in {userInterest}.";
                    return true;
                }
            }
            return false;
        }

        bool HandleTopic(string input, Random rand, out string response)
        {
            response = "";
            // Check if the input contains any known topics
            foreach (var topic in topicResponses.Keys)
            {
                if (input.Contains(topic))
                {
                    // If the topic is already discussed, provide a follow-up response
                    lastTopic = topic;
                    var responses = topicResponses[topic];
                    response = responses[rand.Next(responses.Length)];
                    return true;
                }
            }

            if (input.Contains("safe browsing"))
            {
                lastTopic = "safe browsing";
                response = "Keep your browser updated and avoid suspicious sites. Look for HTTPS!";
                return true;
            }

            return false;
        }

        bool FollowUp(string input, Random rand, out string response)
        {
            response = "";
            //check if user is asking for more information on the last topic
            if (input.Contains("what else") || input.Contains("more") || input.Contains("continue"))
            {
                if (!string.IsNullOrEmpty(lastTopic) && topicResponses.ContainsKey(lastTopic))
                {
                    // Provide a follow-up response based on the last topic discussed
                    var responses = topicResponses[lastTopic];
                    response = responses[rand.Next(responses.Length)];
                    return true;
                }
                else
                {
                    // If no topic was discussed, ask for the topic
                    response = "Sure! But could you remind me what topic you're interested in?";
                    return true;
                }
            }
            return false;
        }

        bool BasicQuestions(string input, out string response)
        {
            response = "";
            //check input for common phrases and answer
            if (input.Contains("how are you"))
                response = $"I'm doing well, {userName}! Need any tips?";
            else if (input.Contains("purpose"))
                response = "I'm here to raise cybersecurity awareness.";
            else if (input.Contains("what can i ask"))
                response = $"{userName}, ask about phishing, spoofing, malware, or strong passwords.";
            else if (input.Contains("what is my interest"))
                response = string.IsNullOrEmpty(userInterest) ? "You haven't told me your interest." : $"You said you're interested in {userInterest}.";
            else if (input.Contains("tip") || input.Contains("recommend"))
                response = !string.IsNullOrEmpty(userInterest) ? $"As someone interested in {userInterest}, always check your privacy settings." : "Let me know your interest so I can tailor advice!";
            else
                return false;
            return true;
        }

        bool GreetingsAndExit(string input, out string response)
        {
            response = "";
            //check if user is greeting of leaving and respond appropriately
            if (input == "hi" || input == "hello")
                response = $"Hi {userName}! What would you like to learn today?";
            else if (input.Contains("thank you"))
                response = "You're welcome!";
            else if (input == "exit")
                response = "Goodbye!";
            else
                return false;
            return true;
        }

        string GetEmotionAwareTopicResponse(string input)
        {
            // Check for emotional keywords in the input
            bool isWorried = input.Contains("worried") || input.Contains("scared");
            bool isConfused = input.Contains("confused") || input.Contains("lost");
            bool isAngry = input.Contains("angry") || input.Contains("frustrated");
            bool isCurious = input.Contains("curious") || input.Contains("interested");

            // Check if the input contains any known topics and respond accordingly
            foreach (var topic in topicResponses.Keys)
            {
                if (input.Contains(topic))
                {
                    //prvoide response based on emotion
                    string tip = topicResponses[topic][rand.Next(topicResponses[topic].Length)];
                    if (isWorried) return $"{topic} can be scary. {tip}";
                    if (isConfused) return $"It's okay to be confused about {topic}. {tip}";
                    if (isAngry) return $"I understand you're upset about {topic}. {tip}";
                    if (isCurious) return $"Glad you're curious! {tip}";
                    return tip;
                }
            }

            // If no specific topic is mentioned, provide a general response based on the emotions detected
            if (isWorried || isConfused || isAngry || isCurious)
                return "Tell me what topic you're feeling that way about.";

            return null;
        }

        private void DisplayTasks()
        {

            txtTaskList.Clear();
            //if there are no tasks, display a message
            if (tasks.Count == 0)
            {
                txtTaskList.Text = "No tasks added yet.";
                return;
            }

            //if there are tasks, display them in the task list
            txtTaskList.AppendText("Here's a summary of your tasks:\n\n");
            for (int i = 0; i < tasks.Count; i++)
            {
                var task = tasks[i];
                string reminderText = task.DaysToReminder.HasValue ? $"(Reminder in {task.DaysToReminder.Value} day(s))" : "(No reminder set)";
                txtTaskList.AppendText($"{i + 1}. {task.Description} {reminderText}\n");
            }


        }

        string DeleteTask(string input)
        {
            try
            {
                // Parse the task number from the input
                /*
                 * Title: String.SubString Method
                 * Author: Learn Microsoft
                 * Date: 20-06-2025
                 * Available at: https://learn.microsoft.com/en-us/dotnet/api/system.string.substring?view=net-9.0
                 */
                int index = int.Parse(input.Substring("delete task".Length).Trim()) - 1;
                if (index >= 0 && index < tasks.Count)
                {
                    // Remove the task and log the action
                    string removedTitle = tasks[index].Title;
                    AddToActivityLog($"Task deleted: \"{removedTitle}\".");
                    tasks.RemoveAt(index);
                    return $"Task \"{removedTitle}\" has been deleted.";
                }
                return "Invalid task number.";
            }
            catch
            {
                return "Please specify the task number to delete, like: delete task 2.";
            }
        }

        string DetectAndAddTask(string input)
        {
            string lower = input.ToLower();

            // Extract description from input
            string descriptionText = "";
            // Check for specific phrases to identify the task description
            if (lower.Contains("remind me to"))
            {
                // Get the substring after "remind me to" and trim it
                /*
                 * Title: String.IndexOf Method
                 * Author: Learn Microsoft
                 * Date: 20-06-2025
                 * Available at: https://learn.microsoft.com/en-us/dotnet/api/system.string.indexof?view=net-9.0
                 */
                int start = lower.IndexOf("remind me to") + "remind me to".Length;
                descriptionText = input.Substring(start).Trim();
            }
            else if (lower.Contains("add a task to"))
            {
                int start = lower.IndexOf("add a task to") + "add a task to".Length;
                descriptionText = input.Substring(start).Trim();
            }
            else if (lower.Contains("add task to"))
            {
                int start = lower.IndexOf("add task to") + "add task to".Length;
                descriptionText = input.Substring(start).Trim();
            }
            else
            {
                descriptionText = input; // fallback
            }

            int daysToReminder = -1;
            // Check for phrases indicating a reminder time
            if (lower.Contains("tomorrow"))
            {
                // If "tomorrow" is mentioned, set reminder for 1 day
                descriptionText = descriptionText.Replace("tomorrow", "").Trim();
                daysToReminder = 1;
            }
            // Check for phrases indicating a reminder in days
            else if (lower.Contains("in") && (lower.Contains("day") || lower.Contains("days")))
            {
                try
                {
                    // Extract the number of days from the input
                    int index = lower.IndexOf(" in ") + 4;
                    string part = lower.Substring(index).Trim().Split(' ')[0];
                    if (int.TryParse(part, out int result))
                    {
                        // If a valid number is found, set it as the reminder days
                        daysToReminder = result;
                        int daysIndex = lower.IndexOf(" in ");
                        descriptionText = input.Substring(0, daysIndex).Trim();
                    }
                }
                catch { }
            }

            // Create the task
            Task newTask = new Task
            {
                Title = $"Task: {descriptionText}",
                Description = descriptionText,
                DaysToReminder = daysToReminder > 0 ? daysToReminder : null
            };

            tasks.Add(newTask);
            // Format the reminder text based on whether a reminder was set
            string reminderText = daysToReminder > 0
                ? $"I’ll remind you in {daysToReminder} day(s)."
                : "(No reminder set)";

            // Add to activity log
            string logEntry = daysToReminder > 0
                ? $"Task added: \"{descriptionText}\" (Reminder set for {daysToReminder} day(s))."
                : $"Task added: \"{descriptionText}\" (No reminder set).";

            AddToActivityLog(logEntry);


            return $"Task added: \"{descriptionText}\". {reminderText}";


        }



        string CompleteTask(string input)
        {
            try
            {
                // Parse the task number from the input
                int index = int.Parse(input.Substring("complete task".Length).Trim()) - 1;
                if (index >= 0 && index < tasks.Count)
                {
                    // Mark the task as completed and log the action
                    tasks[index].IsCompleted = true;
                    AddToActivityLog($"Task marked as completed: \"{tasks[index].Title}\".");
                    return $"Task \"{tasks[index].Title}\" has been marked as completed.";
                }
                return "Invalid task number.";
            }
            catch
            {
                return "Please specify the task number to complete, like: complete task 1.";
            }
        }

        private void Shuffle<T>(List<T> list)
        {
            // Shuffle the list using Fisher-Yates algorithm
            /*
             * Title: Shuffle a given array using Fisher–Yates shuffle Algorithm
             * Author: N/A
             * Date: 20-06-2025
             * Available at: https://www.geeksforgeeks.org/dsa/shuffle-a-given-array-using-fisher-yates-shuffle-algorithm/
             */
            Random rng = new Random();
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }

        string StartQuiz()
        {
            // Reset quiz state to begin new quiz
            quizScore = 0;
            currentQuestionIndex = 0;
            AddToActivityLog("Quiz started.");
            quizActive = true;
            Shuffle(quizQuestions); // Randomize the question order
            return ShowNextQuestion();
        }

        string ShowNextQuestion()
        {
            // Check if quiz is active and there are questions left
            if (currentQuestionIndex >= quizQuestions.Count)
            {
                //If the quiz if finished, calculate score and provide feedback
                quizActive = false;
                string feedback = quizScore >= 8 ? "Great job! You're a cybersecurity pro!" :
                                  quizScore >= 5 ? "Not bad! Keep brushing up on your knowledge." :
                                  "Keep learning to stay safe online!";
                AddToActivityLog($"Quiz completed. Score: {quizScore}/{quizQuestions.Count}.");
                return $" Quiz finished! You scored {quizScore}/{quizQuestions.Count}.\n{feedback}";
            }

            // Show the next question and its options
            var q = quizQuestions[currentQuestionIndex];
            string options = "";
            for (int i = 0; i < q.Options.Length; i++)
                options += $"{i + 1}) {q.Options[i]}\n";

            return $" Question {currentQuestionIndex + 1}: {q.QuestionText}\n{options}\n(Type the number of your answer, or type 'exit quiz' to stop.)";
        }

        string HandleQuizAnswer(int userAnswer)
        {
            var q = quizQuestions[currentQuestionIndex];
            string feedback;

            // Ensure the answer is within the valid range
            if (userAnswer == q.CorrectOptionIndex)
            {
                // If the answer is correct, increment score and provide feedback
                quizScore++;
                feedback = $"Correct! {q.Explanation}";
            }
            else
            {
                // If the answer is incorrect, provide feedback
                feedback = $"Incorrect. {q.Explanation}";
            }

            currentQuestionIndex++;
            return $"{feedback}\n\n{ShowNextQuestion()}";
        }

        bool IsValidInput(string input)
        {
            foreach (char c in input)
            {
                // Check if the character is a valid letter, digit, punctuation, or space
                if (!char.IsLetterOrDigit(c) && !char.IsPunctuation(c) && c != ' ')
                    return false;
            }
            return true;
        }

        void AddToActivityLog(string action)
        {
            // Add the action to the activity log, ensuring it doesn't exceed max entries
            if (activityLog.Count >= maxLogEntries)
                //remove oldest entries
                activityLog.RemoveAt(0);

            //record timestamp of the action
            string timestamp = DateTime.Now.ToString("g");
            // add the action with timestamp
            activityLog.Add($"{timestamp}: {action}");
        }

        string ShowActivityLog()
        {
            // Check if there are any entries in the activity log
            if (activityLog.Count == 0)
                return "No recent actions recorded.";

            // Format the activity log for display
            string log = "Here's a summary of recent actions:\n";
            foreach (var entry in activityLog)
                log += $"- {entry}\n";

            return log;
        }

        string GetAsciiBanner()
        {
            return
@"════════════════════════════════════════════════════════════
Hello! Welcome to the Cybersecurity Awareness Bot.

  _____      _                                        _ _                _           _   _           _   
 / ____|    | |                                      (_) |              | |         | | | |         | |  
| |    _   _| |__   ___ _ __ ___  ___  ___ _   _ _ __ _| |_ _   _    ___| |__   __ _| |_| |__   ___ | |_ 
| |   | | | | '_ \ / _ \ '__/ __|/ _ \/ __| | | | '__| | __| | | |  / __| '_ \ / _` | __| '_ \ / _ \| __|
| |___| |_| | |_) |  __/ |  \__ \  __/ (__| |_| | |  | | |_| |_| | | (__| | | | (_| | |_| |_) | (_) | |_ 
 \_____\__, |_.__/ \___|_|  |___/\___|\___|\__,_|_|  |_|\__|\__, |  \___|_| |_|\__,_|\__|_.__/ \___/ \__|
        __/ |                                                __/ |                                       
       |___/                                                |___/                                        

       [ Cybersecurity Awareness Bot ]";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DisplayTasks();
        }

        private void txtTaskList_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
