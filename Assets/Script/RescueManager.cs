using System;
using System.Collections;
using UnityEngine;

public class RescueManager : MonoBehaviour
{
    public static RescueManager Instance;

    [Header("Ý’è")]
    public int maxUseCount = 3;
    public float showTime = 5f;

    private int currentUseCount;

    private void Awake()
    {
        Instance = this;
        currentUseCount = maxUseCount;
    }

    public bool CanUse()
    { return currentUseCount > 0; }

    public void UseRescue(VanishFloorGroup group)
    {
        if (!CanUse()) return;

        currentUseCount--;
        StartCoroutine(ShowTemporarily(group));
    }

    private IEnumerator ShowTemporarily(VanishFloorGroup group)
    {
        group.ShowAll();
        yield return new WaitForSeconds(showTime);
        group.HideAll();
    }

    public void ResetCount()
    {
        currentUseCount = maxUseCount;
    }

    public int GetRemainCount()
    {return currentUseCount; }
}
