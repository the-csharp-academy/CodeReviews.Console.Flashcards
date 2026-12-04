using Flashcards.Data;
using Flashcards.DTOs;

namespace Flashcards.Controllers
{
	public class StacksController
	{
		private readonly DatabaseRepository _repository;
        public StacksController(DatabaseRepository repository)
		{
            _repository = repository;
        }

		public bool CreateStack(string stackName, out string errorMessage)
        {
            errorMessage = string.Empty;

            bool stackExists = _repository.GetAllStacks().Any(s => s.StackName.Equals(stackName, StringComparison.OrdinalIgnoreCase));

            if (stackExists)
            {
                errorMessage = $"A stack with the name '{stackName}' already exists.";
                return false;
            }

            _repository.CreateStack(stackName);
            return true;
        }

        public StackDTO? GetStackByName(string stackName, out string errorMessage)
        {
            errorMessage = string.Empty;

            var stack = _repository.GetStackByName(stackName);

            if (stack == null)
            {
                errorMessage = $"No stack found with the name '{stackName}'.";
                return null;
            }

            return new StackDTO { StackName = stack.StackName };
        }

        public List<StackDTO> GetAllStacks()
        {
            var stacks = _repository.GetAllStacks();
            return stacks.Select(s => new StackDTO { StackName = s.StackName }).ToList();
        }

        public bool UpdateStackName(string oldName, string newName, out string errorMessage)
        {
            errorMessage = string.Empty;

            var existingStack = _repository.GetStackByName(oldName);
            if (existingStack == null)
            {
                errorMessage = $"No stack found with the name '{oldName}'.";
                return false;
            }

            bool newNameExists = _repository.GetAllStacks().Any(s => s.StackName.Equals(newName, StringComparison.OrdinalIgnoreCase));
            if (newNameExists)
            {
                errorMessage = $"A stack with the name '{newName}' already exists.";
                return false;
            }

            _repository.UpdateStackByName(oldName, newName);
            return true;
        }

        public bool DeleteStack(string stackName, out string errorMessage)
        {
            errorMessage = string.Empty;

            var stack = _repository.GetStackByName(stackName);
            if (stack == null)
            {
                errorMessage = $"No stack found with the name '{stackName}'.";
                return false;
            }

            _repository.DeleteStackByName(stackName);
            return true;
        }

        public bool CreateFlashcard(string question, string answer, string stackName, out string errorMessage)
        {
            errorMessage = string.Empty;

            var stack = _repository.GetStackByName(stackName);
            if (stack == null)
            {
                errorMessage = $"No stack found with the name '{stackName}'.";
                return false;
            }

            _repository.CreateFlashCard(question, answer, stackName);
            return true;
        }

        public List<FlashcardDTO> GetFlashcardsByStack(string stackName, out string errorMessage)
        {
            errorMessage = string.Empty;

            var stack = _repository.GetStackByName(stackName);
            if (stack == null)
            {
                errorMessage = $"No stack found with the name '{stackName}'.";
                return new List<FlashcardDTO>();
            }

            var flashcards = _repository.GetAllFlashcardsByStack(stackName);
            return flashcards.Select((card, index)=> new FlashcardDTO { DisplayID = index + 1, Question = card.Question, Answer = card.Answer }).ToList();
        }

        public bool UpdateFlashcard(int displayID, string question, string answer, string stackName, out string errorMessage)
        {
            errorMessage = string.Empty;

            var stack = _repository.GetStackByName(stackName);
            if (stack == null)
            {
                errorMessage = $"No stack found with the name '{stackName}'.";
                return false;
            }

            var flashcards = _repository.GetAllFlashcardsByStack(stack.StackName);

            int index = displayID - 1;

            if (index < 0 || index >= flashcards.Count)
            {
                errorMessage = $"No flashcard found with the display ID '{displayID}' in stack '{stackName}'.";
                return false;
            }

            int realFlashcardId = flashcards[index].FlashcardID;
            _repository.UpdateFlashcardByID(question, answer, realFlashcardId, stackName);
            return true;
        }

        public bool DeleteFlashcard(int displayID, string stackName, out string errorMessage)
        {
            errorMessage = string.Empty;


            var stack = _repository.GetStackByName(stackName);
            if (stack == null)
            {
                errorMessage = $"No stack found with the name '{stackName}'.";
                return false;
            }

            var flashcards = _repository.GetAllFlashcardsByStack(stack.StackName);

            int index = displayID - 1;

            if (index < 0 || index >= flashcards.Count)
            {
                errorMessage = $"No flashcard found with the display ID '{displayID}' in stack '{stackName}'.";
                return false;
            }

            int realFlashcardId = flashcards[index].FlashcardID;
            _repository.DeleteFlashcardByID(realFlashcardId, stackName);
            return true;
        }
    }
}