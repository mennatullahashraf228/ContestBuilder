[README.md](https://github.com/user-attachments/files/36944007/README.md)
# ContestBuilder

A desktop app for building and running programming contests, written in C# with Windows Forms.

You pick problems from a list, set a name and a time limit, and then run the contest with a countdown timer and automatic scoring.

## Features

- **Problem list** loaded from a CSV file, with a topic filter and a search box
- **Pick your problems** with Add, Remove and Clear, and a counter that shows how many you selected
- **Contest setup**: name and duration, with validation (5 to 300 minutes)
- **Contest screen**: every problem gets a letter (A, B, C...), a countdown timer, and Solved / Wrong answer buttons
- **Problem window**: read the statement, see the topic and difficulty, and copy the problem link
- **Scoring** done for you, plus a summary when you finish

## Screens

| Screen | What it does |
| --- | --- |
| Form1 | Choose the problems. Filter by topic, search by name, add them to your selection, then press Next. |
| Form2 | Contest name and duration. Shows an error message if a field is not valid. |
| Form3 | The contest itself. Problems with their letters and state, the timer, the buttons, and the total score. |
| Form4 | One problem: the statement text, the link, and a button to copy the link. |

## Scoring rules

- Each problem is worth **100 points**.
- A problem scores 0 until it is marked solved.
- Every wrong answer takes **10 points** off.
- The score never goes below 0.
- Once a problem is solved it is locked, so the buttons stop changing it.

## How to run

1. Open `ContestBuilder.sln` in Visual Studio.
2. Press **F5**.

If Visual Studio says the targeting pack is missing, open
**Tools > Get Tools and Features** and install **.NET desktop development**.

## Data files

No database. Everything is plain text.

**`problems.csv`** sits next to the `.exe` and is read with `File.ReadAllLines`:

```
Id,Name,Topic,Difficulty,Url
1,Two Sum,Arrays,Easy,https://leetcode.com/problems/two-sum/
```

**`statements/<Id>.txt`** holds the statement text for each problem. The file is copied to the output folder when you build, so problem `12` reads `statements/12.txt`.

## Project structure

```
ContestBuilder/
  Form1.cs          problem selection, CSV loading, topic filter, search
  Form2.cs          contest settings and validation
  Form3.cs          contest screen, timer, scoring
  Form4.cs          problem window
  Problem.cs        one row from problems.csv
  ContestEntry.cs   a problem inside a contest: letter, points, wrong count, solved
  problems.csv      the problem list
  statements/       one text file per problem
```

## Built with

- C# and .NET Framework 4.8
- Windows Forms
- No database and no external libraries
