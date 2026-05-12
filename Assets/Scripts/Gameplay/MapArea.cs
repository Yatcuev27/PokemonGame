using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MapArea : MonoBehaviour
{
    [SerializeField] List<PokemonEncounterRecord> wildPokemons;


    private void Start()
    {
        int totalChance = 0;
        foreach (var record in wildPokemons)
        {
            record.chanceLower = totalChance + 1;

            record.chanceUpper = totalChance + record.chancePercentage;

            totalChance = totalChance + record.chancePercentage;
        }
        if (totalChance != 100)
        {
            Debug.LogWarning("Las probabilidades no suman 100");
        }

    }

    public Pokemon GetRandomWildPokemon()
    {
        if (wildPokemons.Count == 0)
        {
            Debug.LogError("No hay Pokémon salvajes configurados");
            return null;
        }

        int randVal1 = Random.Range(1, 101);

        var pokemonRecord = wildPokemons.FirstOrDefault(
            p => randVal1 >= p.chanceLower && randVal1 <= p.chanceUpper
        );

        if (pokemonRecord == null || pokemonRecord.pokemon == null)
        {
            Debug.LogError("Pokémon salvaje inválido");
            return null;
        }

        var levelRange = pokemonRecord.levelRange;

        int level = levelRange.y == 0
            ? levelRange.x
            : Random.Range(levelRange.x, levelRange.y + 1);

        var wildPokemon = new Pokemon(pokemonRecord.pokemon, level);

        wildPokemon.Init();

        return wildPokemon;
    }
}

[System.Serializable]

public class PokemonEncounterRecord
{
    public PokemonBase pokemon;
    public Vector2Int levelRange;
    public int chancePercentage;


    public int chanceLower { get; set; }
    public int chanceUpper { get; set; }
}


