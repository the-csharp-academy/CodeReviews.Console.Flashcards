using Dapper;
using FlashcardsProject.Models;
using Microsoft.Data.SqlClient;
using System.Data.Common;
namespace FlashcardsProject.Data
{
    internal class DatabaseOperations
    {
        internal static string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=Flashcards;Trusted_Connection=True;TrustServerCertificate=True;";

        internal static void DatabaseInitialisation()
        {
            var builder = new SqlConnectionStringBuilder(ConnectionString);
            var dbName = builder.InitialCatalog;
            builder.InitialCatalog = "master";

            using (var masterConn = new SqlConnection(builder.ConnectionString))
            {
                masterConn.Execute($"IF DB_ID('{dbName}') IS NULL CREATE DATABASE [{dbName}];");
            }

            var sql = @"IF OBJECT_ID('dbo.Stack', 'U') IS NULL
                        BEGIN
                            CREATE TABLE Stack (
                                Id INT PRIMARY KEY IDENTITY(1, 1) NOT NULL,
                                Name NVARCHAR(50) UNIQUE NOT NULL
                            );

                            CREATE TABLE Flashcard (
                                Id INT PRIMARY KEY IDENTITY(1, 1) NOT NULL,
                                StackId INT NOT NULL FOREIGN KEY REFERENCES Stack(Id) ON DELETE CASCADE,
                                Question NVARCHAR(255) NOT NULL,
                                Answer NVARCHAR(255) NOT NULL
                            );

                            CREATE TABLE StudySession (
                                Id INT PRIMARY KEY IDENTITY(1, 1) NOT NULL,
                                StackId INT NOT NULL FOREIGN KEY REFERENCES Stack(Id) ON DELETE CASCADE,
                                Date DATETIME2 NOT NULL,
                                Score INT NOT NULL
                            );

                            INSERT INTO Stack (Name) VALUES ('French');
                            DECLARE @StackId INT = SCOPE_IDENTITY();

                            INSERT INTO Flashcard (StackId, Question, Answer) VALUES
                                (@StackId, 'Au revoir', 'Goodbye'),
                                (@StackId, 'Chat', 'Cat'),
                                (@StackId, 'Chien', 'Dog'),
                                (@StackId, 'Père', 'Father'),
                                (@StackId, 'Mère', 'Mother'),
                                (@StackId, 'Maison', 'House'),
                                (@StackId, 'Rue', 'Street'),
                                (@StackId, 'Voiture', 'Car'),
                                (@StackId, 'Camion', 'Truck'),
                                (@StackId, 'Château', 'Castle');

                            INSERT INTO StudySession (StackId, Date, Score)
                            VALUES (@StackId, '2026-11-20', 8);
                        END";

            using var connection = new SqlConnection(ConnectionString);
            connection.Execute(sql);
        }

        internal static List<Stack>? GetStacks()
        {
            try
            {
                var sql = "Select * FROM Stack;";

                using var connection = new SqlConnection(ConnectionString);
                return connection.Query<Stack>(sql).ToList();
            }
            
            catch (DbException)
            {
                return null;
            }
        }

        internal static bool AddNewStack(Stack newStack)
        {
            try
            {
                var sql = @"INSERT INTO Stack (Name)
                        VALUES (@name);";

                using var connection = new SqlConnection(ConnectionString);
                connection.Execute(sql, new { Name = newStack.Name });
            }

            catch (DbException)
            {
                return false;
            }

            return true;
        }

        internal static bool RemoveSelectedStack(Stack stackToRemove)
        {
            try
            {
                var sql = @"DELETE FROM Stack
                        WHERE Id = @Id;";

                using var connection = new SqlConnection(ConnectionString);
                connection.Execute(sql, new { Id = stackToRemove.Id });
            }
            
            catch (DbException)
            {
                return false;
            }

            return true;
        }

        internal static bool UpdateSelectedStack(Stack stackToUpdate, Stack updatedStack)
        {
            try
            {
                var sql = @"UPDATE Stack
                        SET Name = @name
                        WHERE Id = @Id;";

                using var connection = new SqlConnection(ConnectionString);
                connection.Execute(sql, new { Id = stackToUpdate.Id, Name = updatedStack.Name });
            }

            catch (DbException)
            {
                return false;
            }

            return true;
        }

        internal static bool AddFlashcardToStack(int stackId, Flashcard newFlashcard)
        {
            try
            {
                var sql = @"INSERT INTO Flashcard (StackId, Question, Answer)
                        VALUES (@stackId, @Question, @Answer);";

                using var connection = new SqlConnection(ConnectionString);
                connection.Execute(sql, new { StackId = stackId, Question = newFlashcard.Question, Answer = newFlashcard.Answer });
            }

            catch (DbException)
            {
                return false;
            }

            return true;
        }

        internal static List<Flashcard>? GetFlashcards()
        {
            try
            {
                var sql = @"SELECT * FROM Flashcard;";

                using var connection = new SqlConnection(ConnectionString);
                return connection.Query<Flashcard>(sql).ToList();
            }

            catch (DbException)
            {
                return null;
            }
            
        }

        internal static bool RemoveSelectedFlashcard(int flashcardId)
        {
            try
            {
                var sql = @"DELETE FROM Flashcard
                        WHERE Id = @Id;";

                using var connection = new SqlConnection(ConnectionString);
                connection.Execute(sql, new { Id = flashcardId });
            }

            catch (DbException)
            {
                return false;
            }

            return true;
        }

        internal static bool UpdateSelectedFlashcard(int flashcardId, Flashcard updatedFlashcard)
        {
            try
            {
                var sql = @"UPDATE Flashcard
                        SET Question = @Question, Answer = @Answer
                        WHERE Id = @Id;";

                using var connection = new SqlConnection(ConnectionString);
                connection.Execute(sql, new { Question = updatedFlashcard.Question, Answer = updatedFlashcard.Answer, Id = flashcardId });
            }

            catch (DbException)
            {
                return false;
            }

            return true;
        }

        internal static List<StudySessionDTO>? GetStudySessionDTOs()
        {
            try
            {
                var sql = @"SELECT st.Name, ss.Date, ss.Score FROM StudySession ss
                        JOIN Stack st ON ss.StackId = st.Id;";

                using var connection = new SqlConnection(ConnectionString);
                return connection.Query<StudySessionDTO>(sql).ToList();
            }

            catch (DbException)
            {
                return null;
            }
            
        }

        internal static List<Flashcard>? GetFlashcardsFromStackId(int stackId)
        {
            try
            {
                var sql = @"SELECT * FROM Flashcard f
                        WHERE StackId = @Id;";

                using var connection = new SqlConnection(ConnectionString);
                return connection.Query<Flashcard>(sql, new { Id = stackId }).ToList();
            }

            catch (DbException)
            {
                return null;
            }
        }

        internal static bool AddStudySession(StudySession session)
        {
            try
            {
                var sql = @"INSERT INTO StudySession
                        VALUES (@StackId, @Date, @Score);";

                using var connection = new SqlConnection(ConnectionString);
                connection.Execute(sql, new { StackId = session.StackId, Date = session.Date, Score = session.Score });
            }

            catch (DbException)
            {
                return false;
            }

            return true;
        }
    }
}
