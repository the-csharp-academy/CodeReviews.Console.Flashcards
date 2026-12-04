using Flashcards.UI.Enums;
using Spectre.Console;

namespace Flashcards.Helpers
{
    public static class UserInput
    {
        public static MainMenuOptions GetMainMenuChoice(string prompt = "Select an option:")
        {
            return AnsiConsole.Prompt(new SelectionPrompt<MainMenuOptions>()
                .Title(prompt)
                .AddChoices(Enum.GetValues<MainMenuOptions>())
                .UseConverter(choice => choice switch
                {
                    MainMenuOptions.Study => "Study",
                    MainMenuOptions.ManageStacks => "Manage Stacks",
                    MainMenuOptions.ManageFlashcards => "Manage Flashcards",
                    MainMenuOptions.ViewStudySessions => "View Study Sessions",
                    MainMenuOptions.Exit => "Exit",
                    _ => choice.ToString()
                })
            );
        }

        public static StackMenuOptions GetStackMenuChoice(string prompt = "Select an option:")
        {
            return AnsiConsole.Prompt(new SelectionPrompt<StackMenuOptions>()
                .Title(prompt)
                .AddChoices(Enum.GetValues<StackMenuOptions>())
                .UseConverter(choice => choice switch
                {
                    StackMenuOptions.CreateStack => "Create Stack",
                    StackMenuOptions.UpdateStack => "Edit Stack",
                    StackMenuOptions.ViewStacks => "View Stacks",
                    StackMenuOptions.DeleteStack => "Delete Stack",
                    StackMenuOptions.BackToMainMenu => "Back to Main Menu",
                    _ => choice.ToString()
                })
            );
        }

        public static FlashcardMenuOptions GetFlashcardMenuChoice(string prompt = "Select an option:")
        {
            return AnsiConsole.Prompt(new SelectionPrompt<FlashcardMenuOptions>()
                .Title(prompt)
                .AddChoices(Enum.GetValues<FlashcardMenuOptions>())
                .UseConverter(choice => choice switch
                {
                    FlashcardMenuOptions.ChangeCurrentStack => "Change Current Stack",
                    FlashcardMenuOptions.CreateFlashcard => "Create Flashcard in current stack",
                    FlashcardMenuOptions.ViewFlashcards => "View all Flashcards in current stack",
                    FlashcardMenuOptions.UpdateFlashcard => "Edit Flashcard",
                    FlashcardMenuOptions.DeleteFlashcard => "Delete Flashcard",
                    FlashcardMenuOptions.BackToMainMenu => "Back to Main Menu",
                    _ => choice.ToString()
                })
            );
        }

        public static string GetValidName(string prompt)
        {
            while (true)
            {
                var input = AnsiConsole.Ask<string>(prompt);
                if (Validation.IsValidString(input))
                {
                    return input.Trim();
                }
                AnsiConsole.MarkupLine("[red]Input cannot be empty or contain invalid characters. Please try again.[/]");
            }
        }

        public static (string OldName, string NewName)? GetValidStackRenameInput(string prompt)
        {
            while (true)
            {
                var input = AnsiConsole.Ask<string>(prompt).Trim();

                if (input.Equals("back", StringComparison.OrdinalIgnoreCase))
                    return null;

                var parts = input.Split(',', 2);
                if (parts.Length == 2 &&
                    Validation.IsValidString(parts[0].Trim()) &&
                    Validation.IsValidString(parts[1].Trim()))
                {
                    return (parts[0].Trim(), parts[1].Trim());
                }

                AnsiConsole.MarkupLine(
                    "[red]Enter two names containing only letters, separated by a comma.[/]");
            }
        }

        public static int? GetValidIntInput(string prompt)
        {
            while (true)
            {
                var input = AnsiConsole.Ask<string>(prompt);

                if (input.Equals("back", StringComparison.OrdinalIgnoreCase))
                    return null;

                if (int.TryParse(input, out int result))
                {
                    return result;
                }
                AnsiConsole.MarkupLine("[red]Please enter a valid integer.[/]");
            }
        }

        public static void PressAnyKeyToContinue()
        {
            AnsiConsole.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
