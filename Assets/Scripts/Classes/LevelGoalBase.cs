using System;
using System.Collections.Generic;
using System.Linq;

[Serializable]
public enum GoalType
{
    Climate,
    ItemCount,
    Style,
}

[Serializable]
public abstract class LevelGoalBase
{
    public GoalType gType;

    public float EvaluateItems(List<ItemData> items)
    {
        int count = items.Count(i => DoesItemFitCriteria(i));

        if (gType == GoalType.ItemCount)
        {
            return count; // return number of items that meet goal
        }

        return count / items.Count; // return percent of items that meet goal
    }

    protected abstract bool DoesItemFitCriteria(ItemData item);
}

[Serializable]
public class ClimateLevelGoal : LevelGoalBase
{
    public Climate ReqClimate;

    public ClimateLevelGoal(Climate c)
    {
        ReqClimate = c;
        gType = GoalType.Climate;
    }
    override protected bool DoesItemFitCriteria(ItemData item)
    {
        return item.FitsClimate(ReqClimate);
    }
}

[Serializable]
public class StylesLevelGoal : LevelGoalBase
{
    public List<Style> Styles;
    public StylesLevelGoal(List<Style> styles)
    {
        Styles = styles;
        gType = GoalType.Style;
    }
    override protected bool DoesItemFitCriteria(ItemData item)
    {
        return Styles.Any(s => item.IsStyle(s));
    }
}

