public class ChecklistGoal : Goal
{
    private int _target;
    private int _amountCompleted;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points, int target, int bonus, int amountCompleted = 0) : base(name, description, points)
    {
        _target = target;
        _amountCompleted = amountCompleted;
        _bonus = bonus;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            return 0;
        }
        _amountCompleted ++;
        if (_amountCompleted == _target)
        {
            return _points + _bonus;
        }
        return _points;
    }
    public override bool IsComplete()
    {
        if (_amountCompleted >= _target)
        {
            return true;
        }
        return false;
    }
    public override string GetDetailsString()
    {
        string mark;
        if (IsComplete())
        {
            mark = "X";
        }
        else
        {
            mark = " ";
        }
        return $"[{mark}] {_name} ({_description}) -- Currently completed: {_amountCompleted}/{_target}";
    }
    public override string GetStringRepresentation()
    {
        return $"Checklist|{_name}|{_description}|{_points}|{_bonus}|{_target}|{_amountCompleted}";
    }
}