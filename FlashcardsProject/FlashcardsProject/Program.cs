using FlashcardsProject.Controllers;

namespace FlashcardsProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var app = new AppController();
            app.Run();
        }
    }
}
