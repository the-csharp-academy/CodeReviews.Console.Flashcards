# Flashcards

Flashcards is a console-based study application for creating flashcard stacks and practicing with them. It provides an interactive terminal menu for studying, managing stacks and flashcards, and reviewing past study sessions.

## Features

- Create, view, rename, and delete flashcard stacks
- Add, view, update, and delete flashcards in a stack
- Study a stack by answering its flashcards in random order
- Receive immediate answer feedback and a score at the end of each session
- Save study scores and dates, then view previous study sessions
- Store application data in SQL Server

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB, or another SQL Server instance configured in `appsettings.json`

## Setup

1. Clone or download the repository:

```bash
git clone <repository-url>
cd Flashcards
```

2. Confirm that the SQL Server connection string in `Flashcards/appsettings.json` points to an available SQL Server instance. The included configuration uses SQL Server LocalDB.

3. Run the application:

```bash
dotnet run --project Flashcards/Flashcards.csproj
```

You can also open `Flashcards.slnx` in Visual Studio and run the project using the start button.

## Configuration

The `ConnectionStrings:DefaultConnection` setting in `Flashcards/appsettings.json` configures the SQL Server connection. The default value targets a LocalDB instance named `FlashcardsDB` and a database named `FlashcardsDB`:

```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Server=(localdb)\\FlashcardsDB;Database=FlashcardsDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Change this connection string if you want to use a different SQL Server instance. On startup, the application creates the configured database and its tables if they do not already exist. The SQL Server account must have permission to create the database and tables.

## How It Works

At startup, the application loads `appsettings.json`, initializes the SQL Server database, and creates the tables for stacks, flashcards, and study sessions when needed.

Use the terminal menu to create a stack and add flashcards, then choose **Study** and select that stack. The application presents every card in a random order, checks each answer without regard to letter casing, and displays the score when the session is complete. It saves the score and session date for later review.

Stacks, flashcards, and study sessions are stored in SQL Server. Deleting a stack also deletes its associated flashcards and study sessions.

Each flashcard contains a question and an answer. Each study session records:

- The stack that was studied
- The number of correct answers
- The date and time of the session

## Development Challenges

- This was my first time using SQL Server and setting up a localDB with it, at first I was a bit lost on how to navigate SQL Server Manager but after a while I understood how you are suposed to use it.
- Figuring out the architecture for the project was also challenging, as I wanted to nail down a clear flow, before I was kinda just making stuff on the go but here I had to study how apps are usually made and how a good flow is setup so that everything was tidy and easy to expand.
- Also learned the best way to make an app is by making it bottom-up, starting with models/data, then going to the controllers that use them and lastly how the data is presented to the user.
- DTOs were also confusing at first as I wasn't really understanding their purpose, but diving a bit deeper I found out its for data safety, so that users cannot interact with sensible data in any way.
- Mapping the IDs of the flashcards to a DisplayID took me a while to figure out as it was quite challenging to understand how exactly I could access that data, but once I understood that the flashcards are retrieved in order of their ID I figured all I had to do was access the index of the wanted flashcard to get the real ID.