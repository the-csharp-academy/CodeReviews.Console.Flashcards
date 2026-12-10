# Flashcards Application

This application is based on requirements from The C# Academys' Flashcards Project.

The app allows the user to create stacks of flashcards to study from. Each flashcard has a question and an answer, both of which are entered by the user on creation. The user is able to create, update and delete a stack as well as flashcards within those stacks. They can also view all stacks.

## Dependencies

This app uses several packages and libraries. These include: Dapper, Microsoft.Data.SqlClient and Spectre Console.

To install these navigate to the project folder in the console and enter the following code:

Dapper: 'dotnet add package Dapper'

Microsoft.Data.SqlClient: 'dotnet add package Microsoft.Data.SqlClient'

Spectre Console: 'dotnet add package Spectre.Console'

## Using the app

Upon running the app the user is greeted with a prompt to select an option from the menu. The options include:

### Start Study Session

Upon selecting this option the user will be prompted to choose the stack from which they wish to study from. Once a stack has been selected they will be presented with a question and must enter the answer. Once the answer is entered text will appear indicating whether the answer was correct or incorrect. Once all questions have been answered the user will be given a score. The session is tracked and the data is entered into a database.

### Manage Stacks

Upon selecting this option the user will be presented with a new menu with several options. These include:

#### View All Stacks

Upon selecting this option the user will be presented with a table containing each stack and their respective IDs.

#### Add Stack

Upon selecting this option the user will be prompted to enter a name for the new stack. Once entered a prompt will appear asking the user to confirm that they wish the enter this to the database. The user can enter 'y' or 'n' to confirm their choice.

#### Remove Stack

Upon selecting this option the user will be prompted to select an existing stack. Once selected a prompt will appear asking the user to confirm that they wish to remove this stack from the database. The user can enter 'y' or 'n' to confirm their choice.

#### Update Stack

Upon selecting this option the user will be prompted to select and existing stack. Once selected they will be prompted to enter a new name. Once entered they will be prompted to confirm that they wish to update the selected stack in the database. The user can enter 'y' or 'n' to confirm their choice.

#### Manage Flashcards

Upon selecting this option the user will be prompted to select the stack they wish to manage the flashcards for. Once selected a new menu will appear with several options:

##### - Add Flashcard:
Upon selecting this option the user will be prompted to enter a question and an answer for a new flashcard. Once the details are entered a prompt will appear asking the user to confirm that they wish to add the flashcard to the database. The user can enter 'y' or 'n' to confirm their choice.

##### - Remove Flashcard:
Upon selecting this option the user will be prompted to select an existing flashcard to delete. Once a flashcard has been selected a prompt will appear asking the user to confirm that they wish to remove the selected flashcard. The user can enter 'y' or 'n' to confirm their choice.

##### - Update Flashcard:
Upon selecting this option the user will be prompted to select an existing flashcard to update. Once a flashcard has been selected a prompt will appear asking the user to enter a new question and answer for the flashcard. Once the details have been entered a prompt will appear asking the user to confirm that they wish to confirm the updates for the flashcard. The user can enter 'y' or 'n' to confirm their choice.

##### - Exit to Previous Menu:
Upon selecting this option the user will be returned to the stack management menu.

#### Exit to Previous Menu

Upon selecting this option the user will be returned to the main menu.

### View Study Sessions

Upon selecting this option the user will be presented with a table containing the subject, date & time and score of each existing study session(created when a study session completes).

### Exit

Upon selecting this option the application closes.

## Creation Process

Before creating the features of the app I decided to create the menu that the user lands on when the application runs. To do this I created a Run() method in an AppController class. In order to allow the user to select an otpion from the main menu I created another class called UserInput which would be responsible for prompting the user and displaying text. Inside this class I created a GetMainMenuOption() method which returns a string based on user input from a spectre console selection prompt. Inside this class I also implemented several methods which would be useful in managing the UI of the application. These include:

- Continue(): To pause printing to the console until the user presses 'Enter'.
- ClearDisplay(): To clear the display.
- WriteMessage(): To print a message for the user.
- WriteErrror(): To print an error to the user.
- Confirm(): To ask the user to confirm their choices.

The result of GetMainMenuOption() controls a switch statement inside the Run() method, which in turn controls the flow of the application. The options include: "Start Study Session", "Manage Stacks" and "Exit" (View Study Sessions is added later). Each of these has a method inside the AppController class.

