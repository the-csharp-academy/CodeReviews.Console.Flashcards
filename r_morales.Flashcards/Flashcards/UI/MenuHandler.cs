using Flashcards.Controllers;
using Flashcards.DTOs;
using Flashcards.Helpers;
using Flashcards.UI.Enums;
using Spectre.Console;

namespace Flashcards.UI
{
    public class MenuHandler
    {
        private readonly StacksController _stacksController;
        private readonly SessionController _sessionController;

        public MenuHandler(StacksController stacksController, SessionController sessionController)
        {
            _stacksController = stacksController;
            _sessionController = sessionController;
        }

        public void ShowMenu()
        {
            bool isRunning = true;

            while (isRunning)
            {
                switch (UserInput.GetMainMenuChoice())
                {
                    case MainMenuOptions.Study:
                        StudyMenu();
                        break;
                    case MainMenuOptions.ManageStacks:
                        ManageStacksMenu();
                        break;
                    case MainMenuOptions.ManageFlashcards:
                        ManageFlashcardsMenu();
                        break;
                    case MainMenuOptions.ViewStudySessions:
                        ViewStudySessionsMenu();
                        break;
                    case MainMenuOptions.Exit:
                        AnsiConsole.MarkupLine("[green]Exiting the application. Goodbye![/]");
                        isRunning = false;
                        break;
                }
            }
        }

        private void StudyMenu()
        {
            AnsiConsole.Clear();
            if (!ShowStacksTable())
            {
                return;
            }

            string? selectedStack = string.Empty;
            bool validInput = false;
            while (!validInput)
            {
                string input = UserInput.GetValidName("Enter the name of the stack you want to study, or 'back' to return to the main menu:");

                if (input.Equals("back", StringComparison.OrdinalIgnoreCase))
                {
                    AnsiConsole.Clear();
                    return;
                }

                selectedStack = _stacksController.GetStackByName(input, out string errorMessage)?.StackName;

                if (!string.IsNullOrEmpty(errorMessage))
                {
                    AnsiConsole.MarkupLine($"[red]{errorMessage}[/]");
                }
                else
                {
                    AnsiConsole.Clear();
                    validInput = true;
                }
            }

            var flashcards = _stacksController.GetFlashcardsByStack(selectedStack, out string flashcardErrorMessage);

            if (!string.IsNullOrEmpty(flashcardErrorMessage))
            {
                AnsiConsole.MarkupLine($"[red]{flashcardErrorMessage}[/]");
                return;
            }
            else if (flashcards.Count == 0)
            {
                AnsiConsole.MarkupLine($"[yellow]No flashcards found in stack '{selectedStack}'. Please create flashcards first.[/]");
                return;
            }

            var random = new Random();
            List<FlashcardDTO> studiedFlashcards = new List<FlashcardDTO>();

            string feedbackMessage = string.Empty;
            int score = 0;
            while (flashcards.Count > 0)
            {
                AnsiConsole.Clear();
                var table = new Table();
                table.AddColumn("Question");
                table.AddColumn("Answer");

                if (studiedFlashcards.Count > 0)
                {
                    foreach (var studied in studiedFlashcards)
                    {
                        table.AddRow(studied.Question, studied.Answer);
                    }
                }

                int randomIndex = random.Next(flashcards.Count);

                table.AddRow(flashcards[randomIndex].Question);
                AnsiConsole.Write(table);

                AnsiConsole.MarkupLine(feedbackMessage);

                string input = UserInput.GetValidName("Enter the answer to the flashcard");

                if (input.Equals(flashcards[randomIndex].Answer, StringComparison.OrdinalIgnoreCase))
                {
                    feedbackMessage = "[green]Correct![/]";
                    score++;
                }
                else
                {
                    feedbackMessage = $"[red]Incorrect. The correct answer is: {flashcards[randomIndex].Answer}[/]";
                }

                studiedFlashcards.Add(flashcards[randomIndex]);
                flashcards.RemoveAt(randomIndex);
            }

            AnsiConsole.MarkupLine($"[blue]Study session completed! Your score: {score}/{studiedFlashcards.Count}[/]");
            _sessionController.CreateStudySession(selectedStack, score, DateTime.Now, out string sessionErrorMessage);
            UserInput.PressAnyKeyToContinue();
        }

        private void ViewStudySessionsMenu()
        {
            var studySessions = _sessionController.GetAllStudySessions();

            if (studySessions.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]No study sessions found.[/]");
                UserInput.PressAnyKeyToContinue();
                return;
            }

            Table table = new Table();
            table.AddColumn("Stack Name");
            table.AddColumn("Score");
            table.AddColumn("Date");

            foreach (var session in studySessions)
            {
                table.AddRow(session.StackName, session.Score.ToString(), session.SessionDate.ToString("g"));
            }

            AnsiConsole.Write(table);

            UserInput.PressAnyKeyToContinue();
        }

