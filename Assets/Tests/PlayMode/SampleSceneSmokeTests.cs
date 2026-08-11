using System.Collections;
using NUnit.Framework;
using ProjectHelix.Bootstrap;
using ProjectHelix.Gameplay;
using ProjectHelix.Presentation;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ProjectHelix.Tests.PlayMode
{
    public sealed class SampleSceneSmokeTests
    {
        [UnityTest]
        public IEnumerator SampleScene_LoadsPlayerLevelAndApplicationRoot()
        {
            var load = SceneManager.LoadSceneAsync("SampleScene", LoadSceneMode.Single);
            Assert.IsNotNull(load);

            while (!load.isDone)
            {
                yield return null;
            }

            yield return null;

            var player = GameObject.Find("Player");
            Assert.IsNotNull(player);
            Assert.IsNotNull(player.GetComponent<CharacterController>());
            Assert.IsNotNull(player.GetComponent<PlayerInputController>());
            Assert.IsNotNull(player.GetComponent<FpsPrototypeMotor>());
            Assert.IsNotNull(player.GetComponent<FpsLookController>());
            Assert.IsNotNull(GameObject.Find("Prototype_Level_01"));
            Assert.IsNotNull(Object.FindAnyObjectByType<HelixApplicationRoot>());
        }
    }
}
