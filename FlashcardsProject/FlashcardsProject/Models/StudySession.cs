namespace FlashcardsProject.Models
{
    internal class StudySession
    {
        public int Id { get; init; }
        public int StackId { get; set; }
        public DateTime Date { get; set; }
        public int Score { get; set; }
    }
}
