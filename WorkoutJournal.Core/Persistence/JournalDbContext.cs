using Microsoft.EntityFrameworkCore;
using WorkoutJournal.Core.Models;

namespace WorkoutJournal.Core.Persistence;

public class JournalDbContext : DbContext
{
    public const string LocalConnection = @"Server=(localdb)\MSSQLLocalDB;Database=WorkoutJournalDb;Trusted_Connection=True;TrustServerCertificate=True";

    public JournalDbContext(DbContextOptions<JournalDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Workout> Workouts => Set<Workout>();
    public DbSet<MuscleGroup> MuscleGroups => Set<MuscleGroup>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<WorkoutExercise> WorkoutExercises => Set<WorkoutExercise>();

    public DbSet<Competition> Competitions => Set<Competition>();
    public DbSet<CompetitionParticipant> CompetitionParticipants => Set<CompetitionParticipant>();

    public DbSet<CompetitionResult> CompetitionResults => Set<CompetitionResult>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Competition>().Property(competition => competition.CompetitionId).ValueGeneratedNever();
        model.Entity<Competition>().Property(competition => competition.CompetitionName).HasMaxLength(80);
        model.Entity<Competition>().HasIndex(competition => new { competition.Year, competition.Month }).IsUnique();

        model.Entity<CompetitionParticipant>().HasKey(participant => participant.ParticipantId);
        model.Entity<CompetitionParticipant>().Property(participant => participant.ParticipantId).ValueGeneratedNever();
        model.Entity<CompetitionParticipant>().HasOne<User>().WithMany().HasForeignKey(participant => participant.UserId);
        model.Entity<CompetitionParticipant>().HasOne<Competition>().WithMany()
            .HasForeignKey(participant => participant.CompetitionId);
        model.Entity<CompetitionParticipant>().HasIndex(participant => new { participant.CompetitionId, participant.UserId }).IsUnique();

        model.Entity<CompetitionResult>().HasKey(result => result.ResultId);
        model.Entity<CompetitionResult>().Property(result => result.ResultId).ValueGeneratedNever();
        model.Entity<CompetitionResult>().Property(result => result.Points).HasPrecision(28, 2);
        model.Entity<CompetitionResult>().HasOne<CompetitionParticipant>().WithOne()
            .HasForeignKey<CompetitionResult>(result => result.ParticipantId);

        model.Entity<User>().Property(user => user.UserId).ValueGeneratedNever();
        model.Entity<User>().Property(user => user.Name).HasMaxLength(80);
        model.Entity<User>().Property(user => user.LastName).HasMaxLength(80);

        model.Entity<Workout>().Property(workout => workout.WorkoutId).ValueGeneratedNever();
        model.Entity<Workout>().HasOne<User>().WithMany().HasForeignKey(workout => workout.UserId);
        model.Entity<Workout>().Property(workout => workout.WorkoutDate).HasColumnType("date");
        model.Entity<Workout>().Property(workout => workout.Notes).HasMaxLength(250);
        model.Entity<Workout>().HasIndex(workout => new { workout.UserId, workout.WorkoutDate });

        model.Entity<MuscleGroup>().Property(group => group.MuscleGroupId).ValueGeneratedNever();
        model.Entity<MuscleGroup>().Property(group => group.GroupName).HasMaxLength(80);
        model.Entity<MuscleGroup>().Property(group => group.DifficultyCoefficient).HasPrecision(6, 2);
        model.Entity<MuscleGroup>().HasData(
            new MuscleGroup { MuscleGroupId = 1, GroupName = "Arms", DifficultyCoefficient = 1.0m },
            new MuscleGroup { MuscleGroupId = 2, GroupName = "Legs", DifficultyCoefficient = 1.2m },
            new MuscleGroup { MuscleGroupId = 3, GroupName = "Abs", DifficultyCoefficient = 1.1m });

        model.Entity<Exercise>().Property(exercise => exercise.ExerciseId).ValueGeneratedNever();
        model.Entity<Exercise>().HasOne<MuscleGroup>().WithMany().HasForeignKey(exercise => exercise.MuscleGroupId);
        model.Entity<Exercise>().Property(exercise => exercise.ExerciseName).HasMaxLength(80);
        model.Entity<Exercise>().HasData(
            new Exercise { ExerciseId = 1, ExerciseName = "Bicep Curl", MuscleGroupId = 1 },
            new Exercise { ExerciseId = 2, ExerciseName = "Squat", MuscleGroupId = 2 },
            new Exercise { ExerciseId = 3, ExerciseName = "Weighted Crunch", MuscleGroupId = 3 });

        model.Entity<WorkoutExercise>().Property(entry => entry.WorkoutExerciseId).ValueGeneratedNever();
        model.Entity<WorkoutExercise>().HasOne<Workout>().WithMany().HasForeignKey(entry => entry.WorkoutId);
        model.Entity<WorkoutExercise>().HasOne<Exercise>().WithMany().HasForeignKey(entry => entry.ExerciseId);
        model.Entity<WorkoutExercise>().Property(entry => entry.Weight).HasPrecision(10, 2);
    }
}
