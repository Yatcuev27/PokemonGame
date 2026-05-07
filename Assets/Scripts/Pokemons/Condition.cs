using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Condition
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string StartMessage { get; set; }

    public ConditionID Id { get; set; }

    public Action<Pokemon> OnStart { get; set; }
    public Func<Pokemon, bool> OnBeforeMove { get; set; }
    public Action<Pokemon> OnAfterTurn { get; set; }
}

public static class ConditionsDB
{
    public static float GetStatusBonus(Condition condition)
    {
        if (condition == null)
            return 1f;

        if (condition.Id == ConditionID.slp || condition.Id == ConditionID.frz)
            return 2f;

        if (condition.Id == ConditionID.par ||
            condition.Id == ConditionID.psn ||
            condition.Id == ConditionID.brn)
            return 1.5f;

        return 1f;
    }
}