using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BattleState { Start, ActionSelection, MoveSelection, PerformMove, Busy, PartyScreen, BattleOver }

public class BattleSystem : MonoBehaviour
{
    [SerializeField] BattleUnit playerUnit;
    [SerializeField] BattleUnit enemyUnit;
    [SerializeField] BattleDialogBox dialogBox;
    [SerializeField] PartyScreen partyScreen;
    [SerializeField] GameObject pokeballSprite;

    public event Action<bool> OnBattleOver;

    BattleState state;
    int currentAction;
    int currentMove;
    int currentMember;

    PokemonParty playerParty;
    Pokemon wildPokemon;

    bool isTrainerBattle = false;

    public void StartBattle(PokemonParty playerParty, Pokemon wildPokemon)
    {
        this.playerParty = playerParty;
        this.wildPokemon = wildPokemon;

        AudioManager.i.PlayBattleMusic();

        StartCoroutine(SetupBattle());
    }

    public IEnumerator SetupBattle()
    {
        playerUnit.Setup(playerParty.GetHealthyPokemon());
        enemyUnit.Setup(wildPokemon);

        partyScreen.Init();
        dialogBox.SetMoveNames(playerUnit.Pokemon.Moves);

        yield return dialogBox.TypeDialog($"Aparecio un {enemyUnit.Pokemon.Base.Name} en estado salvaje.");

        ChooseFirstTurn();
    }

    void ChooseFirstTurn()
    {
        if (playerUnit.Pokemon.Speed >= enemyUnit.Pokemon.Speed)
            ActionSelection();
        else
            StartCoroutine(EnemyMove());
    }

    void BattleOver(bool won)
    {
        state = BattleState.BattleOver;

        playerParty.Pokemons.ForEach(p => p.OnBattleOver());

        if (won)
            AudioManager.i.PlayVictoryMusic();
        else
            AudioManager.i.PlayWorldMusic();

        OnBattleOver(won);
    }

    void ActionSelection()
    {
        state = BattleState.ActionSelection;
        dialogBox.SetDialog("Elige una accion");
        dialogBox.EnableActionSelector(true);
    }

    void OpenPartyScreen()
    {
        Debug.Log("ABRIENDO PARTY SCREEN");

        state = BattleState.PartyScreen;

        currentMember = 0;

        partyScreen.SetPartyData(playerParty.Pokemons);
        partyScreen.gameObject.SetActive(true);
    }

    void MoveSelection()
    {
        state = BattleState.MoveSelection;

        dialogBox.EnableActionSelector(false);
        dialogBox.EnableDialogText(false);
        dialogBox.EnableMoveSelector(true);

        // Reiniciar selección
        currentMove = 0;

        // Actualizar datos del ataque
        dialogBox.UpdateMoveSelection(
            currentMove,
            playerUnit.Pokemon.Moves[currentMove]
        );
    }


    IEnumerator EnemyMove()
    {
        state = BattleState.PerformMove;

        var move = enemyUnit.Pokemon.GetRandomMove();
        yield return RunMove(enemyUnit, playerUnit, move);

        if (state != BattleState.BattleOver)
            ActionSelection();
    }


    IEnumerator RunMove(BattleUnit sourceUnit, BattleUnit targetUnit, Move move)
    {
        bool canRunMove = sourceUnit.Pokemon.OnBeforeMove();

        if (!canRunMove)
        {
            yield return ShowStatusChanges(sourceUnit.Pokemon);
            yield break;
        }

        yield return ShowStatusChanges(sourceUnit.Pokemon);

        if (CheckIfMoveHits(move, sourceUnit.Pokemon, targetUnit.Pokemon))
        {
            move.PP--;

            yield return dialogBox.TypeDialog($"{sourceUnit.Pokemon.Base.Name} uso {move.Base.Name}");

            sourceUnit.PlayAttackAnimatio();

            yield return new WaitForSeconds(1f);

            targetUnit.PlayHitAnimation();

            var damageDetails = targetUnit.Pokemon.TakeDamage(move, sourceUnit.Pokemon);

            yield return targetUnit.Hud.UpdateHP();

            yield return ShowDamageDetails(damageDetails);

            if (targetUnit.Pokemon.HP <= 0)
            {
                yield return dialogBox.TypeDialog($"{targetUnit.Pokemon.Base.Name} se debilito");

                targetUnit.PlayFaintAnimation();

                yield return new WaitForSeconds(2f);

                CheckForBattleOver(targetUnit);
            }

            sourceUnit.Pokemon.OnAfterTurn();

            yield return ShowStatusChanges(sourceUnit.Pokemon);
        }
        else
        {
            yield return dialogBox.TypeDialog($"{sourceUnit.Pokemon.Base.Name} fallo el ataque");
        }
    }