Realising that I would need to create separate methods to get options for every menu I decided to alter the GetMainMenuOption() method inside UserInput. I created an Enum called Menus which contains values of Main, Stacks, and Flashcards. I renamed the GetMainMenuOption() method to GetMenuOptions(Menus) which takes a Menu enum as a parameter. Based on the passed enum value it uses a switch statement to determine which set of menu choices to use and returns the selected choice using spectre console prompts. I then proceeded to complete the menu navigation for the application. I created a new class called ManageStacksController which contains several methods that are called in AppControllers ManageStacks() method based on the selected menu option: ViewAllStacks(), AddStack(), RemoveStack(), UpdateStack(), ManageFlashcards(). After this I created a new class called ManageFlashcardsController which contains several methods: AddFlashcard(), RemoveFlashcard(), UpdateFlashcard(). These methdos are called from within ManageStacksControllers ManageFlashcards() method based on the selected menu option.

Before continuing I decided it was best to create the classes for data that would be sent to and gathered from a database. These included a Flashcard, FlashcardDTO, Stack, StudySession and StudySessionDTO class. The reason for having an extra DTO class(Data Transfer Object) was to keep things clean for the user by ignoring irrelevant data for display. It also allows me to show items in a sequential order instead of using the Id which may contain gaps.

The first app feature I decided to implement was the ability to view existing stacks. In the DatabaseOperations class, which is responsible for all interactions between my code and the database, I created a GetStacks() method. This, using Dapper, returns a list of stack objects based on those contained in the databases 'Stack' table. I decided to use lists for these collections as their order is important, and they are able to resize dynamically. In my AppController class I declare a List<Stack> and call the GetStacks() method to populate it. ViewAllStacks() then uses this and calls the PrintStacksTable() method from the TablePrinter class. This method uses spectre console to create a table with 2 columns, "Stack ID" and "Stack Name", and populate it with data from the passes List<Stack>. It is then printed.

Next I needed to add the functionality to AddStack(). In UserInput I created a new method called GetStackName() which returns a string based on a text prompt using spectre console. In the AddStack() method I call the GetStackName() method and with it create a new Stack object. I prompt the user to confirm that they wish to add it to the database and if 'y' is entered I call a newly created method in DatabaseOperations called AddNewStack() which takes a stack object as a parameter. This method uses Dapper to write a new Stack to the database table. For removing a stack I created a method called GetStackToRemove() which returns a stack based on a selected Id using a spectre console selection prompt. In the RemoveStack() method I call the GetStackToRemove() method and use its retrn value, if a confirmation check passes, to pass it to the RemoveSelectedStack() method inside DatabaseOperations. This method uses Dapper to remove the stack from the database where the stacks Id matches the Id of the passes stack object. In order to update a stack I refactored the GetStackToRemove() method and renamed it to GetStack(). In the UpdateStack() method I call the GetStack() method to get the stack to update, and GetStackName() to get the name The user wishes to update the stack with. A confirmation check runs and if it passes a new Stack object is created using the new name and the UpdateSelectedStack() method from DatabaseOperations is called using both the stack to update and the updated stack as parameters.

With the functionality for stacks created I then decided to focus on doing the same for Flashcards. In the AddFlashcard() method of the ManageFlashcardsController class I call the GetQuestion() and GetAnswer() methods from UserInput which return a string based on a spectre console text prompt. I then run a confirmation prompt and if it passes I create a new Flashcard object using the new question and answers as well as the id of the selected stack. This Id is gathered like so: In the ManageFlashcards() method I prompt the user to select the stack they wish to manage the flashcards for using the GetStack() method in UserInput. This is then passed to each method that the switch statement calls, therefore making it usable inside the AddFlashcard() method. This flashcard object as well as the StackId is then passed to the AddFlashcardToStack() method from DatabaseOperations. This method uses Dapper to add a new flashcard to the database based on the passed object and id, which relates it to the stack containing that id. In the RemoveFlashcard() method I call the GetFlashcard() method from UserInput, which takes the currently managed stacks id as a parameter. This method filters a list of flashcards aqcuired from the GetFlashcards() method from DatabaseOperations (This method uses dapper to connect to the database and returns a list of flashcards based on those stored) and then prompts the user to select a flashcards id. This flashcard is returned. Back in RemoveFlashcard() a confirmation prompt is run and if it passes the id of the selected flashcard is passed as a parameter to the RemoveSelectedFlashcard() method. This method uses Dapper to delete the flashcard from the database where the flashcards id matches the passed id parameter. In the UpdateFlashcard() method I use the GetFlashcard() method, passing the selected stacks id as a parameter, to get the card that will be updated. Next I call the GetUpdatedFlashcard() method in AppController which calls the GetQuestion() and GetAnswer() methods and returns a new Flashcard object using these. Back in UpdateFlashcard() a confirmation prompt is run and if it passes the id of the selected card and the newly created flashcard object are passed as parameters to the UpdateSelectedFlashcard() method in DatabaseOperations. This method uses Dapper to connect to the database and updates the flashcard that matches the passed flashcard id with the details from the passed flashcard.

