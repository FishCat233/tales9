using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using UnityEngine.TestTools;
using Tales9.Combat;
using Tales9.Nodes;

public class GameSmokeTests
{
    private readonly List<string> _errors = new List<string>();

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        _errors.Clear();
        Application.logMessageReceived += OnLog;
        yield return null;
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        Application.logMessageReceived -= OnLog;
        yield return null;
    }

    private void OnLog(string condition, string stack, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception)
        {
            _errors.Add(condition + "\n" + stack);
        }
    }

    [UnityTest]
    public IEnumerator Scene_PlayerAndTrees_Work()
    {
        EditorSceneManager.LoadSceneInPlayMode(
            "Assets/Scenes/SampleScene.unity",
            new LoadSceneParameters(LoadSceneMode.Single));
        yield return null;

        for (int i = 0; i < 90; i++)
        {
            yield return null;
        }

        Assert.AreEqual(0, _errors.Count, "Runtime errors:\n" + string.Join("\n", _errors));

        var player = GameObject.FindWithTag("Player");
        Assert.IsNotNull(player, "Player not spawned");

        var skill = player != null ? player.GetComponent<PlayerSkillController>() : null;
        Assert.IsNotNull(skill, "PlayerSkillController not attached");

        var trees = Object.FindObjectsOfType<Tales9.Nodes.Tree>();
        Assert.Greater(trees.Length, 0, "No trees spawned");
    }
}
