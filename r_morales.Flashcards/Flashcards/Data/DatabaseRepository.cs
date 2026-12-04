using Dapper;
using Flashcards.Models;
using Microsoft.Data.SqlClient;
using Spectre.Console;

namespace Flashcards.Data
{
    public class DatabaseRepository
    {
        private readonly string connectionString;

        public DatabaseRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public void InitializeDatabase()
        {
            try
            {
                var builder = new SqlConnectionStringBuilder(connectionString);
                string targetDbName = builder.InitialCatalog;
                builder.InitialCatalog = "master";

                using (var masterConnection = new SqlConnection(builder.ConnectionString))
                {
                    string createDbSql = $@"
                IF DB_ID(N'{targetDbName}') IS NULL
                BEGIN
                    CREATE DATABASE [{targetDbName}];
                END";
                    masterConnection.Execute(createDbSql);
                }

                using (var dbConnection = new SqlConnection(connectionString))
                {
                    string createTablesSql = @$"
                IF OBJECT_ID(N'dbo.{TableNames.Stacks}', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.{TableNames.Stacks} (
                        StackID INT IDENTITY(1,1) PRIMARY KEY,
                        Name NVARCHAR(100) NOT NULL UNIQUE
                    );
                END;
                
                IF OBJECT_ID(N'dbo.{TableNames.Flashcards}', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.{TableNames.Flashcards} (
                        FlashcardID INT IDENTITY(1,1) PRIMARY KEY,
                        StackID INT NOT NULL,
                        Front NVARCHAR(500) NOT NULL,
                        Back NVARCHAR(500) NOT NULL,
                        CONSTRAINT FK_{TableNames.Flashcards}_{TableNames.Stacks} FOREIGN KEY (StackID)
                            REFERENCES dbo.{TableNames.Stacks}(StackID)
                            ON DELETE CASCADE
                    );
                END;
                
                IF OBJECT_ID(N'dbo.{TableNames.StudySessions}', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.{TableNames.StudySessions} (
                        SessionID INT IDENTITY(1,1) PRIMARY KEY,
                        StackID INT NOT NULL,
                        SessionDate DATETIME2 NOT NULL DEFAULT GETDATE(),
                        Score INT NOT NULL,
                        CONSTRAINT FK_{TableNames.StudySessions}_{TableNames.Stacks} FOREIGN KEY (StackID)
                            REFERENCES dbo.{TableNames.Stacks}(StackID)
                            ON DELETE CASCADE
                    );
                END;";

                    dbConnection.Execute(createTablesSql);
                }
            }
            catch (SqlException ex)
            {
                AnsiConsole.WriteException(ex);
            }
        }

        public void CreateStack(string stackName)
        {
            try
            {
                using (var dbConnection = new SqlConnection(connectionString))
                {
                    string insertStackSql = $@"
                    INSERT INTO dbo.{TableNames.Stacks} (Name)
                    VALUES (@StackName);";
                    dbConnection.Execute(insertStackSql, new { StackName = stackName });
                }
            }
            catch (SqlException ex)
            {
                AnsiConsole.WriteException(ex);
            }
        }

        public List<Stack>? GetAllStacks()
        {
            try
            {
                using (var dbConnection = new SqlConnection(connectionString))
                {
                    string selectStacksSql = $"SELECT StackID, Name AS StackName FROM dbo.{TableNames.Stacks} ORDER BY StackID ASC;";
                    return dbConnection.Query<Stack>(selectStacksSql).ToList();
                }
            }
            catch (SqlException ex)
            {
                AnsiConsole.WriteException(ex);
                return new List<Stack>();
            }
        }

        public Stack? GetStackByID(int stackID)
        {
            try
            {
                using (var dbConnection = new SqlConnection(connectionString))
                {
                    string selectStackSql = $"SELECT StackID, Name AS StackName FROM dbo.{TableNames.Stacks} WHERE StackID = @StackID;";
                    return dbConnection.QueryFirstOrDefault<Stack>(selectStackSql, new { StackID = stackID });
                }
            }
            catch (SqlException ex)
            {
                AnsiConsole.WriteException(ex);
                return null;
            }
        }

        public Stack? GetStackByName(string stackName)
        {
            try
            {
                using (var dbConnection = new SqlConnection(connectionString))
                {
                    string selectStackSql = $"SELECT StackID, Name AS StackName FROM dbo.{TableNames.Stacks} WHERE Name = @StackName;";
                    return dbConnection.QueryFirstOrDefault<Stack>(selectStackSql, new { StackName = stackName });
                }
            }
            catch (SqlException ex)
            {
                AnsiConsole.WriteException(ex);
                return null;
            }
        }

        public void UpdateStackByName(string oldStackName, string newStackName)
        {
            try
            {
                using (var dbConnection = new SqlConnection(connectionString))
                {
                    string updateStackSql = $"UPDATE dbo.{TableNames.Stacks} SET Name = @NewStackName WHERE Name = @OldStackName;";
                    dbConnection.Execute(updateStackSql, new { NewStackName = newStackName, OldStackName = oldStackName });
                }
            }
            catch (SqlException ex)
            {
                AnsiConsole.WriteException(ex);
            }
        }

        public void DeleteStackByName(string stackName)
        {
            try
            {
                using (var dbConnection = new SqlConnection(connectionString))
                {
                    string deleteStackSql = $"DELETE FROM dbo.{TableNames.Stacks} WHERE Name = @StackName;";
                    dbConnection.Execute(deleteStackSql, new { StackName = stackName });
                }
            }
            catch (SqlException ex)
            {
                AnsiConsole.WriteException(ex);
            }
        }

        public void CreateFlashCard(string question, string answer, string stackName)
        {
            try
            {
                using (var dbConnection = new SqlConnection(connectionString))
                {
                    string insertFlashcardSql = $@"
                    INSERT INTO dbo.{TableNames.Flashcards} (StackID, Front, Back)
                    VALUES (
                        (SELECT StackID FROM dbo.{TableNames.Stacks} WHERE Name = @StackName),
                        @Front,
                        @Back
                    );";
                    dbConnection.Execute(insertFlashcardSql, new { StackName = stackName, Front = question, Back = answer });
                }
            }
            catch (SqlException ex)
            {
                AnsiConsole.WriteException(ex);
            }
        }

        public List<Flashcard>? GetAllFlashcardsByStack(string stackName)
        {
            try
            {
                using (var dbConnection = new SqlConnection(connectionString))
                {
                    string selectFlashcardsSql = $@"
                    SELECT f.FlashcardID, f.StackID, f.Front AS Question, f.Back AS Answer
                    FROM dbo.{TableNames.Flashcards} f
                    INNER JOIN dbo.{TableNames.Stacks} s ON f.StackID = s.StackID
                    WHERE s.Name = @StackName
                    ORDER BY f.FlashcardID ASC;";
                    return dbConnection.Query<Flashcard>(selectFlashcardsSql, new { StackName = stackName }).ToList();
                }
            }
            catch (SqlException ex)
            {
                AnsiConsole.WriteException(ex);
                return new List<Flashcard>();
            }
        }

        public void UpdateFlashcardByID(string question, string answer, int flashcardID, string stackName)
        {
            try
            {
                using (var dbConnection = new SqlConnection(connectionString))
                {
                    string updateFlashcardSql = $@"
                    UPDATE dbo.{TableNames.Flashcards}
                    SET Front = @NewFront, Back = @NewBack
                    WHERE FlashcardID = @FlashcardID AND StackID = (SELECT StackID FROM dbo.{TableNames.Stacks} WHERE Name = @StackName);";
                    dbConnection.Execute(updateFlashcardSql, new { NewFront = question, NewBack = answer, FlashcardID = flashcardID, StackName = stackName });
                }
            }
            catch (SqlException ex)
            {
                AnsiConsole.WriteException(ex);
            }
        }

        public void DeleteFlashcardByID(int flashcardID, string stackName)
        {
            try
            {
                using (var dbConnection = new SqlConnection(connectionString))
                {
                    string deleteFlashcardSql = $@"
                    DELETE FROM dbo.{TableNames.Flashcards}
                    WHERE FlashcardID = @FlashcardID AND StackID = (SELECT StackID FROM dbo.{TableNames.Stacks} WHERE Name = @StackName);";
                    dbConnection.Execute(deleteFlashcardSql, new { FlashcardID = flashcardID, StackName = stackName });
                }
            }
            catch (SqlException ex)
            {
                AnsiConsole.WriteException(ex);
            }
        }

        public void CreateStudySession(string stackName, int score, DateTime date)
        {
            try
            {
                using (var dbConnection = new SqlConnection(connectionString))
                {
                    string insertStudySessionSql = $@"
                    INSERT INTO dbo.{TableNames.StudySessions} (StackID, Score, SessionDate)
                    VALUES ((SELECT StackID FROM dbo.{TableNames.Stacks} WHERE Name = @StackName), @Score, @Date);";
                    dbConnection.Execute(insertStudySessionSql, new { StackName = stackName, Score = score, Date = date });
                }
            }
            catch (SqlException ex)
            {
                AnsiConsole.WriteException(ex);
            }
        }

        public List<StudySession> GetAllStudySessions()
        {
            try
            {
                using (var dbConnection = new SqlConnection(connectionString))
                {
                    string selectStudySessionsSql = $@"
                    SELECT ss.SessionID, ss.StackID, ss.Score, ss.SessionDate, s.Name AS StackName FROM dbo.{TableNames.StudySessions} ss
                    INNER JOIN dbo.{TableNames.Stacks} s ON ss.StackID = s.StackID ORDER BY ss.SessionDate DESC";
                    return dbConnection.Query<StudySession>(selectStudySessionsSql).ToList();
                }
            }
            catch (SqlException ex)
            {
                AnsiConsole.WriteException(ex);
                return new List<StudySession>();
            }
        }
    }
}