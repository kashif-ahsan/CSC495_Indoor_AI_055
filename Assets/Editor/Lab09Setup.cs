using System.Collections.Generic;
using System.IO;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

public static class Lab09Setup
{
    private const string ScenePath = "Assets/Scenes/IndoorAIDemo.unity";

    [MenuItem("CSC495/Build Lab 09 Scene")]
    public static void BuildEverything()
    {
        Debug.Log("[Lab09Setup] Starting automated Lab 09 setup...");

        // 1. Configure Mixamo FBX Models & Animations
        ConfigureCharacterFbx("Assets/Models/Player/Remy.fbx", "Assets/Textures/Player");
        Avatar remyAvatar = LoadAvatar("Assets/Models/Player/Remy.fbx");
        AnimationClip remyIdle = ConfigureAnimationFbx("Assets/Models/Player/Remy@Idle.fbx", remyAvatar);
        AnimationClip remyWalk = ConfigureAnimationFbx("Assets/Models/Player/Remy@Walking.fbx", remyAvatar);
        AnimationClip remyRun = ConfigureAnimationFbx("Assets/Models/Player/Remy@Running.fbx", remyAvatar);

        ConfigureCharacterFbx("Assets/Models/Enemy/Mutant.fbx", "Assets/Textures/Enemy");
        Avatar mutantAvatar = LoadAvatar("Assets/Models/Enemy/Mutant.fbx");
        AnimationClip mutantIdle = ConfigureAnimationFbx("Assets/Models/Enemy/Mutant@Idle.fbx", mutantAvatar);
        AnimationClip mutantWalk = ConfigureAnimationFbx("Assets/Models/Enemy/Mutant@Walking.fbx", mutantAvatar);
        AnimationClip mutantRun = ConfigureAnimationFbx("Assets/Models/Enemy/Mutant@Running.fbx", mutantAvatar);

        // 2. Create Animator Controllers
        AnimatorController playerAnim = CreateLocomotionController(
            "Assets/Animations/PlayerAnimator.controller", remyIdle, remyWalk, remyRun);
        AnimatorController enemyAnim = CreateLocomotionController(
            "Assets/Animations/EnemyAnimator.controller", mutantIdle, mutantWalk, mutantRun);

        // 3. Create Materials
        Material matFloorLobby = CreateMaterial("Assets/Materials/M_Floor_Lobby.mat", new Color(0.32f, 0.35f, 0.39f));
        Material matFloorStorage = CreateMaterial("Assets/Materials/M_Floor_Storage.mat", new Color(0.24f, 0.26f, 0.29f));
        Material matFloorLab = CreateMaterial("Assets/Materials/M_Floor_Lab.mat", new Color(0.45f, 0.50f, 0.54f));
        Material matWalls = CreateMaterial("Assets/Materials/M_Walls.mat", new Color(0.62f, 0.69f, 0.76f));
        Material matPropsMetal = CreateMaterial("Assets/Materials/M_Props_Metal.mat", new Color(0.20f, 0.23f, 0.27f));
        Material matPropsCrate = CreateMaterial("Assets/Materials/M_Props_Crate.mat", new Color(0.76f, 0.44f, 0.16f));
        Material matPropsWood = CreateMaterial("Assets/Materials/M_Props_Desk.mat", new Color(0.46f, 0.34f, 0.24f));
        Material matWarning = CreateMaterial("Assets/Materials/M_Warning.mat", new Color(0.88f, 0.70f, 0.12f));
        Material matAccentGlow = CreateMaterial("Assets/Materials/M_Accent_Glow.mat", new Color(0.10f, 0.75f, 0.85f), true);

        // 4. Create New Scene
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Top-level hierarchy objects (outside Environment: Player, Enemy, PatrolPoints, Lighting)
        GameObject envRoot = new GameObject("Environment");
        GameObject floorsRoot = new GameObject("Floors");
        floorsRoot.transform.SetParent(envRoot.transform);
        GameObject wallsRoot = new GameObject("Walls");
        wallsRoot.transform.SetParent(envRoot.transform);
        GameObject propsRoot = new GameObject("Props");
        propsRoot.transform.SetParent(envRoot.transform);

        GameObject patrolRoot = new GameObject("PatrolPoints");
        GameObject lightingRoot = new GameObject("Lighting");

        // 5. Build Original 3-Room Indoor Level ("Bio-Containment Research Wing - Sector 09")
        // Room 1: Security Lobby (West) -> x: [-16, -4], z: [-6, 6]
        CreateBox("Floor_SecurityLobby", floorsRoot.transform, new Vector3(-10f, -0.25f, 0f), new Vector3(12f, 0.5f, 12f), matFloorLobby);
        // Corridor 1: Alpha -> x: [-4, 2], z: [-1.5, 1.5]
        CreateBox("Floor_Corridor_Alpha", floorsRoot.transform, new Vector3(-1f, -0.25f, 0f), new Vector3(6.2f, 0.5f, 3f), matFloorStorage);
        // Room 2: Cryo-Storage Bay (Center-East) -> x: [2, 16], z: [-6, 6]
        CreateBox("Floor_CryoStorage", floorsRoot.transform, new Vector3(9f, -0.25f, 0f), new Vector3(14f, 0.5f, 12f), matFloorStorage);
        // Corridor 2: Beta -> x: [7.5, 10.5], z: [6, 11]
        CreateBox("Floor_Corridor_Beta", floorsRoot.transform, new Vector3(9f, -0.25f, 8.5f), new Vector3(3f, 0.5f, 5.2f), matFloorLab);
        // Room 3: Containment Control Lab (North-East) -> x: [2, 16], z: [11, 23]
        CreateBox("Floor_ControlLab", floorsRoot.transform, new Vector3(9f, -0.25f, 17f), new Vector3(14f, 0.5f, 12f), matFloorLab);

        // Walls - Room 1 (Security Lobby)
        CreateBox("Lobby_West", wallsRoot.transform, new Vector3(-16f, 1.5f, 0f), new Vector3(0.3f, 3f, 12.3f), matWalls);
        CreateBox("Lobby_North", wallsRoot.transform, new Vector3(-10f, 1.5f, 6f), new Vector3(12.3f, 3f, 0.3f), matWalls);
        CreateBox("Lobby_South", wallsRoot.transform, new Vector3(-10f, 1.5f, -6f), new Vector3(12.3f, 3f, 0.3f), matWalls);
        CreateBox("Lobby_East_S", wallsRoot.transform, new Vector3(-4f, 1.5f, -3.75f), new Vector3(0.3f, 3f, 4.5f), matWalls);
        CreateBox("Lobby_East_N", wallsRoot.transform, new Vector3(-4f, 1.5f, 3.75f), new Vector3(0.3f, 3f, 4.5f), matWalls);

        // Walls - Corridor 1
        CreateBox("CorridorAlpha_North", wallsRoot.transform, new Vector3(-1f, 1.5f, 1.5f), new Vector3(6f, 3f, 0.3f), matWalls);
        CreateBox("CorridorAlpha_South", wallsRoot.transform, new Vector3(-1f, 1.5f, -1.5f), new Vector3(6f, 3f, 0.3f), matWalls);

        // Walls - Room 2 (Cryo-Storage Bay)
        CreateBox("Storage_West_S", wallsRoot.transform, new Vector3(2f, 1.5f, -3.75f), new Vector3(0.3f, 3f, 4.5f), matWalls);
        CreateBox("Storage_West_N", wallsRoot.transform, new Vector3(2f, 1.5f, 3.75f), new Vector3(0.3f, 3f, 4.5f), matWalls);
        CreateBox("Storage_South", wallsRoot.transform, new Vector3(9f, 1.5f, -6f), new Vector3(14.3f, 3f, 0.3f), matWalls);
        CreateBox("Storage_East", wallsRoot.transform, new Vector3(16f, 1.5f, 0f), new Vector3(0.3f, 3f, 12.3f), matWalls);
        CreateBox("Storage_North_W", wallsRoot.transform, new Vector3(4.75f, 1.5f, 6f), new Vector3(5.5f, 3f, 0.3f), matWalls);
        CreateBox("Storage_North_E", wallsRoot.transform, new Vector3(13.25f, 1.5f, 6f), new Vector3(5.5f, 3f, 0.3f), matWalls);

        // Walls - Corridor 2
        CreateBox("CorridorBeta_West", wallsRoot.transform, new Vector3(7.5f, 1.5f, 8.5f), new Vector3(0.3f, 3f, 5f), matWalls);
        CreateBox("CorridorBeta_East", wallsRoot.transform, new Vector3(10.5f, 1.5f, 8.5f), new Vector3(0.3f, 3f, 5f), matWalls);

        // Walls - Room 3 (Control Lab)
        CreateBox("Lab_South_W", wallsRoot.transform, new Vector3(4.75f, 1.5f, 11f), new Vector3(5.5f, 3f, 0.3f), matWalls);
        CreateBox("Lab_South_E", wallsRoot.transform, new Vector3(13.25f, 1.5f, 11f), new Vector3(5.5f, 3f, 0.3f), matWalls);
        CreateBox("Lab_West", wallsRoot.transform, new Vector3(2f, 1.5f, 17f), new Vector3(0.3f, 3f, 12.3f), matWalls);
        CreateBox("Lab_East", wallsRoot.transform, new Vector3(16f, 1.5f, 17f), new Vector3(0.3f, 3f, 12.3f), matWalls);
        CreateBox("Lab_North", wallsRoot.transform, new Vector3(9f, 1.5f, 23f), new Vector3(14.3f, 3f, 0.3f), matWalls);

        // 6. Add 10+ Purposeful Indoor Props (kept clear of doorways and waypoints)
        // Room 1 Props: Reception Desk + Terminal + Security Bollards
        CreateBox("Prop_ReceptionDesk", propsRoot.transform, new Vector3(-11.5f, 0.55f, 3.2f), new Vector3(3.2f, 1.1f, 1.2f), matPropsWood);
        CreateBox("Prop_ReceptionMonitor", propsRoot.transform, new Vector3(-11.5f, 1.35f, 3.4f), new Vector3(0.8f, 0.5f, 0.15f), matAccentGlow);
        CreateCylinder("Prop_LobbyPillar_1", propsRoot.transform, new Vector3(-14f, 0.75f, 4f), new Vector3(0.6f, 0.75f, 0.6f), matWarning);
        CreateCylinder("Prop_LobbyPillar_2", propsRoot.transform, new Vector3(-14f, 0.75f, -4f), new Vector3(0.6f, 0.75f, 0.6f), matWarning);

        // Room 2 Props: Storage Shelving + Stacked Crates (obstacles for Chase navigation)
        CreateBox("Prop_StorageRack_1", propsRoot.transform, new Vector3(5.5f, 1.1f, -3.5f), new Vector3(2.8f, 2.2f, 1.0f), matPropsMetal);
        CreateBox("Prop_Crate_1", propsRoot.transform, new Vector3(8.5f, 0.6f, -1.0f), new Vector3(1.4f, 1.2f, 1.4f), matPropsCrate);
        CreateBox("Prop_Crate_2", propsRoot.transform, new Vector3(13.5f, 0.6f, 2.5f), new Vector3(1.6f, 1.2f, 1.6f), matPropsCrate);
        CreateBox("Prop_Crate_3", propsRoot.transform, new Vector3(13.5f, 1.6f, 2.5f), new Vector3(1.0f, 0.8f, 1.0f), matWarning);
        CreateCylinder("Prop_CryoTank_1", propsRoot.transform, new Vector3(5.0f, 1.0f, 3.8f), new Vector3(1.1f, 1.0f, 1.1f), matAccentGlow);

        // Room 3 Props: Control Console + Server Racks + Central Containment Pedestal
        CreateBox("Prop_ControlConsole", propsRoot.transform, new Vector3(9f, 0.55f, 20.8f), new Vector3(5.0f, 1.1f, 1.2f), matPropsMetal);
        CreateBox("Prop_MonitorBank_L", propsRoot.transform, new Vector3(7.5f, 1.4f, 21.1f), new Vector3(1.4f, 0.6f, 0.15f), matAccentGlow);
        CreateBox("Prop_MonitorBank_R", propsRoot.transform, new Vector3(10.5f, 1.4f, 21.1f), new Vector3(1.4f, 0.6f, 0.15f), matAccentGlow);
        CreateBox("Prop_ServerRack_W", propsRoot.transform, new Vector3(3.5f, 1.2f, 19.5f), new Vector3(1.2f, 2.4f, 2.4f), matPropsMetal);
        CreateBox("Prop_ServerRack_E", propsRoot.transform, new Vector3(14.5f, 1.2f, 19.5f), new Vector3(1.2f, 2.4f, 2.4f), matPropsMetal);
        CreateCylinder("Prop_ContainmentCore", propsRoot.transform, new Vector3(9f, 0.8f, 16.5f), new Vector3(1.5f, 0.8f, 1.5f), matAccentGlow);

        // Room Floor Labels (3D TextMesh, no collider)
        CreateRoomLabel("Label_RoomA", propsRoot.transform, "SECURITY LOBBY", new Vector3(-10f, 0.05f, 4.8f));
        CreateRoomLabel("Label_RoomB", propsRoot.transform, "CRYO-STORAGE BAY", new Vector3(9f, 0.05f, -4.8f));
        CreateRoomLabel("Label_RoomC", propsRoot.transform, "CONTROL LAB", new Vector3(9f, 0.05f, 22.0f));

        // 7. Lighting
        Light mainDir = Object.FindAnyObjectByType<Light>();
        if (mainDir != null)
        {
            mainDir.transform.SetParent(lightingRoot.transform);
            mainDir.intensity = 0.7f;
            mainDir.transform.rotation = Quaternion.Euler(55f, -30f, 0f);
        }
        CreatePointLight("Light_RoomA_Lobby", lightingRoot.transform, new Vector3(-10f, 4.2f, 0f), new Color(1.0f, 0.92f, 0.80f), 18f, 2.2f);
        CreatePointLight("Light_RoomB_Storage", lightingRoot.transform, new Vector3(9f, 4.2f, 0f), new Color(0.80f, 0.90f, 1.0f), 20f, 2.4f);
        CreatePointLight("Light_RoomC_Lab", lightingRoot.transform, new Vector3(9f, 4.2f, 17f), new Color(0.75f, 1.0f, 0.92f), 20f, 2.4f);

        // 8. Bake NavMesh on Environment
        NavMeshSurface surface = envRoot.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.Children;
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        surface.BuildNavMesh();

        // 9. Create Patrol Waypoints (6 waypoints spanning all 3 rooms)
        Transform[] waypoints = new Transform[]
        {
            CreateWaypoint("WP_01", patrolRoot.transform, new Vector3(-7f, 0f, -3f)),
            CreateWaypoint("WP_02", patrolRoot.transform, new Vector3(-7f, 0f, 3f)),
            CreateWaypoint("WP_03", patrolRoot.transform, new Vector3(6.5f, 0f, 1.8f)),
            CreateWaypoint("WP_04", patrolRoot.transform, new Vector3(11.5f, 0f, -2.5f)),
            CreateWaypoint("WP_05", patrolRoot.transform, new Vector3(6.5f, 0f, 16.5f)),
            CreateWaypoint("WP_06", patrolRoot.transform, new Vector3(11.5f, 0f, 16.5f)),
        };

        // Verify NavMesh connectivity across all waypoints
        for (int i = 0; i < waypoints.Length; i++)
        {
            NavMeshPath testPath = new NavMeshPath();
            Vector3 from = waypoints[i].position;
            Vector3 to = waypoints[(i + 1) % waypoints.Length].position;
            bool ok = NavMesh.CalculatePath(from, to, NavMesh.AllAreas, testPath);
            Debug.Log($"[Lab09Setup] NavMesh path {waypoints[i].name} -> {waypoints[(i + 1) % waypoints.Length].name}: ok={ok}, status={testPath.status}");
        }

        // 10. Create Player (Remy)
        GameObject playerRoot = new GameObject("Player");
        playerRoot.tag = "Player";
        playerRoot.transform.position = new Vector3(-13f, 0f, -2f);

        CharacterController cc = playerRoot.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.radius = 0.35f;
        cc.center = new Vector3(0f, 1f, 0f);

        IndoorPlayerController playerController = playerRoot.AddComponent<IndoorPlayerController>();
        playerController.walkSpeed = 3f;
        playerController.runSpeed = 5.5f;
        playerController.gravity = -18f;
        playerController.turnSpeed = 12f;

        GameObject remyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Player/Remy.fbx");
        if (remyPrefab != null)
        {
            GameObject remyInstance = (GameObject)PrefabUtility.InstantiatePrefab(remyPrefab);
            remyInstance.transform.SetParent(playerRoot.transform);
            remyInstance.transform.localPosition = Vector3.zero;
            remyInstance.transform.localRotation = Quaternion.identity;
            Animator anim = remyInstance.GetComponent<Animator>();
            if (anim == null) anim = remyInstance.AddComponent<Animator>();
            anim.runtimeAnimatorController = playerAnim;
            anim.avatar = remyAvatar;
            anim.applyRootMotion = false;
        }

        // 11. Configure Follow Camera
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            IndoorFollowCamera followCam = mainCam.gameObject.AddComponent<IndoorFollowCamera>();
            followCam.target = playerRoot.transform;
            followCam.offset = new Vector3(0f, 12f, -8f);
            followCam.smoothness = 8f;
            followCam.lookHeight = 1f;
            mainCam.transform.position = playerRoot.transform.position + followCam.offset;
            mainCam.transform.LookAt(playerRoot.transform.position + Vector3.up * followCam.lookHeight);
        }

