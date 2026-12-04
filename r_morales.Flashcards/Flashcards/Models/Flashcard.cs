namespace Flashcards.Models
{
    public class Flashcard
    {
        public int FlashcardID { get; set; }
        public int StackID { get; set; }
        public string? Question { get; set; }
        public string? Answer { get; set; }
    }
}
