namespace MastermindMinecraft.Tests;

internal sealed class ScoreboardSimulator
{
    private enum ActionKind { Set, Add, Assign, AddAssign }

    private readonly record struct Condition(bool Negate, int Left, int Right, int Min, int Max)
    {
        internal bool IsMatches => Right < 0;
    }

    private sealed record Step(Condition[] Conditions, ActionKind Kind, int Target, int Source, int Value);

    private readonly Dictionary<string, int> players = [];
    private readonly List<Step> steps = [];

    internal ScoreboardSimulator(IEnumerable<string> commands)
    {
        foreach (var command in commands)
        {
            steps.Add(Parse(command.Split(' '), 0, []));
        }
    }

    internal int Index(string player) => Intern(player);

    internal int[] NewState() => new int[players.Count];

    internal void Run(int[] scores)
    {
        foreach (var step in steps)
        {
            if (Passes(step.Conditions, scores))
            {
                Apply(step, scores);
            }
        }
    }

    private static bool Passes(Condition[] conditions, int[] scores)
    {
        foreach (var condition in conditions)
        {
            var value = scores[condition.Left];
            var result = condition.IsMatches
                ? value >= condition.Min && value <= condition.Max
                : value == scores[condition.Right];

            if (result == condition.Negate)
            {
                return false;
            }
        }

        return true;
    }

    private static void Apply(Step step, int[] scores)
    {
        switch (step.Kind)
        {
            case ActionKind.Set:
                scores[step.Target] = step.Value;
                break;
            case ActionKind.Add:
                scores[step.Target] += step.Value;
                break;
            case ActionKind.Assign:
                scores[step.Target] = scores[step.Source];
                break;
            case ActionKind.AddAssign:
                scores[step.Target] += scores[step.Source];
                break;
        }
    }

    private int Intern(string player)
    {
        if (!players.TryGetValue(player, out var index))
        {
            index = players.Count;
            players[player] = index;
        }

        return index;
    }

    private Step Parse(string[] tokens, int start, List<Condition> inherited)
    {
        var conditions = new List<Condition>(inherited);
        var i = start;

        if (tokens[i] == "execute")
        {
            i++;

            while (tokens[i] is "if" or "unless")
            {
                var negate = tokens[i] == "unless";

                if (tokens[i + 1] != "score")
                {
                    throw new NotSupportedException(string.Join(' ', tokens));
                }

                var left = Intern(tokens[i + 2]);

                if (tokens[i + 4] == "matches")
                {
                    var (min, max) = ParseRange(tokens[i + 5]);
                    conditions.Add(new Condition(negate, left, -1, min, max));
                    i += 6;
                }
                else
                {
                    if (tokens[i + 4] != "=")
                    {
                        throw new NotSupportedException(string.Join(' ', tokens));
                    }

                    conditions.Add(new Condition(negate, left, Intern(tokens[i + 5]), 0, 0));
                    i += 7;
                }
            }

            if (tokens[i] != "run")
            {
                throw new NotSupportedException(string.Join(' ', tokens));
            }

            return Parse(tokens, i + 1, conditions);
        }

        if (tokens[i] != "scoreboard" || tokens[i + 1] != "players")
        {
            throw new NotSupportedException(string.Join(' ', tokens));
        }

        var array = conditions.ToArray();

        return tokens[i + 2] switch
        {
            "set" => new Step(array, ActionKind.Set, Intern(tokens[i + 3]), 0, int.Parse(tokens[i + 5])),
            "add" => new Step(array, ActionKind.Add, Intern(tokens[i + 3]), 0, int.Parse(tokens[i + 5])),
            "operation" => tokens[i + 5] switch
            {
                "=" => new Step(array, ActionKind.Assign, Intern(tokens[i + 3]), Intern(tokens[i + 6]), 0),
                "+=" => new Step(array, ActionKind.AddAssign, Intern(tokens[i + 3]), Intern(tokens[i + 6]), 0),
                _ => throw new NotSupportedException(string.Join(' ', tokens))
            },
            _ => throw new NotSupportedException(string.Join(' ', tokens))
        };
    }

    private static (int Min, int Max) ParseRange(string range)
    {
        var parts = range.Split("..");

        return parts.Length == 1
            ? (int.Parse(parts[0]), int.Parse(parts[0]))
            : (parts[0].Length == 0 ? int.MinValue : int.Parse(parts[0]), parts[1].Length == 0 ? int.MaxValue : int.Parse(parts[1]));
    }
}