    bool CheckIfMoveHits(Move move, Pokemon source, Pokemon target)
    {
        if (move.Base.AlwaysHits)
            return true;

        float moveAccuracy = move.Base.Accuracy;

        return UnityEngine.Random.Range(1, 101) <= moveAccuracy;
    }

    IEnumerator ShowStatusChanges(Pokemon pokemon)
    {
        if (pokemon == null)
            yield break;

        if (pokemon.StatusChanges == null)
            yield break;

        if (dialogBox == null)
            yield break;

        while (pokemon.StatusChanges.Count > 0)
        {
            string message = pokemon.StatusChanges.Dequeue();

            if (!string.IsNullOrEmpty(message))
                yield return dialogBox.TypeDialog(message);
        }
    }

    void CheckForBattleOver(BattleUnit faitedUnit)
    {
        if (faitedUnit.IsPlayerUnit)
        {
            var nexPokemon = playerParty.GetHealthyPokemon();

            if (nexPokemon != null)
                OpenPartyScreen();
            else
                BattleOver(false);
        }
        else
        {
            BattleOver(true);
        }
    }

    IEnumerator ShowDamageDetails(DamageDetails damageDetails)
    {
        if (damageDetails.Critical > 1f)
            yield return dialogBox.TypeDialog("Un golpe critico!");

        if (damageDetails.TypeEffectiveness > 1f)
            yield return dialogBox.TypeDialog("Es super efectivo!");
        else if (damageDetails.TypeEffectiveness < 1f)
            yield return dialogBox.TypeDialog("No es muy efectivo...");
    }

    public void HandleUpdate()
    {
        Debug.Log("STATE: " + state);// DEBUG
        if (state == BattleState.ActionSelection)
            HandleActionSelection();
        else if (state == BattleState.MoveSelection)
            HandleMoveSelection();
        else if (state == BattleState.PartyScreen)
            HandlePartySelection();

        if (Input.GetKeyDown(KeyCode.T))
            StartCoroutine(ThrowPokeball());
    }

    void HandleActionSelection()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
            ++currentAction;
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
            --currentAction;
        else if (Input.GetKeyDown(KeyCode.DownArrow))
            currentAction += 2;
        else if (Input.GetKeyDown(KeyCode.UpArrow))
            currentAction -= 2;

        currentAction = Mathf.Clamp(currentAction, 0, 3);

        dialogBox.UpdateActionSelection(currentAction);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (currentAction == 0)
                MoveSelection();

            else if (currentAction == 1)
                StartCoroutine(ThrowPokeball());

