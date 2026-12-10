using Spectre.Console;
using FlashcardsProject.Models;

namespace FlashcardsProject.UI
{
    internal class TablePrinter
    {
        internal static void PrintStacksTable(List<Stack> stacks)
        {
            Table stackTable = new Table()
                .Title("[yellow bold]Stacks[/]")
                .AddColumn("[cyan]Stack ID[/]")
                .AddColumn("[cyan]Stack Name[/]");

            foreach (var stack in stacks)
            {
                stackTable.AddRow(
                    stack.Id.ToString(),
                    Markup.Escape(stack.Name));
            }

            AnsiConsole.Write(stackTable);
        }

        internal static void PrintStudySessionsTable(List<StudySessionDTO> studySessions)
        {
            Table studySessionsTable = new Table()
                .Title("[yellow bold]Study Sessions[/]")
                .AddColumn("[cyan]Subject[/]")
                .AddColumn("[cyan]Date & Time[/]")
                .AddColumn("[cyan]Score[/]");

            foreach (var session in studySessions)
            {
                studySessionsTable.AddRow(
                    Markup.Escape(session.Name),
                    session.Date.ToString("yyyy-MM-dd HH:mm"),
                    session.Score.ToString());
            }

            AnsiConsole.Write(studySessionsTable);
        }
    }
}
