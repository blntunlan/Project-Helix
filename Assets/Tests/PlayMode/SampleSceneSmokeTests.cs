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
            Assert.IsNull(player.GetComponent<Renderer>(), "The first-person player must not render a capsule around the camera.");

            var mainCamera = Camera.main;
            Assert.IsNotNull(mainCamera);
            Assert.AreEqual(player.transform, mainCamera.transform.parent);

            AssertSceneObjectExists("Prototype_Level_01");
            AssertSceneObjectExists("Environment");
            AssertSceneObjectExists("Gameplay_Readability");
            AssertSceneObjectExists("Lighting");
            AssertSceneObjectExists("PowerPanel_Interactable");
            AssertSceneObjectExists("SecurityTerminal_Interactable");
            AssertSceneObjectExists("SecurityCamera_01");
            AssertSceneObjectExists("AlarmBeacon_Operations");
            AssertSceneObjectExists("DroneDock");
            AssertSceneObjectExists("ExitDoor_Locked");
            AssertPunctualLightsDoNotCastShadows();
            Assert.IsNotNull(Object.FindAnyObjectByType<HelixApplicationRoot>());
        }

        private static void AssertSceneObjectExists(string objectName)
        {
            Assert.IsNotNull(GameObject.Find(objectName), $"The prototype scene is missing '{objectName}'.");
        }

        private static void AssertPunctualLightsDoNotCastShadows()
        {
            var lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
            foreach (var light in lights)
            {
                if (light.type == LightType.Point)
                {
                    Assert.AreEqual(
                        LightShadows.None,
                        light.shadows,
                        $"Point light '{light.name}' must not consume six prototype shadow maps.");
                }
            }
        }
    }
}
