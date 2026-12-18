# Workout Journal

## About the Project

Workout Journal is a WPF desktop application designed for friends who want to track their workouts, monitor their progress, and compete with each other.

The application allows users to record workouts, exercises, weights, sets, and repetitions. It also provides a monthly competition system where participants earn points and compete for the title of monthly champion.

## Main Features

- **User Management** – add and manage friends.
- **Workout Tracking** – create, view, edit, and delete workouts.
- **Exercise Management** – record exercises, weights, sets, and repetitions.
- **Progress Tracking** – review previous workouts and personal progress.
- **Monthly Competitions** – create and participate in monthly competitions.
- **Leaderboard** – compare results with friends.
- **Automatic Scoring** – calculate points and determine the monthly winner.

## UI Design

The application will have a simple and user-friendly interface.

The planned pages are:

| Page | Description |
|---|---|
| Home | General statistics and activity overview |
| Workouts | Create, view, edit, and delete workouts |
| Competitions | Monthly competitions and participants |
| Ranking | Leaderboard of friends |
| Profile | User information and personal progress |

The interface will use a simple dark theme with an orange accent color.

## Database Design

The database will consist of eight main models:

| Model | Description |
|---|---|
| User | Stores user information |
| Workout | Stores user workouts |
| MuscleGroup | Stores muscle groups and difficulty coefficients |
| Exercise | Stores available exercises |
| WorkoutExercise | Connects workouts with exercises and stores training details |
| Competition | Stores monthly competition information |
| CompetitionParticipant | Stores competition participants |
| CompetitionResult | Stores participant points and rankings |

## Services

The application will use the following services:

- **UserService** – manages users.
- **WorkoutService** – manages workouts.
- **ExerciseService** – manages exercises.
- **CompetitionService** – manages monthly competitions.
- **CompetitionResultService** – calculates points and manages rankings.

## Technologies

- C#
- WPF (Windows Presentation Foundation)
- .NET
- Entity Framework Core
- SQL Server
- LINQ
- MVVM Architecture
- Git and GitHub

## Run the application

1. Install the .NET 10 SDK and SQL Server Express LocalDB on Windows.
2. Open `WorkoutJournal.slnx` in Visual Studio and run `WorkoutJournal.WpfApp`.
3. The app creates or updates the local `WorkoutJournalDb` database on startup. It uses Windows authentication; no database password is stored.

## Project Architecture

The solution will be divided into two main projects:

- **WorkoutJournal.Core** – models, interfaces, services, and repositories.
- **WorkoutJournal.WpfApp** – WPF user interface and ViewModels.

## Competition Rules

- Exercise weight must be greater than zero.
- Number of sets must be greater than zero.
- Number of repetitions must be greater than zero.
- Only registered competition participants can earn points.
- Each entry earns weight × sets × repetitions × muscle group coefficient points.
- The total includes only the registered participant's workouts in the competition month.
- After the month ends, competitors tied for the highest positive score share first place.

## Development Plan

The project will be developed step by step using GitHub Issues, separate branches, and commits.

- [x] Project planning and documentation
- [x] WPF interface development
- [x] User management
- [x] Workout management
- [x] Exercise management
- [x] Input validation
- [x] Database integration
- [x] Monthly competitions
- [x] Points calculation system
- [x] Leaderboard and winner determination
- [x] Personal profiles and progress tracking
- [x] Testing and final improvements

## Testing

Run the Windows smoke checks from the repository root:

```powershell
dotnet build .\WorkoutJournal.slnx
dotnet run --project .\tests\WorkoutJournal.Smoke
```

The check creates its own temporary LocalDB database and does not touch the app's normal database. It covers migrations, saved data, validation, monthly scoring, and all five sidebar destinations.

## Project Status

**In Development**
