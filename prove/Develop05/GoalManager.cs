public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }
    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }
    public int GetScore()
    {
        return _score;
    }
    public int GetLevel()
    {
        return(_score / 1000) + 1;
    }
    public void ListGoals()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }
    public void RecordEvent(int index)
    {
        int oldLevel = GetLevel();
        int pointsEarned = _goals[index].RecordEvent();
        _score += pointsEarned;
        Console.WriteLine($"You earned {pointsEarned} points!");
        int newLevel = GetLevel();
        if (newLevel > oldLevel)
        {
            Console.WriteLine($"You leveled up! You are now level {newLevel}!");
        }
    }
    public void Save(string filename)
    {
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            for (int i = 0; i < _goals.Count; i++)
            {
                outputFile.WriteLine(_goals[i].GetStringRepresentation());
            }
        }
    }
    public void Load(string filename)
    {
        string[] lines = System.IO.File.ReadAllLines(filename);
        _score = int.Parse(lines[0]);
        _goals.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split("|");
            string goalType = parts[0];
            string name = parts[1];
            string description = parts[2];
            int points = int.Parse(parts[3]);
            if (goalType == "Simple")
            {
                bool isComplete = bool.Parse(parts[4]);
                
                Goal goal = new SimpleGoal(name, description, points, isComplete);
                AddGoal(goal);
            }
            else if (goalType == "Eternal")
            {
                Goal goal = new EternalGoal(name, description, points);
                AddGoal(goal);
            }
            else if (goalType == "Checklist")
            {
                int bonus = int.Parse(parts[4]);
                int target = int.Parse(parts[5]);
                int amountCompleted = int.Parse(parts[6]);
                Goal goal = new ChecklistGoal(name, description, points, target, bonus, amountCompleted);
                AddGoal(goal);
            }
        }
    }
}