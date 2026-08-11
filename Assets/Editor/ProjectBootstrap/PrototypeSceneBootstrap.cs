using System;
using ProjectHelix.Gameplay;
using ProjectHelix.Presentation;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace ProjectHelix.Editor
{
    public static class PrototypeSceneBootstrap
    {
        private const string PrototypeScenePath = "Assets/Scenes/SampleScene.unity";
        private const string MaterialFolder = "Assets/Settings/PrototypeMaterials";

        private static readonly Color FloorColor = new Color(0.055f, 0.07f, 0.085f);
        private static readonly Color WallColor = new Color(0.12f, 0.145f, 0.17f);
        private static readonly Color TrimColor = new Color(0.24f, 0.28f, 0.31f);
        private static readonly Color PropColor = new Color(0.095f, 0.12f, 0.14f);
        private static readonly Color PowerColor = new Color(0.05f, 0.82f, 0.9f);
        private static readonly Color SecurityColor = new Color(1f, 0.58f, 0.08f);
        private static readonly Color AlarmColor = new Color(0.95f, 0.08f, 0.04f);
        private static readonly Color RouteColor = new Color(0.8f, 0.68f, 0.12f);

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
            Debug.Log("[Project Helix] Rebuilt the systemic-infiltration prototype scene.");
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

            ConfigureSceneLighting(scene);
            var player = CreatePlayer(mainCamera);
            CreateLevel(player.transform);
            EditorSceneManager.MarkSceneDirty(scene);
        }

        private static GameObject CreatePlayer(Camera mainCamera)
        {
            var player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 1f, -16.5f);

            var controller = player.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.5f;
            controller.center = Vector3.zero;
            controller.slopeLimit = 50f;
            controller.stepOffset = 0.3f;

            var input = player.AddComponent<PlayerInputController>();
            player.AddComponent<FpsPrototypeMotor>();

            mainCamera = mainCamera != null ? mainCamera : CreateMainCamera();
            mainCamera.transform.SetParent(player.transform, false);
            mainCamera.transform.localPosition = new Vector3(0f, 0.78f, 0f);
            mainCamera.transform.localRotation = Quaternion.identity;
            mainCamera.nearClipPlane = 0.05f;
            mainCamera.farClipPlane = 120f;
            mainCamera.fieldOfView = 75f;
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = new Color(0.01f, 0.015f, 0.025f);

            if (mainCamera.GetComponent<AudioListener>() == null)
            {
                mainCamera.gameObject.AddComponent<AudioListener>();
            }

            if (mainCamera.GetComponent<CinemachineBrain>() == null)
            {
                mainCamera.gameObject.AddComponent<CinemachineBrain>();
            }

            var look = player.AddComponent<FpsLookController>();
            look.Configure(mainCamera.transform, input);
            return player;
        }

        private static Camera CreateMainCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            return cameraObject.AddComponent<Camera>();
        }

        private static void CreateLevel(Transform player)
        {
            var level = new GameObject("Prototype_Level_01");
            var environment = CreateGroup(level.transform, "Environment");
            var architecture = CreateGroup(environment, "Architecture");
            var props = CreateGroup(environment, "SetDressing");
            var gameplay = CreateGroup(level.transform, "Gameplay_Readability");
            var lighting = CreateGroup(level.transform, "Lighting");

            var floorMaterial = GetOrCreateMaterial("Floor", FloorColor, 0.25f, 0.32f);
            var wallMaterial = GetOrCreateMaterial("Wall", WallColor, 0.45f, 0.26f);
            var trimMaterial = GetOrCreateMaterial("Trim", TrimColor, 0.7f, 0.4f);
            var propMaterial = GetOrCreateMaterial("Props", PropColor, 0.58f, 0.28f);
            var powerMaterial = GetOrCreateMaterial("Power", PowerColor * 0.35f, 0.2f, 0.5f, PowerColor * 2.5f);
            var securityMaterial = GetOrCreateMaterial("Security", SecurityColor * 0.4f, 0.2f, 0.45f, SecurityColor * 2f);
            var alarmMaterial = GetOrCreateMaterial("Alarm", AlarmColor * 0.35f, 0.15f, 0.4f, AlarmColor * 3f);
            var routeMaterial = GetOrCreateMaterial("Route", RouteColor, 0.15f, 0.25f, RouteColor * 0.35f);

            CreateArchitecture(architecture, floorMaterial, wallMaterial, trimMaterial);
            CreateSetDressing(props, propMaterial, trimMaterial);
            CreateGameplayReadability(gameplay, powerMaterial, securityMaterial, alarmMaterial, routeMaterial, trimMaterial);
            CreateLighting(lighting, trimMaterial);

            var spawn = CreateGroup(gameplay, "PlayerSpawn");
            spawn.SetPositionAndRotation(new Vector3(0f, 1f, -16.5f), Quaternion.identity);
            player.SetPositionAndRotation(spawn.position, spawn.rotation);
        }

        private static void CreateArchitecture(Transform parent, Material floor, Material wall, Material trim)
        {
            CreateBlock(parent, "FacilityFloor", new Vector3(0f, -0.1f, 1f), new Vector3(30f, 0.2f, 42f), floor);
            CreateBlock(parent, "FacilityCeiling", new Vector3(0f, 4.1f, 1f), new Vector3(30f, 0.2f, 42f), wall);

            CreateBlock(parent, "Perimeter_Back", new Vector3(0f, 2f, -20f), new Vector3(30f, 4f, 0.4f), wall);
            CreateBlock(parent, "Perimeter_Left", new Vector3(-15f, 2f, 1f), new Vector3(0.4f, 4f, 42f), wall);
            CreateBlock(parent, "Perimeter_Right", new Vector3(15f, 2f, 1f), new Vector3(0.4f, 4f, 42f), wall);
            CreateBlock(parent, "Perimeter_FrontLeft", new Vector3(-9f, 2f, 22f), new Vector3(12f, 4f, 0.4f), wall);
            CreateBlock(parent, "Perimeter_FrontRight", new Vector3(9f, 2f, 22f), new Vector3(12f, 4f, 0.4f), wall);

            CreateBlock(parent, "Intake_Left", new Vector3(-5f, 2f, -15f), new Vector3(0.35f, 4f, 10f), wall);
            CreateBlock(parent, "Intake_Right", new Vector3(5f, 2f, -15f), new Vector3(0.35f, 4f, 10f), wall);
            CreateBlock(parent, "Intake_FrontLeft", new Vector3(-3.25f, 2f, -10f), new Vector3(3.5f, 4f, 0.35f), wall);
            CreateBlock(parent, "Intake_FrontRight", new Vector3(3.25f, 2f, -10f), new Vector3(3.5f, 4f, 0.35f), wall);

            CreateBlock(parent, "SurveillanceCorridor_Left", new Vector3(-3f, 2f, -6f), new Vector3(0.35f, 4f, 8f), wall);
            CreateBlock(parent, "SurveillanceCorridor_Right", new Vector3(3f, 2f, -6f), new Vector3(0.35f, 4f, 8f), wall);

            CreateBlock(parent, "Operations_Left", new Vector3(-10f, 2f, 2f), new Vector3(0.35f, 4f, 8f), wall);
            CreateBlock(parent, "Operations_Right", new Vector3(10f, 2f, 2f), new Vector3(0.35f, 4f, 8f), wall);

            CreateBlock(parent, "PowerRoom_South", new Vector3(-11.5f, 2f, 6f), new Vector3(7f, 4f, 0.35f), wall);
            CreateBlock(parent, "PowerRoom_North", new Vector3(-11.5f, 2f, 16f), new Vector3(7f, 4f, 0.35f), wall);
            CreateBlock(parent, "PowerRoom_DoorSouth", new Vector3(-8f, 2f, 7.25f), new Vector3(0.35f, 4f, 2.5f), wall);
            CreateBlock(parent, "PowerRoom_DoorNorth", new Vector3(-8f, 2f, 13.75f), new Vector3(0.35f, 4f, 4.5f), wall);

            CreateBlock(parent, "SecurityRoom_South", new Vector3(11.5f, 2f, 6f), new Vector3(7f, 4f, 0.35f), wall);
            CreateBlock(parent, "SecurityRoom_North", new Vector3(11.5f, 2f, 16f), new Vector3(7f, 4f, 0.35f), wall);
            CreateBlock(parent, "SecurityRoom_DoorSouth", new Vector3(8f, 2f, 7.25f), new Vector3(0.35f, 4f, 2.5f), wall);
            CreateBlock(parent, "SecurityRoom_DoorNorth", new Vector3(8f, 2f, 13.75f), new Vector3(0.35f, 4f, 4.5f), wall);

            CreateBlock(parent, "ExitCorridor_Left", new Vector3(-3f, 2f, 14f), new Vector3(0.35f, 4f, 12f), wall);
            CreateBlock(parent, "ExitCorridor_Right", new Vector3(3f, 2f, 14f), new Vector3(0.35f, 4f, 12f), wall);
            CreateBlock(parent, "ExitDoor_Locked", new Vector3(0f, 2f, 20f), new Vector3(5.65f, 4f, 0.45f), trim, false);

            for (var z = -17f; z <= 19f; z += 6f)
            {
                CreateBlock(parent, $"CeilingBeam_{z:00}", new Vector3(0f, 3.85f, z), new Vector3(29.5f, 0.3f, 0.3f), trim);
            }
        }

        private static void CreateSetDressing(Transform parent, Material props, Material trim)
        {
            CreateBlock(parent, "IntakeLocker_Left", new Vector3(-4.35f, 1.1f, -17f), new Vector3(0.8f, 2.2f, 1.8f), props);
            CreateBlock(parent, "IntakeLocker_Right", new Vector3(4.35f, 1.1f, -14f), new Vector3(0.8f, 2.2f, 1.8f), props);

            CreateBlock(parent, "OperationsCover_Left", new Vector3(-5.5f, 0.75f, 1f), new Vector3(2.4f, 1.5f, 1.2f), props);
            CreateBlock(parent, "OperationsCover_Right", new Vector3(5.5f, 0.75f, 3.5f), new Vector3(2.4f, 1.5f, 1.2f), props);
            CreateBlock(parent, "OperationsConsole", new Vector3(0f, 0.7f, 4.5f), new Vector3(3.2f, 1.4f, 1f), props);

            for (var z = 8f; z <= 14f; z += 3f)
            {
                CreateBlock(parent, $"PowerRack_{z:00}", new Vector3(-12.8f, 1.25f, z), new Vector3(1.4f, 2.5f, 1.2f), props);
                CreateBlock(parent, $"SecurityRack_{z:00}", new Vector3(11.8f, 1.25f, z), new Vector3(1.4f, 2.5f, 1.2f), props);
            }

            var droneDock = CreateGroup(parent, "DroneDock");
            droneDock.position = new Vector3(7.2f, 0f, -0.5f);
            CreateBlock(droneDock, "DockBase", new Vector3(0f, 0.1f, 0f), new Vector3(2.2f, 0.2f, 2.2f), trim);
            CreateBlock(droneDock, "DroneSilhouette", new Vector3(0f, 0.8f, 0f), new Vector3(1.25f, 0.35f, 1.25f), props, false);
        }

        private static void CreateGameplayReadability(
            Transform parent,
            Material power,
            Material security,
            Material alarm,
            Material route,
            Material trim)
        {
            var routeMarkers = CreateGroup(parent, "RouteMarkers");
            CreateVisualBlock(routeMarkers, "Route_Intake", new Vector3(0f, 0.015f, -14.5f), new Vector3(0.1f, 0.03f, 7f), route);
            CreateVisualBlock(routeMarkers, "Route_Operations", new Vector3(0f, 0.015f, 2f), new Vector3(0.1f, 0.03f, 8f), route);
            CreateVisualBlock(routeMarkers, "Route_Exit", new Vector3(0f, 0.015f, 14f), new Vector3(0.1f, 0.03f, 10f), route);

            var powerSystem = CreateGroup(parent, "PowerSystem");
            CreateBlock(powerSystem, "PowerPanel_Interactable", new Vector3(-14.72f, 1.35f, 11f), new Vector3(0.25f, 2.2f, 1.4f), power, false);
            CreateVisualBlock(powerSystem, "PowerConduit_West", new Vector3(-11.35f, 0.025f, 11f), new Vector3(6.5f, 0.05f, 0.08f), power);
            CreateVisualBlock(powerSystem, "PowerConduit_South", new Vector3(-8.1f, 0.025f, 9.5f), new Vector3(0.08f, 0.05f, 3f), power);
            CreateVisualBlock(powerSystem, "PowerConduit_Cross", new Vector3(-4.05f, 0.025f, 8f), new Vector3(8.1f, 0.05f, 0.08f), power);
            CreateVisualBlock(powerSystem, "PowerConduit_Exit", new Vector3(0f, 0.025f, 13.8f), new Vector3(0.08f, 0.05f, 11.6f), power);

            var securitySystem = CreateGroup(parent, "SecuritySystem");
            CreateBlock(securitySystem, "SecurityTerminal_Interactable", new Vector3(14.72f, 1.25f, 11f), new Vector3(0.25f, 2f, 1.4f), security, false);
            CreateSecurityCamera(securitySystem, "SecurityCamera_01", new Vector3(0f, 3.25f, -3f), Quaternion.Euler(18f, 180f, 0f), trim, security);
            CreateSecurityCamera(securitySystem, "SecurityCamera_02", new Vector3(7.65f, 3.25f, 12.8f), Quaternion.Euler(15f, 250f, 0f), trim, security);

            var alarmSystem = CreateGroup(parent, "AlarmSystem");
            CreateVisualBlock(alarmSystem, "AlarmBeacon_Operations", new Vector3(0f, 3.45f, 6.2f), new Vector3(0.45f, 0.45f, 0.45f), alarm);
            CreateVisualBlock(alarmSystem, "AlarmBeacon_Exit", new Vector3(0f, 3.35f, 19.7f), new Vector3(0.45f, 0.45f, 0.2f), alarm);

            var exitSystem = CreateGroup(parent, "ExitSystem");
            CreateVisualBlock(exitSystem, "ExitStatusLight", new Vector3(0f, 3.25f, 19.72f), new Vector3(0.75f, 0.3f, 0.12f), alarm);
            CreateVisualBlock(exitSystem, "ExitPowerSocket", new Vector3(-2.55f, 1f, 19.72f), new Vector3(0.2f, 0.8f, 0.3f), power);
        }

        private static void CreateSecurityCamera(
            Transform parent,
            string cameraName,
            Vector3 position,
            Quaternion rotation,
            Material body,
            Material lens)
        {
            var camera = CreateGroup(parent, cameraName);
            camera.SetPositionAndRotation(position, rotation);
            CreateVisualBlock(camera, "Body", Vector3.zero, new Vector3(0.8f, 0.4f, 0.9f), body);
            CreateVisualBlock(camera, "Lens", new Vector3(0f, 0f, 0.5f), new Vector3(0.3f, 0.22f, 0.18f), lens);
        }

        private static void CreateLighting(Transform parent, Material fixture)
        {
            CreateLightFixture(parent, "Light_Intake", new Vector3(0f, 3.5f, -15f), new Color(0.45f, 0.62f, 0.8f), 5.5f, 2.2f, fixture);
            CreateLightFixture(parent, "Light_Surveillance", new Vector3(0f, 3.5f, -5f), new Color(0.35f, 0.52f, 0.72f), 5.5f, 2f, fixture);
            CreateLightFixture(parent, "Light_Operations", new Vector3(0f, 3.5f, 2.5f), new Color(0.58f, 0.7f, 0.82f), 8.5f, 2.4f, fixture);
            CreateLightFixture(parent, "Light_PowerRoom", new Vector3(-11f, 3.4f, 11f), new Color(0.15f, 0.8f, 0.85f), 6f, 2.3f, fixture);
            CreateLightFixture(parent, "Light_SecurityRoom", new Vector3(11f, 3.4f, 11f), new Color(1f, 0.48f, 0.12f), 6f, 2.1f, fixture);
            CreateLightFixture(parent, "Light_Exit", new Vector3(0f, 3.4f, 15f), new Color(0.7f, 0.18f, 0.12f), 6f, 1.8f, fixture);
        }

        private static void CreateLightFixture(
            Transform parent,
            string lightName,
            Vector3 position,
            Color color,
            float range,
            float intensity,
            Material fixture)
        {
            var fixtureRoot = CreateGroup(parent, lightName);
            fixtureRoot.position = position;
            CreateVisualBlock(fixtureRoot, "Fixture", Vector3.zero, new Vector3(1.4f, 0.12f, 0.35f), fixture);

            var lightObject = new GameObject("PointLight");
            lightObject.transform.SetParent(fixtureRoot, false);
            lightObject.transform.localPosition = new Vector3(0f, -0.15f, 0f);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.range = range;
            light.intensity = intensity;
            light.shadows = LightShadows.None;
        }

        private static Transform CreateGroup(Transform parent, string groupName)
        {
            var group = new GameObject(groupName).transform;
            group.SetParent(parent, false);
            return group;
        }

        private static GameObject CreateBlock(
            Transform parent,
            string blockName,
            Vector3 position,
            Vector3 scale,
            Material material,
            bool isStatic = true)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = blockName;
            block.transform.SetParent(parent, false);
            block.transform.localPosition = position;
            block.transform.localRotation = Quaternion.identity;
            block.transform.localScale = scale;
            block.GetComponent<Renderer>().sharedMaterial = material;
            block.isStatic = isStatic;
            return block;
        }

        private static GameObject CreateVisualBlock(
            Transform parent,
            string blockName,
            Vector3 position,
            Vector3 scale,
            Material material)
        {
            var block = CreateBlock(parent, blockName, position, scale, material);
            UnityEngine.Object.DestroyImmediate(block.GetComponent<Collider>());
            return block;
        }

        private static Material GetOrCreateMaterial(
            string materialName,
            Color color,
            float metallic,
            float smoothness,
            Color? emission = null)
        {
            if (!AssetDatabase.IsValidFolder(MaterialFolder))
            {
                AssetDatabase.CreateFolder("Assets/Settings", "PrototypeMaterials");
            }

            var materialPath = $"{MaterialFolder}/Prototype_{materialName}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                if (shader == null)
                {
                    throw new InvalidOperationException("No compatible prototype shader is available.");
                }

                material = new Material(shader)
                {
                    name = $"Prototype_{materialName}",
                    enableInstancing = true
                };
                AssetDatabase.CreateAsset(material, materialPath);
            }

            material.color = color;
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);

            if (emission.HasValue)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission.Value);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            else
            {
                material.DisableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", Color.black);
                material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
            }

            EditorUtility.SetDirty(material);
            return material;
        }

        private static void ConfigureSceneLighting(Scene scene)
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.035f, 0.045f, 0.06f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.025f, 0.035f, 0.045f);
            RenderSettings.fogStartDistance = 18f;
            RenderSettings.fogEndDistance = 55f;

            var directionalLightRoot = FindRoot(scene, "Directional Light");
            if (directionalLightRoot == null)
            {
                directionalLightRoot = new GameObject("Directional Light");
                directionalLightRoot.AddComponent<Light>().type = LightType.Directional;
            }

            directionalLightRoot.transform.rotation = Quaternion.Euler(52f, -32f, 0f);
            var directionalLight = directionalLightRoot.GetComponent<Light>();
            directionalLight.color = new Color(0.42f, 0.5f, 0.62f);
            directionalLight.intensity = 0.28f;
            directionalLight.shadows = LightShadows.Soft;
        }

        private static GameObject FindRoot(Scene scene, string objectName)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.name == objectName)
                {
                    return root;
                }
            }

            return null;
        }

        private static void DestroyRootIfPresent(Scene scene, string objectName)
        {
            var root = FindRoot(scene, objectName);
            if (root != null)
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }
    }
}
