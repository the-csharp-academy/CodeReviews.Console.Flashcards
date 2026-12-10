using FlashcardsProject.Enum;
using FlashcardsProject.UI;
using FlashcardsProject.Models;
using FlashcardsProject.Data;

namespace FlashcardsProject.Controllers
{
    internal class ManageStacksController
    {
        internal static List<Stack> Stacks = DatabaseOperations.GetStacks() ?? new List<Stack>();

        private static void UpdateStacksList()
        {
            Stacks = DatabaseOperations.GetStacks() ?? new List<Stack>();
        }

        internal static void ViewAllStacks()
        {
            var stacks = DatabaseOperations.GetStacks();

            if (stacks == null)
            {
                UserInput.WriteError("Unable to get database data.");
                UserInput.Continue();
                return;
            }
            else if (stacks.Count == 0)
            {
                UserInput.WriteError("There are no stacks to view.");
                UserInput.Continue();
                return;
            }
            
            TablePrinter.PrintStacksTable(stacks);
            UserInput.Continue();
        }

        internal static void AddStack()
        {
            string stackName = UserInput.GetStackName(Stacks);

            if (!UserInput.Confirm("Would you like to add this stack to the database?"))
            {
                UserInput.WriteMessage("Stack was not added!");
                UserInput.Continue();
                return;
            }

            Stack newStack = new Stack
            {
                Name = stackName
            };

            if (!DatabaseOperations.AddNewStack(newStack))
            {
                UserInput.WriteError("Unable to complete database operation.");
                UserInput.Continue();
                return;
            }

            UpdateStacksList();
            UserInput.WriteMessage("Stack added!");
            UserInput.Continue();
        }

        internal static void RemoveStack()
        {
            if (Stacks == null || Stacks.Count == 0)
            {
                UserInput.WriteError("There are no stacks to remove.");
                UserInput.Continue();
                return;
            }

            Stack stackToRemove = UserInput.GetStack(Stacks);

            if (stackToRemove == null)
            {
                UserInput.WriteError("Unable to complete database operation.");
                UserInput.Continue();
                return;
            }

            if (!UserInput.Confirm("Are you sure you wish to remove this stack from the database?"))
            {
                UserInput.WriteMessage("Stack was not removed.");
                UserInput.Continue();
                return;
            }

            if (!DatabaseOperations.RemoveSelectedStack(stackToRemove))
            {
                UserInput.WriteError("Unable to complete database operation.");
                UserInput.Continue();
                return;
            }
            UpdateStacksList();
            UserInput.WriteMessage("Stack was removed.");
            UserInput.Continue();
        }

        internal static void UpdateStack()
        {
            if (Stacks == null || Stacks.Count == 0)
            {
                UserInput.WriteError("There are no stacks to update.");
                UserInput.Continue();
                return;
            }

            Stack stackToUpdate = UserInput.GetStack(Stacks);

            if (stackToUpdate == null)
            {
                UserInput.WriteError("Unable to complete database operation.");
                UserInput.Continue();
                return;
            }

            string newStackName = UserInput.GetStackName(Stacks);

            if (!UserInput.Confirm("Are you sure you wish to update this stack?"))
            {
                UserInput.WriteMessage("Stack was not updated.");
                UserInput.Continue();
                return;
            }

            Stack updatedStack = new Stack
            {
                Name = newStackName
            };

            if (!DatabaseOperations.UpdateSelectedStack(stackToUpdate, updatedStack))
            {
                UserInput.WriteError("Unable to complete database operation.");
                UserInput.Continue();
                return;
            }
            UpdateStacksList();
            UserInput.WriteMessage("Stack was updated.");
            UserInput.Continue();
        }

        internal static void ManageFlashcards()
        {
            if (Stacks == null || Stacks.Count == 0)
            {
                UserInput.WriteError("There are no stacks to manage flashcards for.");
                UserInput.Continue();
                return;
            }

            UserInput.WriteMessage("Select the stack to manage its flashcards:");
            Stack stackToManage = UserInput.GetStack(Stacks);

            if (stackToManage == null)
            {
                UserInput.WriteError("Unable to complete database operation.");
                UserInput.Continue();
                return;
            }

            bool exitToMainMenu = false;

            while (!exitToMainMenu)
            {
                UserInput.ClearDisplay();
                string option = UserInput.GetMenuOption(Menus.Flashcards);

                switch (option)
                {
                    case "Add Flashcard To Stack":
                        ManageFlashcardsController.AddFlashcard(stackToManage);
                        break;
                    case "Remove Flashcard":
                        ManageFlashcardsController.RemoveFlashcard(stackToManage);
                        break;
                    case "Update Flashcard":
                        ManageFlashcardsController.UpdateFlashcard(stackToManage);
                        break;
                    case "Exit to Previous Menu":
                        exitToMainMenu = true;
                        break;
                }
            }
        }
    }
}
