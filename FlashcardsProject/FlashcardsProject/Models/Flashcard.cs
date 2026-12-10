namespace FlashcardsProject.Models
{
    internal class Flashcard
    {
        public int Id { get; init; }
        public int StackId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }
}
