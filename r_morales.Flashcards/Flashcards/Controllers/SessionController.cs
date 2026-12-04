using Flashcards.Data;
using Flashcards.DTOs;

namespace Flashcards.Controllers
{
	public class SessionController
	{
		private readonly DatabaseRepository _repository;
        private readonly StacksController _stacksController;
        public SessionController(DatabaseRepository repository, StacksController stacksController)
		{
            _repository = repository;
            _stacksController = stacksController;
        }

		public bool CreateStudySession(string stackName, int score, DateTime dateTime, out string errorMessage)
        {
            errorMessage = string.Empty;

            var stack = _stacksController.GetStackByName(stackName, out errorMessage);
            if (stack == null)
            {
                errorMessage = $"Stack '{stackName}' does not exist.";
                return false;
            }

            _repository.CreateStudySession(stackName, score, dateTime);
            return true;
        }

        public List<StudySessionDTO> GetAllStudySessions()
        {
            var studySessions = _repository.GetAllStudySessions();
            return studySessions.Select(s => new StudySessionDTO
            {
                StackName = _repository.GetStackByID(s.StackID).StackName,
                Score = s.Score,
                SessionDate = s.SessionDate
            }).ToList();
        }
    }
}