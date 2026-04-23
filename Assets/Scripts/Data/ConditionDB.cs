using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConditionDB
{
    static void PosionEffect(Pokemon pokemon)
    {

    }
    public static Dictionary<ConditionID, Condition> Conditions = new Dictionary<ConditionID, Condition>()
    {
    {ConditionID.psn,
       new Condition()
       {
         Id = ConditionID.psn,
         Name = "Veneno",
         StartMessage = "ha sido envenenado",
         OnAfterTurn = (Pokemon pokemon) =>
         {
             pokemon.UpdateHP(pokemon.MaxHp / 8);
             pokemon.StatusChanges.Enqueue($"Al {pokemon.Base.Name} le esta haciendo efecto el veneno");
         }
       }
    },
    {ConditionID.brn,
       new Condition()
       {
         Id = ConditionID.brn,
         Name = "Quemado",
         StartMessage = "ha sido quemado",
         OnAfterTurn = (Pokemon pokemon) =>
         {
             pokemon.UpdateHP(pokemon.MaxHp / 16);
             pokemon.StatusChanges.Enqueue($"Al {pokemon.Base.Name} le esta haciendo efecto la quemadura");
         }
       }
    },
    {ConditionID.par,
       new Condition()
       {
         Id = ConditionID.par,
         Name = "Paralizado",
         StartMessage = "ha sido paralizado",
         OnBeforeMove = (Pokemon pokemon) =>
         {
             if (Random.Range(1, 5) == 1)
             {
                 pokemon.StatusChanges.Enqueue($"Al {pokemon.Base.Name} esta paralizado, no puede moverse");
                 return false;
             }
             return true;
         }
       }
    },
    {ConditionID.frz,
       new Condition()
       {
         Id = ConditionID.frz,
         Name = "Congelado",
         StartMessage = "ha sido congelado",
         OnBeforeMove = (Pokemon pokemon) =>
         {
             if (Random.Range(1, 5) == 1)
             {
                 pokemon.CureStatus();
                 pokemon.StatusChanges.Enqueue($"{pokemon.Base.Name} ya no esta congelado");
                 return true;
             }
             return false;
         }
       }
    },
    {ConditionID.slp,
       new Condition()
       {
         Id = ConditionID.slp,
         Name = "Dormido",
         StartMessage = "se ha quedado dormido",
         OnStart = (Pokemon pokemon) =>
         {
             pokemon.StatusTime = Random.Range(1, 4);
         },
         OnBeforeMove = (Pokemon pokemon) =>
         {
             if(pokemon.StatusTime <= 0)
             {
                 pokemon.CureStatus();
                 pokemon.StatusChanges.Enqueue($"{pokemon.Base.Name} desperto!");
                 return true;
             }

             pokemon.StatusTime--;
             pokemon.StatusChanges.Enqueue($"{pokemon.Base.Name} esta dormido");
             return false;
         }
       }
    },
    };
}

public enum ConditionID
{
    none, psn, brn, slp, par, frz
}