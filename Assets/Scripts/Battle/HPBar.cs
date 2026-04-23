using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HPBar : MonoBehaviour
{
    [SerializeField] GameObject helth;

    public void SetHP(float hpNormalized)
    {
        helth.transform.localScale = new Vector3(hpNormalized, 1f);
    }

    public IEnumerator SetHPSmooth(float newHp)
    {
        float curHp = helth.transform.localScale.x;
        float changeAmt = curHp - newHp;

        while (curHp - newHp > Mathf.Epsilon)
        {
            curHp -= changeAmt * Time.deltaTime;
            helth.transform.localScale = new Vector3(curHp, 1f);
            yield return null;
        }
        helth.transform.localScale = new Vector3(newHp, 1f);
    }
}
