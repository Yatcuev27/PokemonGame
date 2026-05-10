using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Pokemon
{
    [SerializeField] PokemonBase _base;
    [SerializeField] int level;

    public Pokemon(PokemonBase pBase, int level)
    {
        _base = pBase;
        this.level = level;
        Init();
    }

    public PokemonBase Base { get { return _base; } }
    public int Level { get { return level; } }

    public int HP { get; set; }
    public List<Move> Moves { get; set; }
    public Dictionary<Stat, int> Stats { get; private set; }
    public Dictionary<Stat, int> StatsBoosts { get; private set; }
    public Condition Status { get; private set; }
    public int StatusTime { get; set; }

    public Queue<string> StatusChanges { get; private set; } = new Queue<string>();
    public bool HpChanged { get; set; }

    public void Init()
    {

        if (_base == null)
        {
            Debug.LogError("PokemonBase es NULL");
            return;
        }

        if (StatusChanges == null)
        {
            StatusChanges = new Queue<string>();
        }
        // Generate moves
        Moves = new List<Move>();
        foreach(var move in Base.LearnableMoves)
        {
            if(move.Level <= Level)
                Moves.Add(new Move(move.Base));

            if (Moves.Count >= 4)
                break;
        }

        CalculateStats();
        HP = MaxHp;

        ResetStatBoost();
    }

    void CalculateStats()
    {
        Stats = new Dictionary<Stat, int>();
        Stats.Add(Stat.Ataque, Mathf.FloorToInt((Base.Attack * Level) / 100f) + 5);
        Stats.Add(Stat.Defensa, Mathf.FloorToInt((Base.Defense * Level) / 100f) + 5);
        Stats.Add(Stat.AtaqueSp, Mathf.FloorToInt((Base.SpAttack * Level) / 100f) + 5);
        Stats.Add(Stat.DefensaSp, Mathf.FloorToInt((Base.SpDefense * Level) / 100f) + 5);
        Stats.Add(Stat.Velocidad, Mathf.FloorToInt((Base.Speed * Level) / 100f) + 5);

        MaxHp =  Mathf.FloorToInt((Base.MaxHp * Level) / 100f) + 10 + Level;
    }

    void ResetStatBoost()
    {
        StatsBoosts = new Dictionary<Stat, int>()
        {
            { Stat.Ataque, 0 },
            { Stat.Defensa, 0 },
            { Stat.AtaqueSp, 0 },
            { Stat.DefensaSp, 0 },
            { Stat.Velocidad, 0 },
            { Stat.precision, 0},
            { Stat.Evasion, 0 },
        };
    }

    int GetStat(Stat stat)
    {
        int StatVal = Stats[stat];

        //Estadísticas
        int boost = StatsBoosts[stat];
        var boostValues = new float[] { 1f, 1.5f, 2f, 2.5f, 3f, 3.5f, 4f };

        if(boost >= 0)
            StatVal = Mathf.FloorToInt(StatVal * boostValues[boost]);
        else
            StatVal = Mathf.FloorToInt(StatVal / boostValues[-boost]);

        return StatVal;
    }

    public void ApplyBoosts(List<StatBoost> statBoosts)
    {
        foreach(var statBoost in statBoosts)
        {
            var stat = statBoost.Stat;
            var boost = statBoost.Boost;

            StatsBoosts[stat] = Mathf.Clamp(StatsBoosts[stat] + boost, -6, 6);

            if (boost > 0)
                StatusChanges.Enqueue($"El {stat} de {Base.Name} subio!");
            else
                StatusChanges.Enqueue($"El {stat} de {Base.Name} bajo!");

            Debug.Log($"{stat} has been bossted to {StatsBoosts[stat]}");
        }
    }

    public int Attack
    {
        get { return GetStat(Stat.Ataque); }
    }
    public int Defense
    {
        get { return GetStat(Stat.Defensa); }
    }
    public int SpAttack
    {
        get { return GetStat(Stat.AtaqueSp); }
    }
    public int SpDefense
    {
        get { return GetStat(Stat.DefensaSp); }
    }
    public int Speed
    {
        get { return GetStat(Stat.Velocidad); }
    }
    public int MaxHp { get; private set; }

    public DamageDetails TakeDamage(Move move, Pokemon attacker)
    {
        float critical = 1f;
        if (Random.value * 100f <6.25f)
            critical = 2f;

        float type = TypeChart.GetEffectiveness(move.Base.Type, Base.Type1) * TypeChart.GetEffectiveness(move.Base.Type, Base.Type2);

        var damageDetails = new DamageDetails()
        {
            Critical = critical,
            TypeEffectiveness = type,
            Fainted = false
        };

        float attack = (move.Base.Category == MoveCategory.Special) ? attacker.SpAttack : attacker.Attack;
        float defense = (move.Base.Category == MoveCategory.Special) ? SpDefense : Defense;

        float modifiers = Random.Range(0.85f, 1f) * type * critical;
        float a = (2 * attacker.Level + 10) / 250f;
        float d = a * move.Base.Power * ((float)attack / defense) + 2;
        int damage = Mathf.FloorToInt(d * modifiers);
        
        UpdateHP(damage);

        return damageDetails;
    }

    public void UpdateHP(int demage)
    {
        HP = Mathf.Clamp(HP - demage, 0, MaxHp);
        HpChanged = true;
    }

    public void SetStatus( ConditionID conditionId)
    {
        if(Status != null) return;

        Status = ConditionDB.Conditions[conditionId];
        Status?.OnStart?.Invoke(this);
        StatusChanges.Enqueue($"{Base.Name} {Status.StartMessage}");
    }

    public void CureStatus()
    {
        Status = null;
    }

    public Move GetRandomMove()
    {
        int r = Random.Range(0, Moves.Count);
        return Moves[r];
    }

    public bool OnBeforeMove()
    {
        if(Status?.OnBeforeMove != null)
        {
            return Status.OnBeforeMove(this);
        }
        return true;
    }

    public void OnAfterTurn()
    {
        Status?.OnAfterTurn?.Invoke(this);
    }

    public void OnBattleOver()
    {
        ResetStatBoost();
    }
    public ConditionID StatusId
{
    get
    {
        return Status != null ? Status.Id : ConditionID.none;
    }
}
}

public class DamageDetails
{
    public bool Fainted { get; set; }
    public float Critical { get; set; }
    public float TypeEffectiveness { get; set; }
}
