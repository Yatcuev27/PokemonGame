using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleHud : MonoBehaviour
{
    [SerializeField] Text nameText;
    [SerializeField] Text levelText;
    [SerializeField] Image status;
    [SerializeField] HPBar hpBar;

    [Header("Status Sprites")]
    [SerializeField] Sprite psnSprite;
    [SerializeField] Sprite brnSprite;
    [SerializeField] Sprite parSprite;
    [SerializeField] Sprite frzSprite;
    [SerializeField] Sprite slpSprite;

    Pokemon _pokemon;

    public void SetData(Pokemon pokemon)
    {
        _pokemon = pokemon;

        nameText.text = pokemon.Base.Name;
        levelText.text = "Lvl " + pokemon.Level;
        hpBar.SetHP((float)pokemon.HP / pokemon.MaxHp);

        // ACTUALIZAR ESTADO
        SetStatus(pokemon.StatusId);
    }

    public IEnumerator UpdateHP()
    {
        if (_pokemon.HpChanged)
        {
            yield return hpBar.SetHPSmooth((float)_pokemon.HP / _pokemon.MaxHp);
            _pokemon.HpChanged = false;
        }
    }

    public void SetStatus(ConditionID statusId)
    {
        if (statusId == ConditionID.none)
        {
            status.gameObject.SetActive(false);
            return;
        }

        status.gameObject.SetActive(true);

        switch (statusId)
        {
            case ConditionID.psn:
                status.sprite = psnSprite;
                break;

            case ConditionID.brn:
                status.sprite = brnSprite;
                break;

            case ConditionID.par:
                status.sprite = parSprite;
                break;

            case ConditionID.frz:
                status.sprite = frzSprite;
                break;

            case ConditionID.slp:
                status.sprite = slpSprite;
                break;
        }
    }
}
