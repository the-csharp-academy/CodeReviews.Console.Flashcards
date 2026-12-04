namespace Flashcards.Helpers
{
	public static class Validation
    {
		public static bool IsValidString(string? input)
		{
			return !string.IsNullOrWhiteSpace(input) && input.Trim().All(c => char.IsLetter(c));
		}
	}
}