        // 12. Create Enemy (Mutant)
        GameObject enemyRoot = new GameObject("Enemy");
        enemyRoot.transform.position = new Vector3(11.5f, 0f, -2.5f);

        NavMeshAgent agent = enemyRoot.AddComponent<NavMeshAgent>();
        agent.radius = 0.35f;
        agent.height = 2f;
        agent.baseOffset = 0f;
        agent.speed = 2f;
        agent.angularSpeed = 360f;
        agent.acceleration = 8f;
        agent.stoppingDistance = 0.15f;

        EnemyPatrolChase enemyAI = enemyRoot.AddComponent<EnemyPatrolChase>();
        enemyAI.player = playerRoot.transform;
        enemyAI.patrolPoints = waypoints;
        enemyAI.detectionRadius = 6f;
        enemyAI.loseRadius = 9f;
        enemyAI.patrolSpeed = 2f;
        enemyAI.chaseSpeed = 3.5f;
        enemyAI.waypointTolerance = 0.35f;
        enemyAI.chaseStoppingDistance = 1.2f;
        enemyAI.repathInterval = 0.2f;

        GameObject mutantPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Enemy/Mutant.fbx");
        if (mutantPrefab != null)
        {
            GameObject mutantInstance = (GameObject)PrefabUtility.InstantiatePrefab(mutantPrefab);
            mutantInstance.transform.SetParent(enemyRoot.transform);
            mutantInstance.transform.localPosition = Vector3.zero;
            mutantInstance.transform.localRotation = Quaternion.identity;
            Animator anim = mutantInstance.GetComponent<Animator>();
            if (anim == null) anim = mutantInstance.AddComponent<Animator>();
            anim.runtimeAnimatorController = enemyAnim;
            anim.avatar = mutantAvatar;
            anim.applyRootMotion = false;
        }

