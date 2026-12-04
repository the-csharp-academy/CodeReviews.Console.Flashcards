namespace Flashcards.Models
{
	public class StudySession
	{
		public int SessionID { get; set; }
		public int StackID { get; set; }
        public int Score { get; set; }
		public DateTime SessionDate { get; set; }
		public string? StackName { get; set; } = string.Empty;
    }
}
