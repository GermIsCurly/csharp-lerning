using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Project;
namespace Project{
    class Program {
        static void Main(){
      WorkoutSet set1 = new WorkoutSet(60, 12);
      WorkoutSet set2 = new WorkoutSet(70, 10);
      WorkoutSet set3 = new WorkoutSet(50, 12);
      WorkoutSet set4 = new WorkoutSet(60, 8);
      Exercise benchPress = new Exercise("benchPress");
      
      Exercise InclineDumbbellPress = new Exercise("Incline Dumbbell Press");
      benchPress.Addset(set1);
      benchPress.Addset(set2);
      InclineDumbbellPress.Addset(set3);
      InclineDumbbellPress.Addset(set4);
      Workout chestDay = new Workout ("ChestDay");
      chestDay.AddExercise (benchPress);
      chestDay.AddExercise(InclineDumbbellPress);
      chestDay.ShowWorkout();
    }
}
    public class WorkoutSet{
    private double weight;
    private int reps;
    public double Weight
    {
      get {return weight; }
      private set {weight = value; }
    }
    public int Reps
    {
      get {return reps; }
      private set {reps = value; }
    }
    public WorkoutSet (double Weight, int Reps)
    {
      weight = Weight;
      reps = Reps;
    }
    public string GetDescription()
    {
      return $"{weight} kg x {reps} reps";
    }

    }
}
    public class Exercise{
      private string name;
      public string Name {
        get {return name;}
        private set {name = value;}
      }
      private List<WorkoutSet> workoutSets = new List<WorkoutSet>();
    public Exercise (string name)
  {
    Name = name;
  }
  public void Addset(WorkoutSet set)
  {
      if (set == null)
        throw new ArgumentNullException(nameof(set));

    workoutSets.Add(set);    
  }
  public IReadOnlyList<WorkoutSet> Sets
  {
    get { return workoutSets; }
  }
}

  public class Workout
{
    private string name;
    public string Name
    {
    get {return name ;}
    private set {name = value ;}
    }
    private List<Exercise> exercises = new List<Exercise>();
    public Workout (string name)
  {
    Name = name;
  }
  public void AddExercise (Exercise exercise)
  {
    if (exercise == null)
      throw new ArgumentNullException(nameof(exercise));

      exercises.Add(exercise);
  }
    public void ShowWorkout()
  {
    System.Console.WriteLine($"=== {Name} ===");
  foreach (Exercise exercise in exercises)
  {
    System.Console.WriteLine(exercise.Name);
  
  foreach (WorkoutSet set in exercise.Sets)
    {
       Console.WriteLine($"    {set.GetDescription()}");
    }
    }
  }
}
    