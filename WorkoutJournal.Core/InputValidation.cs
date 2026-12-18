namespace WorkoutJournal.Core;

public static class InputValidation
{
    public static string RequiredText(string value, int maxLength, string label)
    {
        value = value.Trim();
        if (value.Length == 0) throw new ArgumentException($"Enter {label}.");
        return OptionalText(value, maxLength, label);
    }

    public static string OptionalText(string value, int maxLength, string label)
    {
        value = value.Trim();
        if (value.Length > maxLength) throw new ArgumentException($"{label} must be {maxLength} characters or fewer.");
        return value;
    }

    public static DateTime WorkoutDate(DateTime date)
    {
        if (date.Date > DateTime.Today) throw new ArgumentException("Choose today or an earlier date.");
        return date.Date;
    }

    public static void ExerciseNumbers(decimal weight, int sets, int repetitions)
    {
        if (weight <= 0 || sets <= 0 || repetitions <= 0)
            throw new ArgumentException("Weight, sets, and reps must be greater than zero.");
        if (decimal.Round(weight, 2) != weight || weight > 999999m)
            throw new ArgumentException("Enter a weight up to 999999 kg with at most two decimal places.");
    }
}
