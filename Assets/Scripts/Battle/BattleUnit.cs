using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class BattleUnit : MonoBehaviour
{
    [SerializeField] bool isPlayerUnit;
    [SerializeField] BattleHud hud;
    public bool IsPlayerUnit
    {
        get { return isPlayerUnit; }
    }

    public BattleHud Hud
    {
        get { return hud; }
    }

    public Pokemon Pokemon { get; set; }

    Image image;
    Vector3 orginalPos;
    Color originalColor;

    private void Awake()
    {
        image = GetComponent<Image>();
        orginalPos = image.transform.localPosition;
        originalColor = image.color;
    }

    public void Setup(Pokemon pokemon)
    {
        Pokemon = pokemon;
        if (isPlayerUnit)
            image.sprite = Pokemon.Base.BackSprite;
        else
            image.sprite = Pokemon.Base.FrontSprite;

        hud.SetData(pokemon);

        image.color = originalColor;
        PlayerEnterAnimation();
    }

    public void PlayerEnterAnimation()
    {
        if (isPlayerUnit)
            image.transform.localPosition = new Vector3(-310f, orginalPos.y);
        else
            image.transform.localPosition = new Vector3(310, orginalPos.y);

        image.transform.DOLocalMoveX(orginalPos.x, 1f);
    }

    public void PlayAttackAnimatio()
    {
        var sequence = DOTween.Sequence();
        if (isPlayerUnit)
            sequence.Append(image.transform.DOLocalMoveX(orginalPos.x + 50, 0.25f));
        else
            sequence.Append(image.transform.DOLocalMoveX(orginalPos.x - 50, 0.25f));

        sequence.Append(image.transform.DOLocalMoveX(orginalPos.x, 0.25f));
    }

    public void PlayHitAnimation()
    {
        var sequence = DOTween.Sequence();
        sequence.Append(image.DOColor(Color.red, 0.1f));
        sequence.Append(image.DOColor(originalColor, 0.1f));
    }

    public void PlayFaintAnimation()
    {
        var sequence = DOTween.Sequence();
        sequence.Append(image.transform.DOLocalMoveY(orginalPos.y - 150f, 0.5f));
        sequence.Join(image.DOFade(0, 0.5f));
    }



    public IEnumerator PlayCaptureAnimation()
    {
        Vector3 originalPos = image.transform.localPosition;
        Vector3 targetPos = originalPos + new Vector3(0, 20f, 0);

        Vector3 originalScale = image.transform.localScale;
        Vector3 targetScale = new Vector3(0.3f, 0.3f, 1f);

        float time = 0f;
        float duration = 0.5f;

        Color startColor = image.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            image.transform.localPosition = Vector3.Lerp(originalPos, targetPos, t);
            image.transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            image.color = Color.Lerp(startColor, endColor, t);

            yield return null;
        }
    }



    public IEnumerator PlayBreakOutAnimation()
    {
        Vector3 originalPos = image.transform.localPosition;
        Vector3 targetPos = originalPos + new Vector3(0, 20f, 0);

        Vector3 originalScale = image.transform.localScale;
        Vector3 targetScale = new Vector3(0.3f, 0.3f, 1f);

        float time = 0f;
        float duration = 0.5f;

        Color startColor = image.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            image.transform.localPosition = Vector3.Lerp(originalPos, targetPos, t);
            image.transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            image.color = Color.Lerp(startColor, endColor, t);

            yield return null;
        }
    }
}