            else if (currentAction == 2)
                OpenPartyScreen();
        }
    }

    void HandleMoveSelection()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
            ++currentMove;
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
            --currentMove;

        currentMove = Mathf.Clamp(currentMove, 0, playerUnit.Pokemon.Moves.Count - 1);

        dialogBox.UpdateMoveSelection(currentMove, playerUnit.Pokemon.Moves[currentMove]);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            dialogBox.EnableMoveSelector(false);
            dialogBox.EnableDialogText(true);

            StartCoroutine(PlayerMove());
        }
        else if (Input.GetKeyDown(KeyCode.X))
        {
            dialogBox.EnableMoveSelector(false);
            dialogBox.EnableDialogText(true);

            ActionSelection();
        }
    }

    void HandlePartySelection()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
            ++currentMember;
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
            --currentMember;

        currentMember = Mathf.Clamp(currentMember, 0, playerParty.Pokemons.Count - 1);

        partyScreen.UpdateMemberSelection(currentMember);

        if (Input.GetKeyDown(KeyCode.Z))
        {
            var selectedPokemon = playerParty.Pokemons[currentMember];

            if (selectedPokemon.HP <= 0)
            {
                dialogBox.SetDialog("No puedes elegir un Pokémon debilitado");
                return;
            }

            if (selectedPokemon == playerUnit.Pokemon)
            {
                dialogBox.SetDialog("Ese Pokémon ya está en combate");
                return;
            }

            partyScreen.gameObject.SetActive(false);

            StartCoroutine(SwitchPokemon(selectedPokemon));
        }

        
        if (Input.GetKeyDown(KeyCode.X))
        {
            partyScreen.gameObject.SetActive(false);
            ActionSelection();
        }
    }




    IEnumerator MovePokeball(Transform obj, Vector3 target)
    {
        Vector3 start = obj.position;

        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * 3f;

            Vector3 pos = Vector3.Lerp(start, target, t);

            pos.y += Mathf.Sin(t * Mathf.PI) * 2f;

            obj.position = pos;

            yield return null;
        }
    }

    IEnumerator ThrowPokeball()
    {
        state = BattleState.Busy;

        if (isTrainerBattle)
        {
            yield return dialogBox.TypeDialog("No puedes capturar Pokémon de otros entrenadores!");
            state = BattleState.ActionSelection;
            yield break;
        }

        yield return dialogBox.TypeDialog("¡Usaste una Pokébola!");

        var pokeballObj = Instantiate(
            pokeballSprite,
            playerUnit.transform.position - new Vector3(2, 0),
            Quaternion.identity
        );

        Transform ball = pokeballObj.transform;

        // Lanzamiento
        yield return MovePokeball(
            ball,
            enemyUnit.transform.position + new Vector3(0, 1, 0)
        );

        // Captura visual
        enemyUnit.gameObject.SetActive(false);

        // Caída 
        Vector3 fallStart = ball.position;

        Vector3 groundPos = new Vector3(
            ball.position.x,
            ball.position.y - 0.8f,
            ball.position.z
        );

        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * 2f;

            ball.position = Vector3.Lerp(fallStart, groundPos, t);

            yield return null;
        }

        int shakeCount = TryToCatchPokemon(enemyUnit.Pokemon);

        // Sacudidas
        for (int i = 0; i < Mathf.Min(shakeCount, 3); i++)
        {
            yield return new WaitForSeconds(0.5f);

            yield return ShakePokeball(ball, 0.3f, 10f);
        }

        if (shakeCount == 4)
        {
            AudioManager.i.PlayCatchMusic();

            yield return dialogBox.TypeDialog($"{enemyUnit.Pokemon.Base.Name} fue capturado!");

            playerParty.AddPokemon(enemyUnit.Pokemon);

            yield return dialogBox.TypeDialog($"{enemyUnit.Pokemon.Base.Name} fue agregado a tu equipo");

            Destroy(pokeballObj);

            BattleOver(true);
        }
        else
        {
            yield return new WaitForSeconds(1f);

            enemyUnit.gameObject.SetActive(true);

            yield return dialogBox.TypeDialog($"{enemyUnit.Pokemon.Base.Name} se escapo!");

            Destroy(pokeballObj);

            state = BattleState.ActionSelection;
        }
    }

    IEnumerator ShakePokeball(Transform obj, float duration, float angle)
    {
        Vector3 originalRot = obj.eulerAngles;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float z = Mathf.Sin(elapsed * 50f) * angle;

            obj.eulerAngles = new Vector3(
                originalRot.x,
                originalRot.y,
                originalRot.z + z
            );

            yield return null;
        }

        obj.eulerAngles = originalRot;
    }

    int TryToCatchPokemon(Pokemon pokemon)
    {
        float statusBonus = 1f;

        float a =
            (3 * pokemon.MaxHp - 2 * pokemon.HP) *
            pokemon.Base.CatchRate *
            statusBonus
            / (3 * pokemon.MaxHp);

        if (a >= 255)
            return 4;

        float b = 1048560 / Mathf.Sqrt(Mathf.Sqrt(16711680 / a));

        int shakeCount = 0;

        while (shakeCount < 4)
        {
            if (UnityEngine.Random.Range(0, 65536) >= b)
                break;

            ++shakeCount;
        }

        return shakeCount;
    }

    IEnumerator PlayerMove()
    {
        state = BattleState.PerformMove;

        var move = playerUnit.Pokemon.Moves[currentMove];
        yield return RunMove(playerUnit, enemyUnit, move);

        if (state == BattleState.PerformMove)
            yield return StartCoroutine(EnemyMove());
    }
    IEnumerator SwitchPokemon(Pokemon newPokemon)
    {
        state = BattleState.Busy;

        playerUnit.Setup(newPokemon);

        dialogBox.SetMoveNames(newPokemon.Moves);

        yield return dialogBox.TypeDialog($"¡Adelante {newPokemon.Base.Name}!");

        yield return new WaitForSeconds(0.5f);

        ActionSelection();
    }
}