        private void ManageStacksMenu()
        {
            AnsiConsole.Clear();

            while (true)
            {
                switch (UserInput.GetStackMenuChoice())
                {
                    case StackMenuOptions.CreateStack:
                        CreateStackMenu();
                        break;
                    case StackMenuOptions.UpdateStack:
                        UpdateStackMenu();
                        break;
                    case StackMenuOptions.ViewStacks:
                        ViewStacksMenu();
                        break;
                    case StackMenuOptions.DeleteStack:
                        DeleteStackMenu();
                        break;
                    case StackMenuOptions.BackToMainMenu:
                        AnsiConsole.Clear();
                        return;
                }
            }
        }

        private void CreateStackMenu()
        {
            while (true)
            {
                string stackname = UserInput.GetValidName("Enter the name of the new stack:");
                if (!_stacksController.CreateStack(stackname, out string errorMessage))
                {
                    AnsiConsole.MarkupLine($"[red]{errorMessage}[/]");
                }
                else
                {
                    AnsiConsole.Clear();
                    AnsiConsole.MarkupLine($"[green]Stack '{stackname}' created successfully![/]");
                    return;
                }
            }
        }

        private void UpdateStackMenu()
        {
            if (!ShowStacksTable())
            {
                return;
            }

            while (true)
            {
                var rename = UserInput.GetValidStackRenameInput("Enter the name of the stack you want to modify and new name, separated by a comma, or 'back':");

                if (rename == null)
                {
                    AnsiConsole.Clear();
                    return;
                }

                string oldName = rename.Value.OldName;
                string newName = rename.Value.NewName;

                if (!_stacksController.UpdateStackName(oldName, newName, out string errorMessage))
                {
                    AnsiConsole.MarkupLine($"[red]{errorMessage}[/]");
                }
                else
                {
                    AnsiConsole.Clear();
                    AnsiConsole.MarkupLine($"[green]Stack '{oldName}' updated to '{newName}' successfully![/]");
                    return;
                }
            }
        }

        private void ViewStacksMenu()
        {
            if (!ShowStacksTable())
            {
                return;
            }

            UserInput.PressAnyKeyToContinue();
        }

        private void DeleteStackMenu()
        {
            if (!ShowStacksTable())
            {
                return;
            }

            while (true)
            {
                string stackname = UserInput.GetValidName("Enter the name of the stack to delete, or 'back' to return:");
                if (stackname.Equals("back", StringComparison.OrdinalIgnoreCase))
                {
                    AnsiConsole.Clear();
                    return;
                }
                if (!_stacksController.DeleteStack(stackname, out string errorMessage))
                {
                    AnsiConsole.MarkupLine($"[red]{errorMessage}[/]");
                }
                else
                {
                    AnsiConsole.Clear();
                    AnsiConsole.MarkupLine($"[green]Stack '{stackname}' deleted successfully![/]");
                    return;
                }
            }
        }

        private bool ShowStacksTable()
        {
            var stacks = _stacksController.GetAllStacks();

            if (stacks.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No stacks available to update. Please create a stack first.[/]");
                return false;
            }

            var table = new Table();
            table.AddColumn("Available Stacks");

            foreach (var stack in stacks)
            {
                table.AddRow(stack.StackName);
            }

            AnsiConsole.Write(table);
            return true;
        }

        private void ManageFlashcardsMenu()
        {
            if (!ShowStacksTable())
            {
                return;
            }


            bool validInput = false;
            string? selectedStackName = string.Empty;
            while (!validInput)
            {
                string input = UserInput.GetValidName("Enter the name of the stack you want to manage flashcards for, or 'back' to return:");
                if (input.Equals("back", StringComparison.OrdinalIgnoreCase))
                {
                    AnsiConsole.Clear();
                    return;
                }

                selectedStackName = _stacksController.GetStackByName(input, out string errorMessage)?.StackName;

                if (selectedStackName == null)
                {
                    AnsiConsole.MarkupLine($"[red]{errorMessage}[/]");
                }
                else
                {
                    validInput = true;
                }
            }

            AnsiConsole.Clear();
            AnsiConsole.MarkupLine($"[green]Managing flashcards for stack: '{selectedStackName}'[/]");

            while (true)
            {
                switch (UserInput.GetFlashcardMenuChoice())
                {
                    case FlashcardMenuOptions.ChangeCurrentStack:
                        string? newStack = ChangeCurrentStackMenu();
                        if (newStack == null)
                        {
                            AnsiConsole.Clear();
                            AnsiConsole.MarkupLine($"[green]Managing flashcards for stack: '{selectedStackName}'[/]");
                            break;
                        }
                        selectedStackName = newStack;
                        AnsiConsole.MarkupLine($"[green]Managing flashcards for stack: '{selectedStackName}'[/]");
                        break;
                    case FlashcardMenuOptions.CreateFlashcard:
                        CreateFlashcardMenu(selectedStackName);
                        break;
                    case FlashcardMenuOptions.UpdateFlashcard:
                        UpdateFlashcardMenu(selectedStackName);
                        break;
                    case FlashcardMenuOptions.ViewFlashcards:
                        ViewFlashcardsMenu(selectedStackName);
                        break;
                    case FlashcardMenuOptions.DeleteFlashcard:
                        DeleteFlashcardMenu(selectedStackName);
                        break;
                    case FlashcardMenuOptions.BackToMainMenu:
                        AnsiConsole.Clear();
                        return;
                }
            }
        }

