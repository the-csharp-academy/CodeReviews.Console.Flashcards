using FlashcardsProject.UI;
using FlashcardsProject.Enum;
using FlashcardsProject.Models;
using FlashcardsProject.Data;

namespace FlashcardsProject.Controllers
{
    internal class AppController
    {
        public void Run()
        {
            DatabaseOperations.DatabaseInitialisation();
            bool exitApp = false;

            while (!exitApp)
            {
                UserInput.ClearDisplay();
                UserInput.PrintFiglet();
                string option = UserInput.GetMenuOption(Menus.Main);

                switch (option)
                {
                    case "Start Study Session":
                        StartStudySession();
                        break;
                    case "Manage Stacks":
                        ManageStacks();
                        break;
                    case "View Study Sessions":
                        ShowStudySessions();
                        break;
                    case "Exit":
                        exitApp = true;
                        break;
                }
            }
        }

        internal static void StartStudySession()
        {
            UserInput.ClearDisplay();

            if (ManageStacksController.Stacks == null || ManageStacksController.Stacks.Count == 0)
            {
                UserInput.WriteError("There are no stacks to study.");
                UserInput.Continue();
                return;
            }


            Stack stack = UserInput.GetStack(ManageStacksController.Stacks);
            List<Flashcard>? flashcards = DatabaseOperations.GetFlashcardsFromStackId(stack.Id);

            if (flashcards == null)
            {
                UserInput.WriteError("Unable to obtain database data.");
                UserInput.Continue();
                return;
            }

            List<FlashcardDTO> flashcardDTOs = ConvertFlashcardsToDTO(flashcards);

            if (flashcardDTOs.Count == 0)
            {
                UserInput.WriteError("There are no flashcards. Cannot study using this stack.");
                UserInput.Continue();
                return;
            }

            int score = RunQuestions(flashcardDTOs, stack.Name);

            StudySession session = new StudySession
            {
                StackId = stack.Id,
                Date = DateTime.Now,
                Score = score
            };
            
            if (!DatabaseOperations.AddStudySession(session))
            {
                UserInput.WriteError("Unable to complete database operation.");
                UserInput.Continue();
                return;
            }
            
        }

        private static int RunQuestions(List<FlashcardDTO> flashcardDTOs, string stackName)
        {
            int score = 0;

            foreach (var card in flashcardDTOs)
            {
                UserInput.ClearDisplay();
                UserInput.WriteMessage(stackName);
                string guess = UserInput.AskQuestionsUI(card.Question, card.SequentialId);

                if (string.Equals(guess?.Trim(), card.Answer?.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    UserInput.WriteMessage("Correct!");
                    score++;
                }
                else
                {
                    UserInput.WriteMessage("Incorrect!");
                }

                Thread.Sleep(500);
            }

            UserInput.ClearDisplay();
            UserInput.WriteMessage($"{score}/{flashcardDTOs.Count}");
            UserInput.Continue();
            return score;
        }

        private static List<FlashcardDTO> ConvertFlashcardsToDTO(List<Flashcard> flashcards)
        {
            List<FlashcardDTO> flashcardDTOs = new List<FlashcardDTO>();
            int id = 1;

            foreach (var card in flashcards)
            {
                flashcardDTOs.Add(new FlashcardDTO
                {
                    SequentialId = id++,
                    Question = card.Question,
                    Answer = card.Answer
                });
            }

            return flashcardDTOs;
        }

        internal static void ShowStudySessions()
        {
            UserInput.ClearDisplay();

            List<StudySessionDTO>? studySessions = DatabaseOperations.GetStudySessionDTOs();

            if (studySessions == null)
            {
                UserInput.WriteError("Unable to obtain database data.");
                UserInput.Continue();
                return;
            }

            else if (studySessions.Count == 0)
            {
                UserInput.WriteError("There are no study sessions to view.");
                UserInput.Continue();
                return;
            }

            TablePrinter.PrintStudySessionsTable(studySessions);
            UserInput.Continue();
        }

        internal static void ManageStacks()
        {
            bool exitToMainMenu = false;

            while (!exitToMainMenu)
            {
                UserInput.ClearDisplay();
                string option = UserInput.GetMenuOption(Menus.Stacks);

                switch (option)
                {
                    case "View All Stacks":
                        ManageStacksController.ViewAllStacks();
                        break;
                    case "Add Stack":
                        ManageStacksController.AddStack();
                        break;
                    case "Remove Stack":
                        ManageStacksController.RemoveStack();
                        break;
                    case "Update Stack":
                        ManageStacksController.UpdateStack();
                        break;
                    case "Manage Flashcards":
                        ManageStacksController.ManageFlashcards();
                        break;
                    case "Exit to Previous Menu":
                        exitToMainMenu = true;
                        break;
                }
            }
        }
    }
}
