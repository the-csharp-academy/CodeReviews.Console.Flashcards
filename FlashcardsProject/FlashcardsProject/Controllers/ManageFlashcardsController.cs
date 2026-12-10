using FlashcardsProject.UI;
using FlashcardsProject.Models;
using FlashcardsProject.Data;

namespace FlashcardsProject.Controllers
{
    internal class ManageFlashcardsController
    {
        internal static List<Flashcard> Flashcards = DatabaseOperations.GetFlashcards() ?? new List<Flashcard>();

        private static void UpdateFlaschcardList()
        {

                Flashcards = DatabaseOperations.GetFlashcards() ?? new List<Flashcard>();
        }

        internal static void AddFlashcard(Stack stackToManage)
        {
            UserInput.WriteMessage(stackToManage.Name);
            string question = UserInput.GetQuestion();
            string answer = UserInput.GetAnswer();

            if (!UserInput.Confirm($"Would you like to add this flashcard to stack {stackToManage.Id}({stackToManage.Name})?"))
            {
                UserInput.WriteMessage("Flashcard was not added to the stack.");
                UserInput.Continue();
                return;
            }

            Flashcard newFlashcard = new Flashcard
            {
                StackId = stackToManage.Id,
                Question = question,
                Answer = answer
            };

            if (!DatabaseOperations.AddFlashcardToStack(stackToManage.Id, newFlashcard))
            {
                UserInput.WriteError("Unable to complete database operation.");
                UserInput.Continue();
                return;
            }

            UpdateFlaschcardList();
            UserInput.WriteMessage("Flashcard was added to the stack.");
            UserInput.Continue();
        }

        internal static void RemoveFlashcard(Stack stackToManage)
        {
            if (!Flashcards.Any(card => card.StackId == stackToManage.Id))
            {
                UserInput.WriteError("There is no flashcard in this stack to remove.");
                UserInput.Continue();
                return;
            }

            Flashcard cardToRemove = UserInput.GetFlashcard(Flashcards, stackToManage.Id);

            if (cardToRemove == null)
            {
                UserInput.WriteError("Unable to complete database operation.");
                UserInput.Continue();
                return;
            }

            if (!UserInput.Confirm($"Would you like to remove flashcard {cardToRemove.Id} ({cardToRemove.Question})?"))
            {
                UserInput.WriteMessage("Flashcard was not removed.");
                UserInput.Continue();
                return;
            }

            if (!DatabaseOperations.RemoveSelectedFlashcard(cardToRemove.Id))
            {
                UserInput.WriteError("Unable to complete database operation.");
                UserInput.Continue();
                return;
            }

            UpdateFlaschcardList();
            UserInput.WriteMessage("Flashcard was removed.");
            UserInput.Continue();
        }

        internal static void UpdateFlashcard(Stack stackToManage)
        {
            if (!Flashcards.Any(card => card.StackId == stackToManage.Id))
            {
                UserInput.WriteError("There is no flashcard in this stack to update.");
                UserInput.Continue();
                return;
            }
            Flashcard cardToUpdate = UserInput.GetFlashcard(Flashcards, stackToManage.Id);

            if (cardToUpdate == null)
            {
                UserInput.WriteError("Unable to complete database operation.");
                UserInput.Continue();
                return;
            }

            Flashcard updatedFlashcard = GetUpdatedFlashcard(stackToManage, cardToUpdate);

            if (!UserInput.Confirm($"Would you like to update flashcard {cardToUpdate.Id} ({cardToUpdate.Question})?"))
            {
                UserInput.WriteMessage("Flashcard was not updated.");
                UserInput.Continue();
                return;
            }

            if (!DatabaseOperations.UpdateSelectedFlashcard(cardToUpdate.Id, updatedFlashcard))
            {
                UserInput.WriteError("Unable to complete database operation.");
                UserInput.Continue();
                return;
            }

            UpdateFlaschcardList();
            UserInput.WriteMessage("Flashcard was updated.");
            UserInput.Continue();
        }

        private static Flashcard GetUpdatedFlashcard(Stack stackToManage, Flashcard cardToUpdate)
        {
            UserInput.WriteMessage(stackToManage.Name);
            string updatedQuestion = UserInput.GetQuestion();
            string updatedAnswer = UserInput.GetAnswer();

            return new Flashcard
            {
                Id = cardToUpdate.Id,
                StackId = cardToUpdate.StackId,
                Question = updatedQuestion,
                Answer = updatedAnswer
            };
        }
    }
}
