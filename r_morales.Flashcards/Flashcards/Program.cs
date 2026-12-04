using Flashcards.Controllers;
using Flashcards.Data;
using Flashcards.UI;
using Microsoft.Extensions.Configuration;

IConfiguration config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

string connectionString = config.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not found.");

var databaseRepository = new DatabaseRepository(connectionString);
databaseRepository.InitializeDatabase();

var stacksController = new StacksController(databaseRepository);
var sessionController = new SessionController(databaseRepository, stacksController);
var menuHandler = new MenuHandler(stacksController, sessionController);

menuHandler.ShowMenu();