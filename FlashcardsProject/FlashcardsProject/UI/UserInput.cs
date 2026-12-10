using Spectre.Console;
using FlashcardsProject.Enum;
using FlashcardsProject.Models;

namespace FlashcardsProject.UI
{
    internal class UserInput
    {
        internal static string[] MainMenuChoices = ["Start Study Session", "Manage Stacks", "View Study Sessions", "Exit"];
        internal static string[] StackMenuChoices = ["View All Stacks", "Add Stack", "Remove Stack", "Update Stack", "Manage Flashcards", "Exit to Previous Menu"];
        internal static string[] FlashcardMenuChoices = ["Add Flashcard To Stack", "Remove Flashcard", "Update Flashcard", "Exit to Previous Menu"];

        internal static string GetMenuOption(Menus menuType)
        {
            string[] menuChoices = [];

            switch (menuType)
            {
                case Menus.Main:
                    menuChoices = MainMenuChoices;
                    break;
                case Menus.Stacks:
                    menuChoices = StackMenuChoices;
                    break;
                case Menus.Flashcards:
                    menuChoices = FlashcardMenuChoices;
                    break;
            }

            return AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                .Title("[yellow bold]Select an option from the menu:[/]")
                .AddChoices(menuChoices));
        }

        internal static string GetStackName(List<Stack> stacks)
        {
            return AnsiConsole.Prompt(
                new TextPrompt<string>("[white bold]Name:[/] ")
                .Validate(name => !stacks.Any(stack => stack.Name == name)
                ? ValidationResult.Success()
                : ValidationResult.Error("Stack name already exists! Please enter another")));
        }

        internal static Models.Stack GetStack(List<Stack> stacks)
        {
            if (stacks == null || stacks.Count == 0)
            {
                return null;
            }

            int id = AnsiConsole.Prompt(
                new SelectionPrompt<int>()
                .Title("[yellow bold]Select the Id of the stack.[/]")
                .AddChoices(stacks.Select(stack => stack.Id))
                .UseConverter(stackId => $"{stackId}. {Markup.Escape(stacks.First(s => s.Id == stackId).Name)}"));

            return stacks.First(stack => stack.Id == id);
        }

        internal static Flashcard GetFlashcard(List<Flashcard> flashcards, int stackId)
        {
            if (flashcards == null || flashcards.Count == 0)
            {
                return null;
            }

            var filteredFlashcards = flashcards
                .Where(card => card.StackId == stackId);

            var cardMap = new Dictionary<int, Flashcard>();
            int sequentialId = 1;

            foreach (var card in filteredFlashcards)
            {
                cardMap.Add(sequentialId++, card);
            }

            int cardId = AnsiConsole.Prompt(
                new SelectionPrompt<int>()
                .Title("[yellow bold]Select the Id of the flashcard:[/]")
                .AddChoices(cardMap.Keys)
                .UseConverter(id => $"{id}. {Markup.Escape(cardMap[id].Question)}"));

            return cardMap[cardId];
        }

        internal static string AskQuestionsUI(string question, int questionNumber)
        {
            WriteMessage($"Question {questionNumber}: {question}");
            return AnsiConsole.Prompt(
                new TextPrompt<string>("[white bold]Answer:[/] ")).Trim();
        }

        internal static string GetQuestion()
        {
            return AnsiConsole.Prompt(
                new TextPrompt<string>("[white bold]Question:[/] "));
        }

        internal static string GetAnswer()
        {
            return AnsiConsole.Prompt(
                new TextPrompt<string>("[white bold]Answer:[/] "));
        }

        internal static void PrintFiglet()
        {
            var figlet = new FigletText("Flashcards Study App")
                    .Color(Color.Blue1);

            AnsiConsole.Write(figlet);
        }

        internal static void Continue()
        {
            AnsiConsole.MarkupLine("[grey]Press 'Enter' to continue.[/]");
            Console.ReadKey();
        }

        internal static void ClearDisplay()
        {
            AnsiConsole.Clear();
        }

        internal static void WriteMessage(string message)
        {
            AnsiConsole.MarkupLine($"[white bold]{Markup.Escape(message)}[/]");
        }

        internal static void WriteError(string message)
        {
            AnsiConsole.MarkupLine($"[red italic]{Markup.Escape(message)}[/]");
        }

        internal static bool Confirm(string message)
        {
            return AnsiConsole.Confirm($"{Markup.Escape(message)}");
        }
    }
}
