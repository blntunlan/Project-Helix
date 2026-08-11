using System;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using ProjectHelix.Gameplay;
using ProjectHelix.Presentation;

namespace ProjectHelix.Editor
{
    public static class PrototypeSceneBootstrap
    {
        private const string PrototypeScenePath = "Assets/Scenes/SampleScene.unity";
        private const string MaterialFolder = "Assets/Settings/PrototypeMaterials";

        [MenuItem("Project Helix/Prototype/Rebuild Sample Scene")]
        private static void RebuildSampleSceneFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            RebuildSampleSceneBatch();
        }

        public static void RebuildSampleSceneBatch()
        {
            var scene = EditorSceneManager.OpenScene(PrototypeScenePath, OpenSceneMode.Single);
            RebuildScene(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[Project Helix] Rebuilt the explicit prototype scene.");
        }

        private static void RebuildScene(Scene scene)
        {
            var mainCamera = Camera.main;
            if (mainCamera != null)
            {
                mainCamera.transform.SetParent(null, true);
            }

            DestroyRootIfPresent(scene, "Player");
            DestroyRootIfPresent(scene, "Prototype_Level_01");
            DestroyRootIfPresent(scene, "Plane");

            var player = CreatePlayer(mainCamera);
            CreateLevel(player.transform);
            EditorSceneManager.MarkSceneDirty(scene);
        }

        private static GameObject CreatePlayer(Camera mainCamera)
        {
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.position = new Vector3(0f, 1f, -13f);

            UnityEngine.Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            var controller = player.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.5f;
            controller.center = Vector3.zero;

            var input = player.AddComponent<PlayerInputController>();
            player.AddComponent<FpsPrototypeMotor>();

            if (mainCamera != null)
            {
                mainCamera.transform.SetParent(player.transform, false);
                mainCamera.transform.localPosition = new Vector3(0f, 0.8f, 0f);
                mainCamera.transform.localRotation = Quaternion.identity;

                if (mainCamera.GetComponent<CinemachineBrain>() == null)
                {
                    mainCamera.gameObject.AddComponent<CinemachineBrain>();
                }

                var look = player.AddComponent<FpsLookController>();
                look.Configure(mainCamera.transform, input);
            }

            return player;
        }

        private static void CreateLevel(Transform player)
        {
            var level = new GameObject("Prototype_Level_01");
            var environment = new GameObject("Environment");
            environment.transform.SetParent(level.transform);
            var gameplay = new GameObject("Gameplay_Readability");
            gameplay.transform.SetParent(level.transform);

            CreateBlock(environment.transform, "Floor", new Vector3(0f, -0.1f, 0f), new Vector3(24f, 0.2f, 36f), new Color(0.12f, 0.14f, 0.17f));

            CreateBlock(environment.transform, "StartWall_Left", new Vector3(-5f, 2f, -12f), new Vector3(0.4f, 4f, 8f), new Color(0.22f, 0.24f, 0.28f));
            CreateBlock(environment.transform, "StartWall_Right", new Vector3(5f, 2f, -12f), new Vector3(0.4f, 4f, 8f), new Color(0.22f, 0.24f, 0.28f));
            CreateBlock(environment.transform, "StartWall_Back", new Vector3(0f, 2f, -16f), new Vector3(10f, 4f, 0.4f), new Color(0.22f, 0.24f, 0.28f));
            CreateBlock(environment.transform, "StartWall_FrontLeft", new Vector3(-3.5f, 2f, -8f), new Vector3(3f, 4f, 0.4f), new Color(0.22f, 0.24f, 0.28f));
            CreateBlock(environment.transform, "StartWall_FrontRight", new Vector3(3.5f, 2f, -8f), new Vector3(3f, 4f, 0.4f), new Color(0.22f, 0.24f, 0.28f));

            CreateBlock(environment.transform, "CorridorWall_LeftSouth", new Vector3(-3f, 2f, -1f), new Vector3(0.4f, 4f, 14f), new Color(0.18f, 0.2f, 0.24f));
            CreateBlock(environment.transform, "CorridorWall_LeftNorth", new Vector3(-3f, 2f, 12f), new Vector3(0.4f, 4f, 4f), new Color(0.18f, 0.2f, 0.24f));
            CreateBlock(environment.transform, "CorridorWall_Right", new Vector3(3f, 2f, 3f), new Vector3(0.4f, 4f, 22f), new Color(0.18f, 0.2f, 0.24f));
            CreateBlock(environment.transform, "ExitDoor_Locked", new Vector3(0f, 2f, 15f), new Vector3(4.8f, 4f, 0.5f), new Color(0.7f, 0.14f, 0.1f));

            CreateBlock(environment.transform, "PowerRoom_Back", new Vector3(-9f, 2f, 11f), new Vector3(6f, 4f, 0.4f), new Color(0.2f, 0.22f, 0.25f));
            CreateBlock(environment.transform, "PowerRoom_Left", new Vector3(-12f, 2f, 8f), new Vector3(0.4f, 4f, 6f), new Color(0.2f, 0.22f, 0.25f));
            CreateBlock(environment.transform, "PowerRoom_Front", new Vector3(-9f, 2f, 5f), new Vector3(6f, 4f, 0.4f), new Color(0.2f, 0.22f, 0.25f));
            CreateBlock(environment.transform, "PowerRoom_RightSouth", new Vector3(-6f, 2f, 6.25f), new Vector3(0.4f, 4f, 2.5f), new Color(0.2f, 0.22f, 0.25f));
            CreateBlock(environment.transform, "PowerRoom_RightNorth", new Vector3(-6f, 2f, 9.75f), new Vector3(0.4f, 4f, 2.5f), new Color(0.2f, 0.22f, 0.25f));

            CreateBlock(gameplay.transform, "SecurityCamera_OfflineUntilWired", new Vector3(0f, 3f, 3f), new Vector3(0.8f, 0.4f, 0.8f), new Color(0.9f, 0.18f, 0.12f));
            CreateBlock(gameplay.transform, "PowerPanel_Interactable", new Vector3(-9f, 1.25f, 10.65f), new Vector3(1.2f, 2f, 0.25f), new Color(0.1f, 0.85f, 0.85f));
            CreateBlock(gameplay.transform, "ExitStatusLight", new Vector3(0f, 3.3f, 14.7f), new Vector3(0.45f, 0.45f, 0.15f), new Color(0.95f, 0.2f, 0.1f));

            player.SetPositionAndRotation(new Vector3(0f, 1f, -13f), Quaternion.identity);
        }

        private static GameObject CreateBlock(Transform parent, string blockName, Vector3 position, Vector3 scale, Color color)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = blockName;
            block.transform.SetParent(parent);
            block.transform.SetPositionAndRotation(position, Quaternion.identity);
            block.transform.localScale = scale;
            block.GetComponent<Renderer>().sharedMaterial = GetOrCreateMaterial(color);
            return block;
        }

        private static Material GetOrCreateMaterial(Color color)
        {
            if (!AssetDatabase.IsValidFolder(MaterialFolder))
            {
                AssetDatabase.CreateFolder("Assets/Settings", "PrototypeMaterials");
            }

            var colorKey = ColorUtility.ToHtmlStringRGBA(color);
            var materialPath = $"{MaterialFolder}/Prototype_{colorKey}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material != null)
            {
                return material;
            }

            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (shader == null)
            {
                throw new InvalidOperationException("No compatible prototype shader is available.");
            }

            material = new Material(shader)
            {
                name = $"Prototype_{colorKey}",
                color = color,
                enableInstancing = true
            };
            AssetDatabase.CreateAsset(material, materialPath);
            return material;
        }

        private static void DestroyRootIfPresent(Scene scene, string objectName)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.name == objectName)
                {
                    UnityEngine.Object.DestroyImmediate(root);
                    return;
                }
            }
        }
    }
}
