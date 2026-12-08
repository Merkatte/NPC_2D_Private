using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

// Authoring only: each menu saves only its explicitly named animation assets or prefabs.
public static class RoleToolAnimationSetup
{
    private const string ControllerPath = "Assets/Animation/NPCGirl_Move.controller";
    private const string OverridePath = "Assets/Animation/Defense/NPCGirlDefense.overrideController";
    private const string HammerPath = "Assets/Animation/DefaultAnim/NPCGirl_HammerWork.anim";
    private const string DefenseHammerPath = "Assets/Animation/Defense/NPCGirl_NPCGirl_HammerWork.anim";
    private const string WorkingParameter = "IsWorking";
    private const string HammerParameter = "IsHammering";
    private static readonly float[] _keyTimes = { 0f, 0.08f, 0.14f, 0.19f, 0.25f, 0.34f, 0.42f };

    [MenuItem("Tools/NPC/Apply Role Tool Poses")]
    public static void ApplyToolPoses()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling &&
            !EditorApplication.isUpdating && !PrefabStageUtility.GetCurrentPrefabStage(),
            "Role tool pose authoring requires an idle Editor outside Play Mode and Prefab Mode.");
        string[] paths = { "Assets/Prefab/InGame/NPCGirl.prefab", "Assets/Prefab/Defense/DefenseNPC.prefab" };
        var contents = new GameObject[paths.Length];
        var changed = new bool[paths.Length];
        try
        {
            // Prepare both isolated contents before the first save. Never save open scenes.
            for (int i = 0; i < paths.Length; i++)
            {
                RequireCleanAsset(paths[i]);
                GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(paths[i]);
                Require(asset, "Required role tool prefab is missing: " + paths[i]);
                foreach (Component component in asset.GetComponentsInChildren<Component>(true))
                    Require(!component || !EditorUtility.IsDirty(component),
                        "Preserve unsaved prefab component edits before authoring: " + paths[i]);
                contents[i] = PrefabUtility.LoadPrefabContents(paths[i]);
                changed[i] = ConfigureToolPoseHierarchy(contents[i]);
                if (changed[i]) ConfigureGuardToolPose(contents[i].GetComponent<NPCComponent>());
            }
            for (int i = 0; i < paths.Length; i++)
                if (changed[i])
                {
                    PrefabUtility.SaveAsPrefabAsset(contents[i], paths[i], out bool success);
                    Require(success, "Could not save role tool prefab: " + paths[i]);
                }
        }
        finally
        {
            foreach (GameObject root in contents)
                if (root) PrefabUtility.UnloadPrefabContents(root);
        }
        Debug.Log("RoleToolAnimationSetup applied role tool pose wiring to NPCGirl and DefenseNPC only. " +
            "Existing wired poses, animation assets and scenes were preserved.");
    }

    // Also used by DefenseSetup on its isolated, unsaved worker copy. No asset is saved here.
    public static bool ConfigureToolPoseHierarchy(GameObject root)
    {
        NPCComponent component = root.GetComponent<NPCComponent>();
        Require(component, "Role tool authoring requires NPCComponent.");
        var data = new SerializedObject(component);
        var renderer = data.FindProperty("_toolRenderer").objectReferenceValue as SpriteRenderer;
        Require(renderer, "Role tool authoring requires the existing tool renderer.");
        Transform visual = root.transform.Find("BodyPose/Visual");
        if (!visual) visual = root.transform.Find("Visual");
        Transform tool = visual ? visual.Find("ToolAnchor/Tool") : null;
        Require(tool, "Role tool authoring requires the existing Visual/ToolAnchor/Tool path.");
        DefenseCombatPresentation presentation = root.GetComponent<DefenseCombatPresentation>();
        Transform rolePose = tool.Find("RolePose");
        if (rolePose)
        {
            Transform motion = rolePose.Find("SwordMotion");
            Transform sprite = motion ? motion.Find("ToolVisual") : null;
            Require(sprite && renderer.transform == sprite &&
                data.FindProperty("_roleToolPose").objectReferenceValue == rolePose &&
                data.FindProperty("_toolVisual").objectReferenceValue == sprite,
                "Existing RolePose hierarchy does not match NPCComponent references; preserve it for inspection.");
            if (presentation)
            {
                var combat = new SerializedObject(presentation);
                Transform assignedMotion = combat.FindProperty("_swordMotion").objectReferenceValue as Transform;
                Require(!assignedMotion || assignedMotion == motion, "Existing sword motion reference differs.");
                bool changed = !assignedMotion;
                combat.FindProperty("_swordMotion").objectReferenceValue = motion;
                combat.FindProperty("_weapon").objectReferenceValue = tool.parent;
                combat.FindProperty("_weaponRenderer").objectReferenceValue = renderer;
                combat.ApplyModifiedPropertiesWithoutUndo();
                return changed;
            }
            return false;
        }
        Require(renderer.transform == tool && !data.FindProperty("_roleToolPose").objectReferenceValue &&
            !data.FindProperty("_toolVisual").objectReferenceValue,
            "Unexpected tool pose references; preserve the existing configuration for inspection.");
        rolePose = CreateToolChild(tool, "RolePose");
        Transform swordMotion = CreateToolChild(rolePose, "SwordMotion");
        Transform toolVisual = CreateToolChild(swordMotion, "ToolVisual");
        SpriteRenderer replacement = toolVisual.gameObject.AddComponent<SpriteRenderer>();
        EditorUtility.CopySerialized(renderer, replacement);
        data.FindProperty("_toolRenderer").objectReferenceValue = replacement;
        data.FindProperty("_roleToolPose").objectReferenceValue = rolePose;
        data.FindProperty("_toolVisual").objectReferenceValue = toolVisual;
        data.ApplyModifiedPropertiesWithoutUndo();
        if (presentation)
        {
            var combat = new SerializedObject(presentation);
            combat.FindProperty("_swordMotion").objectReferenceValue = swordMotion;
            combat.FindProperty("_weapon").objectReferenceValue = tool.parent;
            combat.FindProperty("_weaponRenderer").objectReferenceValue = replacement;
            combat.ApplyModifiedPropertiesWithoutUndo();
        }
        UnityEngine.Object.DestroyImmediate(renderer);
        return true;
    }

    public static void ConfigureGuardToolPose(NPCComponent component)
    {
        var data = new SerializedObject(component);
        SerializedProperty roles = data.FindProperty("_roleTools");
        for (int i = 0; i < roles.arraySize; i++)
        {
            SerializedProperty role = roles.GetArrayElementAtIndex(i);
            if (role.FindPropertyRelative("_role").intValue != (int)NPCType.Guard) continue;
            // ToolCarry is exactly +56, independent of the prefab's saved preview rotation.
            role.FindPropertyRelative("_localPositionOffset").vector3Value =
                Quaternion.Euler(0f, 0f, -56f) * new Vector3(0.22f, -0.30f, 0f);
            role.FindPropertyRelative("_localAngleOffset").floatValue = -156f;
            role.FindPropertyRelative("_gripOffset").vector2Value = new Vector2(0.055f, -0.482f);
        }
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Transform CreateToolChild(Transform parent, string name)
    {
        var child = new GameObject(name);
        child.layer = parent.gameObject.layer;
        child.transform.SetParent(parent, false);
        return child.transform;
    }

    [MenuItem("Tools/NPC/Update Hammer Work Clips")]
    public static void UpdateHammerClips()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling &&
            !EditorApplication.isUpdating && !PrefabStageUtility.GetCurrentPrefabStage(),
            "Hammer clip authoring requires an idle Editor outside Play Mode and Prefab Mode.");
        foreach (string path in new[] { HammerPath, DefenseHammerPath })
        {
            RequireCleanAsset(path);
            Require(AssetDatabase.LoadAssetAtPath<AnimationClip>(path), "Existing hammer clip is required: " + path);
        }
        AnimationClip baseClip = AuthorHammer(HammerPath, "NPCGirl_HammerWork", "Visual");
        AnimationClip defenseClip = AuthorHammer(DefenseHammerPath, "NPCGirl_NPCGirl_HammerWork", "BodyPose/Visual");
        AssetDatabase.SaveAssetIfDirty(baseClip);
        AssetDatabase.SaveAssetIfDirty(defenseClip);
        Debug.Log("RoleToolAnimationSetup updated only the two existing HammerWork clips; controllers were preserved.");
    }

    [MenuItem("Tools/NPC/Apply Role Tool Animations")]
    public static void Apply()
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling &&
            !EditorApplication.isUpdating && !PrefabStageUtility.GetCurrentPrefabStage(),
            "Role tool authoring requires an idle Editor outside Play Mode and Prefab Mode.");
        foreach (string path in new[] { ControllerPath, OverridePath, HammerPath, DefenseHammerPath })
            RequireCleanAsset(path);

        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        AnimatorOverrideController defense = AssetDatabase.LoadAssetAtPath<AnimatorOverrideController>(OverridePath);
        Require(controller && defense && defense.runtimeAnimatorController == controller,
            "Expected the existing NPCGirl controller and its Defense override.");
        RequireParameter(controller, WorkingParameter, true);
        RequireParameter(controller, HammerParameter, false);
        AnimatorStateMachine tool = null;
        foreach (AnimatorControllerLayer layer in controller.layers)
            if (layer.name == "Tool")
            {
                Require(!tool, "More than one Tool layer exists.");
                tool = layer.stateMachine;
            }
        Require(tool, "The Tool layer is missing.");
        AnimatorState carry = FindState(tool, "ToolCarry");
        AnimatorState work = FindState(tool, "ToolWork");
        AnimatorState hammer = FindState(tool, "HammerWork");
        Require(carry && work && carry.motion && work.motion, "Existing carry/work states and clips are required.");
        Require(!hammer || AssetDatabase.GetAssetPath(hammer.motion) == HammerPath,
            "An unrelated HammerWork state already exists.");
        RequireClipPath(HammerPath);
        RequireClipPath(DefenseHammerPath);
        var previousOverrides = new List<KeyValuePair<AnimationClip, AnimationClip>>();
        defense.GetOverrides(previousOverrides);

        AnimationClip baseClip = AuthorHammer(HammerPath, "NPCGirl_HammerWork", "Visual");
        AnimationClip defenseClip = AuthorHammer(DefenseHammerPath, "NPCGirl_NPCGirl_HammerWork", "BodyPose/Visual");
        bool hasHammerParameter = false;
        foreach (AnimatorControllerParameter parameter in controller.parameters)
            hasHammerParameter |= parameter.name == HammerParameter;
        if (!hasHammerParameter) controller.AddParameter(HammerParameter, AnimatorControllerParameterType.Bool);
        if (!hammer) hammer = tool.AddState("HammerWork", new Vector3(450f, 50f, 0f));
        hammer.motion = baseClip;
        hammer.writeDefaultValues = work.writeDefaultValues;
        AnimatorState[] states = { carry, work, hammer };
        foreach (AnimatorState source in states)
            foreach (AnimatorStateTransition transition in source.transitions)
                if (transition.destinationState == carry || transition.destinationState == work ||
                    transition.destinationState == hammer)
                    source.RemoveTransition(transition);

        AddTransition(carry, work, true, false);
        AddTransition(carry, hammer, true, true);
        AddTransition(work, carry, false, null);
        AddTransition(hammer, carry, false, null);
        AddTransition(work, hammer, true, true);
        AddTransition(hammer, work, true, false);

        previousOverrides.RemoveAll(pair => pair.Key == baseClip);
        previousOverrides.Add(new KeyValuePair<AnimationClip, AnimationClip>(baseClip, defenseClip));
        defense.ApplyOverrides(previousOverrides);
        EditorUtility.SetDirty(controller);
        EditorUtility.SetDirty(defense);
        AssetDatabase.SaveAssetIfDirty(baseClip);
        AssetDatabase.SaveAssetIfDirty(defenseClip);
        AssetDatabase.SaveAssetIfDirty(controller);
        AssetDatabase.SaveAssetIfDirty(defense);
        Debug.Log("RoleToolAnimationSetup saved two HammerWork clips, the Tool layer/IsHammering parameter, " +
            "and its Defense override. Farmer clips, other layers, prefabs and scenes were preserved.");
    }

    private static AnimationClip AuthorHammer(string path, string clipName, string visualPath)
    {
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        bool isNew = !clip;
        if (isNew) clip = new AnimationClip { name = clipName };
        clip.ClearCurves();
        clip.frameRate = 60f;
        string toolPath = visualPath + "/ToolAnchor/Tool";
        // The head is sprite-up. Negative Z brings it local-right; both NPC prefabs'
        // root Y180 maps that forward for FacingLeft, and root X-1 mirrors FacingRight.
        SetCurve(clip, toolPath, "localEulerAnglesRaw.z", new[] { -56f, -30f, -20f, -100f, -72f, -88f, -56f });
        SetConstant(clip, toolPath, "localEulerAnglesRaw.x", 0f);
        SetConstant(clip, toolPath, "localEulerAnglesRaw.y", 0f);
        // Preserve the grip pivot and tool scale without inheriting hoe offsets. The loop's
        // forward ready angle intentionally differs from the unchanged ToolCarry angle.
        SetConstant(clip, toolPath, "m_LocalPosition.x", 0f);
        SetConstant(clip, toolPath, "m_LocalPosition.y", 0f);
        SetConstant(clip, toolPath, "m_LocalPosition.z", 0f);
        SetConstant(clip, toolPath, "m_LocalScale.x", 1f);
        SetConstant(clip, toolPath, "m_LocalScale.y", 1f);
        SetConstant(clip, toolPath, "m_LocalScale.z", 1f);
        SetCurve(clip, visualPath, "m_LocalPosition.y", new[] { 0f, 0.015f, 0.025f, -0.035f, 0.01f, -0.015f, 0f });
        SetCurve(clip, visualPath, "m_LocalScale.x", new[] { 1f, 1f, 0.99f, 1.025f, 1f, 1.01f, 1f });
        SetCurve(clip, visualPath, "m_LocalScale.y", new[] { 1f, 1f, 1.02f, 0.96f, 1f, 0.985f, 1f });
        AnimationUtility.SetAnimationEvents(clip, Array.Empty<AnimationEvent>());
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        settings.startTime = 0f;
        settings.stopTime = 0.42f;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        if (isNew) AssetDatabase.CreateAsset(clip, path);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    private static void SetConstant(AnimationClip clip, string path, string property, float value)
        => AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, typeof(Transform), property),
            AnimationCurve.Constant(0f, 0.42f, value));

    private static void SetCurve(AnimationClip clip, string path, string property, float[] values)
    {
        var keys = new Keyframe[_keyTimes.Length];
        for (int i = 0; i < keys.Length; i++) keys[i] = new Keyframe(_keyTimes[i], values[i]);
        var curve = new AnimationCurve(keys);
        // Linear taps avoid spline overshoot and keep the short downstroke distinct from the lift.
        for (int i = 0; i < keys.Length; i++)
        {
            AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.Linear);
            AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.Linear);
        }
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, typeof(Transform), property), curve);
    }

    private static void AddTransition(AnimatorState source, AnimatorState destination, bool working, bool? hammer)
    {
        AnimatorStateTransition transition = source.AddTransition(destination);
        transition.hasExitTime = false;
        transition.hasFixedDuration = true;
        transition.duration = 0f;
        transition.offset = 0f;
        transition.canTransitionToSelf = false;
        transition.AddCondition(working ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0f, WorkingParameter);
        if (hammer.HasValue)
            transition.AddCondition(hammer.Value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0f, HammerParameter);
    }

    private static AnimatorState FindState(AnimatorStateMachine machine, string name)
    {
        AnimatorState result = null;
        foreach (ChildAnimatorState child in machine.states)
            if (child.state.name == name)
            {
                Require(!result, "Duplicate Tool state: " + name);
                result = child.state;
            }
        return result;
    }

    private static void RequireParameter(AnimatorController controller, string name, bool required)
    {
        bool found = false;
        foreach (AnimatorControllerParameter parameter in controller.parameters)
            if (parameter.name == name)
            {
                Require(!found && parameter.type == AnimatorControllerParameterType.Bool,
                    "Expected one bool Animator parameter: " + name);
                found = true;
            }
        Require(found || !required, "Missing Animator parameter: " + name);
    }

    private static void RequireClipPath(string path)
    {
        UnityEngine.Object existing = AssetDatabase.LoadMainAssetAtPath(path);
        Require(!existing || existing is AnimationClip, "Refusing to replace a non-clip asset: " + path);
    }

    private static void RequireCleanAsset(string path)
    {
        foreach (UnityEngine.Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
            Require(!asset || !EditorUtility.IsDirty(asset), "Preserve unsaved asset edits before authoring: " + path);
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
