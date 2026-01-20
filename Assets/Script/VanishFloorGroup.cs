using System;
using UnityEngine;

public class VanishFloorGroup : MonoBehaviour
{
   public MeshRenderer[] floors;

    private void Awake()
    {
        // 子オブジェクトのMeshRenderを全取得
        floors = GetComponentsInChildren<MeshRenderer>();

        HideAll();
    }

    public void ShowAll()
    {
        foreach (var f in floors)
        {
            f.enabled = true;
        }
    }

    public void HideAll()
    {
        foreach (var f in floors)
        {
            f.enabled = false;
        }
    }
}