        private string? ChangeCurrentStackMenu()
        {
            ShowStacksTable();
            string? selectedStack;
            while (true)
            {
                string input = UserInput.GetValidName("Enter the name of the stack you want to manage flashcards for, or 'back' to return:");
                if (input.Equals("back", StringComparison.OrdinalIgnoreCase))
                {
                    AnsiConsole.Clear();
                    return null;
                }

                selectedStack = _stacksController.GetStackByName(input, out string errorMessage)?.StackName;

                if (selectedStack == null)
                {
                    AnsiConsole.MarkupLine($"[red]{errorMessage}[/]");
                }
                else
                {
                    AnsiConsole.Clear();
                    return selectedStack;
                }
            }
        }

        private void CreateFlashcardMenu(string stackName)
        {
            while (true)
            {
                string input = UserInput.GetValidName("Enter the question for the new flashcard, or 'back' to return:");
                if (input.Equals("back", StringComparison.OrdinalIgnoreCase))
                {
                    AnsiConsole.Clear();
                    return;
                }

                string question = input;
                string answer = UserInput.GetValidName("Enter the answer for the new flashcard:");

                if (!_stacksController.CreateFlashcard(question, answer, stackName, out string errorMessage))
                {
                    AnsiConsole.MarkupLine($"[red]{errorMessage}[/]");
                }
                else
                {
                    AnsiConsole.Clear();
                    AnsiConsole.MarkupLine($"[green]Flashcard created successfully![/]");
                    return;
                }
            }
        }

        private void UpdateFlashcardMenu(string stackName)
        {
            AnsiConsole.Clear();
            if (!ShowFlashcardsTable(stackName))
            {
                return;
            }

            while (true)
            {
                int? input = UserInput.GetValidIntInput("Enter the ID of the flashcard to update, or 'back' to return:");
                if (input == null)
                {
                    AnsiConsole.Clear();
                    return;
                }

                string question = UserInput.GetValidName("Enter the new question for the flashcard:");
                string answer = UserInput.GetValidName("Enter the new answer for the flashcard:");

                _stacksController.UpdateFlashcard(input.Value, question, answer, stackName, out string errorMessage);

                if (!string.IsNullOrEmpty(errorMessage))
                {
                    AnsiConsole.MarkupLine($"[red]{errorMessage}[/]");
                }
                else
                {
                    AnsiConsole.Clear();
                    AnsiConsole.MarkupLine($"[green]Flashcard updated successfully![/]");
                    return;
                }
            }
        }

        private void ViewFlashcardsMenu(string stackName)
        {
            AnsiConsole.Clear();
            if (!ShowFlashcardsTable(stackName))
            {
                return;
            }

            UserInput.PressAnyKeyToContinue();
        }

        private bool ShowFlashcardsTable(string stackName)
        {
            var flashcards = _stacksController.GetFlashcardsByStack(stackName, out string errorMessage);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                AnsiConsole.MarkupLine($"[red]{errorMessage}[/]");
                return false;
            }
            else if (flashcards.Count == 0)
            {
                AnsiConsole.MarkupLine($"[yellow]No flashcards found in stack '{stackName}'.[/]");
                return false;
            }

            Table table = new Table();
            table.AddColumn("ID");
            table.AddColumn("Question");
            table.AddColumn("Answer");

            foreach (var flashcard in flashcards)
            {
                table.AddRow(flashcard.DisplayID.ToString(), flashcard.Question, flashcard.Answer);
            }

            AnsiConsole.Write(table);

            return true;
        }

        private void DeleteFlashcardMenu(string stackName)
        {
            AnsiConsole.Clear();
            if (!ShowFlashcardsTable(stackName))
            {
                return;
            }

            while (true)
            {
                int? input = UserInput.GetValidIntInput("Enter the ID of the flashcard to delete, or 'back' to return:");
                if (input == null)
                {
                    AnsiConsole.Clear();
                    return;
                }

                _stacksController.DeleteFlashcard(input.Value, stackName, out string errorMessage);

                if (!string.IsNullOrEmpty(errorMessage))
                {
                    AnsiConsole.MarkupLine($"[red]{errorMessage}[/]");
                }
                else
                {
                    AnsiConsole.Clear();
                    AnsiConsole.MarkupLine($"[green]Flashcard deleted successfully![/]");
                    return;
                }
            }
        }
    }
}