I then decided to implement the ability to show existing study sessions to the user. It was at this point I added the ShowStudySessions() method to AppController. This method creates a List<StudySession> and populates it using GetStudySessionDTOs() from DatabaseOperations. This method uses Dapper to connect to the database and returns a list of StudySessionDTOs based on data inside the database. The list is then passed as a parameter to PrintStudySessionsTable() in the TablePrinter class. This method creates a table with 3 columns: "Subject", "Date & Time" and "Score". This table is then populated with rows for every StudySessionDTO in the passed list.

The final feature of the app I needed to implement was the ability to create, and store study sessions. In the StartStudySession() method I use the GetStack() method to allow the user to select the stack they wish to study from, uses the id of the stack to filter a list of flashcards using the GetFlashcardsFromStackId in DatabaseOperations (This method returns a list of flashcards using Dapper and the passed stackId) and converts these Flashcard objects to FlashcardDTO objects using the ConvertFlashcardsToDTO() method. This method creates a list of Flashcard DTOs and for every Flashcard in the passed list of Flashcards adds a new object to the FlashcardDTO list using a sequential id, the cards question and answer. This new list is returned by the method. Back in StartStudySession() the score is gathered using the RunQuestions() method which takes the list of FlashcardDTOs and the name of the selected stack as parameters. In this method the score is initialised at 0 a loop is run and for every card in the passed list the user is prompted with the flashcards question, using the AksQuestionsUI() method in UserInput, and must enter the corresponding answer. If they get it right then the score increases. At the end the score is shown and then returned once all flashcards have been looped over. The session is then passed to the AddStudySession() method as a parameter which uses Dapper to connect to the database and insert the object into it. It was aroudn this time that I realised that my methods for displaying data were not showing up to date data on entry. This meant that I needed to refresh the list collections once data has been added, removed or updated. This is why I created the UpdateFlashcardList() and UpdateStackList() methods which both retrieve their respective data from the database once changes have been made.

One of the most common issues that may result in an application crash is the database being unaccessible. This meant that I needed to implement exception handling. To do this I used try-catch blocks on the methods in DatabaseOperations. Methods that returns data would result in null being returned if a connection fails and methods that execute data insertion result in false if a connection fails. Methods that call these were given checks to ensure that null data was not returned or that a method did not return false. If so a message would appear and user would be returned from that method.

In order to show the user the sequential id when they select a flashcard using GetFlashcard() I decided to use a dictionary as a sequential number could be used as a key and the corresponding flashcard as the value. A loop is run on every flashcard and for each one the sequential id, starting at 1, is increased and is added to the dictionary alongside the current flashcard being iterated over. Now the keys (sequential ids) is used as the selection choices for the user.

To ensure that all features of the app could be used immediately on startup I added a DatabaseInitialisation() method which creates the database if it does not exist already and creates and populates the tables with sample data.

Finally I added some more elements to the UI to make it easier for the user to know what they are interacting with. Examples of these include the "incorrect" message on entering an incorrect answer to a question, showing the name of the stack which the flashcards are being managed for, the question being shown alongside the flashcards id when prompting to remove or update it and styling on the different texts and tables to ensure clean readability. A figlet was added to the main menu screen to make it clearer to the user that what the apps function is and to make it easier to find the main menu.

## Key Takeaways

Throughout the development of this app I gained an understanding of using SQL Server and came to realise the small but many differences between this version of SQL and SQLite. I spent some time learning to use the SQL Server Management Studio software and how to use it in creating databases and tables, writing to, removing from and updating tables. I also became more familiar with joining tables using foreign keys.

Dapper was a very useful and intuitive tool which easily maps the database rows to objects. I was surprised by quite how little code it required to achieve a similar result with raw ADO.NET.

I did not find the project too difficult to complete and I feel that it reinforced the skills I have picked up so far.