        // 13. Save Scene and Set Build Settings
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[Lab09Setup] Completed successfully! Scene saved at " + ScenePath);
    }

    private static void ConfigureCharacterFbx(string assetPath, string textureFolder)
    {
        ModelImporter importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
        if (importer == null)
        {
            Debug.LogError("Could not find ModelImporter at " + assetPath);
            return;
        }

        Directory.CreateDirectory(textureFolder);
        importer.animationType = ModelImporterAnimationType.Human;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
        importer.ExtractTextures(textureFolder);
        importer.SaveAndReimport();

        Avatar avatar = LoadAvatar(assetPath);
        if (avatar == null || !avatar.isValid || !avatar.isHuman || importer.humanDescription.human.Length == 0)
        {
            var mixamoMap = new Dictionary<string, string>
            {
                { "Hips", "mixamorig:Hips" },
                { "Spine", "mixamorig:Spine" },
                { "Chest", "mixamorig:Spine1" },
                { "UpperChest", "mixamorig:Spine2" },
                { "Neck", "mixamorig:Neck" },
                { "Head", "mixamorig:Head" },
                { "LeftShoulder", "mixamorig:LeftShoulder" },
                { "LeftUpperArm", "mixamorig:LeftArm" },
                { "LeftLowerArm", "mixamorig:LeftForeArm" },
                { "LeftHand", "mixamorig:LeftHand" },
                { "RightShoulder", "mixamorig:RightShoulder" },
                { "RightUpperArm", "mixamorig:RightArm" },
                { "RightLowerArm", "mixamorig:RightForeArm" },
                { "RightHand", "mixamorig:RightHand" },
                { "LeftUpperLeg", "mixamorig:LeftUpLeg" },
                { "LeftLowerLeg", "mixamorig:LeftLeg" },
                { "LeftFoot", "mixamorig:LeftFoot" },
                { "LeftToes", "mixamorig:LeftToeBase" },
                { "RightUpperLeg", "mixamorig:RightUpLeg" },
                { "RightLowerLeg", "mixamorig:RightLeg" },
                { "RightFoot", "mixamorig:RightFoot" },
                { "RightToes", "mixamorig:RightToeBase" },
            };
            var humanList = new List<HumanBone>();
            foreach (var kv in mixamoMap)
            {
                humanList.Add(new HumanBone
                {
                    humanName = kv.Key,
                    boneName = kv.Value,
                    limit = new HumanLimit { useDefaultValues = true }
                });
            }
            HumanDescription hd = importer.humanDescription;
            hd.human = humanList.ToArray();
            importer.humanDescription = hd;
            importer.SaveAndReimport();
            Debug.Log("[Lab09Setup] Applied explicit Mixamo HumanBone mapping for " + assetPath);
        }
    }

    private static Avatar LoadAvatar(string assetPath)
    {
        foreach (Object obj in AssetDatabase.LoadAllAssetsAtPath(assetPath))
        {
            if (obj is Avatar avatar) return avatar;
        }
        Debug.LogError("No Avatar found in " + assetPath);
        return null;
    }

    private static AnimationClip ConfigureAnimationFbx(string assetPath, Avatar sourceAvatar)
    {
        ModelImporter importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
        if (importer == null)
        {
            Debug.LogError("Could not find animation ModelImporter at " + assetPath);
            return null;
        }

        importer.animationType = ModelImporterAnimationType.Human;
        importer.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
        importer.sourceAvatar = sourceAvatar;

        ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
        for (int i = 0; i < clips.Length; i++)
        {
            clips[i].loopTime = true;
            clips[i].loopPose = true;
            clips[i].lockRootRotation = true;
            clips[i].lockRootHeightY = true;
            clips[i].lockRootPositionXZ = true;
        }
        importer.clipAnimations = clips;
        importer.SaveAndReimport();

        foreach (Object obj in AssetDatabase.LoadAllAssetsAtPath(assetPath))
        {
            if (obj is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                return clip;
        }
        Debug.LogError("No AnimationClip found in " + assetPath);
        return null;
    }

    private static AnimatorController CreateLocomotionController(
        string controllerPath, AnimationClip idle, AnimationClip walk, AnimationClip run)
    {
        if (File.Exists(controllerPath)) AssetDatabase.DeleteAsset(controllerPath);

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);

        AnimatorStateMachine sm = controller.layers[0].stateMachine;
        AnimatorState idleState = sm.AddState("Idle");
        idleState.motion = idle;
        sm.defaultState = idleState;

        AnimatorState walkState = sm.AddState("Walk");
        walkState.motion = walk;

        AnimatorState runState = sm.AddState("Run");
        runState.motion = run;

        AddSpeedTransition(idleState, walkState, AnimatorConditionMode.Greater, 0.1f);
        AddSpeedTransition(walkState, idleState, AnimatorConditionMode.Less, 0.1f);
        AddSpeedTransition(walkState, runState, AnimatorConditionMode.Greater, 0.75f);
        AddSpeedTransition(runState, walkState, AnimatorConditionMode.Less, 0.75f);

        EditorUtility.SetDirty(controller);
        return controller;
    }

    private static void AddSpeedTransition(
        AnimatorState from, AnimatorState to, AnimatorConditionMode mode, float threshold)
    {
        AnimatorStateTransition t = from.AddTransition(to);
        t.hasExitTime = false;
        t.duration = 0.15f;
        t.AddCondition(mode, threshold, "Speed");
    }

    private static Material CreateMaterial(string path, Color color, bool emissive = false)
    {
        if (File.Exists(path)) AssetDatabase.DeleteAsset(path);
        Shader shader = Shader.Find("Standard") ?? Shader.Find("Universal Render Pipeline/Lit");
        Material mat = new Material(shader);
        mat.color = color;
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (emissive)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 0.6f);
        }
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    private static GameObject CreateBox(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.localScale = scale;
        if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    private static GameObject CreateCylinder(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.localScale = scale;
        if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    private static Transform CreateWaypoint(string name, Transform parent, Vector3 pos)
    {
        GameObject wp = new GameObject(name);
        wp.transform.SetParent(parent);
        wp.transform.position = pos;
        return wp.transform;
    }

    private static void CreatePointLight(string name, Transform parent, Vector3 pos, Color color, float range, float intensity)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        Light l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.range = range;
        l.intensity = intensity;
    }

    private static void CreateRoomLabel(string name, Transform parent, string text, Vector3 pos)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        TextMesh tm = go.AddComponent<TextMesh>();
        tm.text = text;
        tm.fontSize = 36;
        tm.characterSize = 0.25f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = new Color(0.95f, 0.95f, 0.95f);
    }
}
