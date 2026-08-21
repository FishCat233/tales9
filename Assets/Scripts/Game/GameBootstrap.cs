using System.Collections;
using UnityEngine;
using Tales9.Combat;
using Tales9.Nodes;
using Tales9.Voxel.Runtime;

public class GameBootstrap : MonoBehaviour
{
    private void Start()
    {
        StartCoroutine(InitRoutine());
    }

    private IEnumerator InitRoutine()
    {
        var wm = FindObjectOfType<WorldManager>();
        while (wm == null || wm.World == null || wm.player == null)
        {
            yield return null;
            wm = FindObjectOfType<WorldManager>();
        }

        if (wm.player.GetComponent<PlayerSkillController>() == null)
        {
            wm.player.gameObject.AddComponent<PlayerSkillController>();
        }

        var nodeGo = new GameObject("Nodes");
        nodeGo.transform.SetParent(wm.transform, false);
        var nodeManager = nodeGo.AddComponent<NodeManager>();
        nodeManager.seed = wm.seed;
        nodeManager.Init(wm.World, wm.player);
    }
}
