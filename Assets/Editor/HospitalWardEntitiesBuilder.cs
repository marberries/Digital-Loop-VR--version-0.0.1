using System.Collections.Generic;
using System.IO;
using DigitalCurtain.Hospital;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class HospitalWardEntitiesBuilder
{
    private const string GeneratedMeshFolder = "Assets/GeneratedMeshes";

    [MenuItem("Tools/Hospital Ward/5. Build Doctors (Anatomical Humanoids & Question Marks)")]
    public static void BuildWardEntities()
    {
        PatientBreathingAndIntro intro = Object.FindAnyObjectByType<PatientBreathingAndIntro>(FindObjectsInactive.Include);
        BuildAllThreeQuestionMarkEntities(intro);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }

    public static void BuildAllThreeQuestionMarkEntities(PatientBreathingAndIntro intro)
    {
        GameObject oldGroup = GameObject.Find("Ward_QuestionMark_Entities");
        if (oldGroup != null) Object.DestroyImmediate(oldGroup);

        GameObject oldSingle = GameObject.Find("Mysterious_Handler");
        if (oldSingle != null) Object.DestroyImmediate(oldSingle);

        GameObject oldWardEntities = GameObject.Find("Ward_Entities");
        if (oldWardEntities != null) Object.DestroyImmediate(oldWardEntities);

        EnsureGeneratedMeshFolder();

        GameObject group = new GameObject("Ward_QuestionMark_Entities");

        Material whiteCoatMat = HospitalMaterials.CreateMaterial("Doc_WhiteCoat_Mat", new Color(0.92f, 0.94f, 0.96f), 0.20f, 0f);
        Material darkPantsMat = HospitalMaterials.CreateMaterial("Doc_DarkPants_Mat", new Color(0.16f, 0.18f, 0.22f), 0.28f, 0f);
        Material shoeMat = HospitalMaterials.CreateMaterial("Doc_Shoe_Mat", new Color(0.08f, 0.09f, 0.11f), 0.45f, 0.1f);
        Material scrubShirtMat = HospitalMaterials.CreateMaterial("Doc_ScrubShirt_Mat", new Color(0.19f, 0.36f, 0.44f), 0.22f, 0f);
        Material skinMat = HospitalMaterials.CreateMaterial("Doc_Skin_Mat", new Color(0.82f, 0.65f, 0.55f), 0.32f, 0f);
        Material gloveMat = HospitalMaterials.CreateMaterial("Doc_Glove_Mat", new Color(0.76f, 0.88f, 0.94f), 0.38f, 0.02f);
        Material chromeMat = HospitalMaterials.CreateMaterial("Hospital_Chrome_Mat", new Color(0.82f, 0.84f, 0.87f), 0.92f, 0.95f);
        Material qMarkGlowMat = HospitalMaterials.CreateEmissiveMaterial("Doc_QMark_Mat", Color.white, new Color(0.92f, 0.97f, 1.0f), 4.5f);

        DoctorMeshes meshes = BuildOrLoadDoctorMeshes();

        Transform lead = BuildAnatomicalDoctor(
            group.transform, "Entity_Doctor_Lead", new Vector3(-2.55f, 0f, -1.55f), new Vector3(0f, 160f, 0f),
            whiteCoatMat, darkPantsMat, shoeMat, scrubShirtMat, skinMat, gloveMat, chromeMat, qMarkGlowMat, meshes, true, intro);

        Transform nurse = BuildAnatomicalDoctor(
            group.transform, "Entity_Nurse_Monitor", new Vector3(-0.28f, 0f, -2.05f), new Vector3(0f, 215f, 0f),
            whiteCoatMat, darkPantsMat, shoeMat, scrubShirtMat, skinMat, gloveMat, chromeMat, qMarkGlowMat, meshes, false, null);

        Transform observer = BuildAnatomicalDoctor(
            group.transform, "Entity_Doctor_Observer", new Vector3(-3.35f, 0f, -0.60f), new Vector3(0f, 140f, 0f),
            whiteCoatMat, darkPantsMat, shoeMat, scrubShirtMat, skinMat, gloveMat, chromeMat, qMarkGlowMat, meshes, false, null);

        if (intro != null)
        {
            Undo.RecordObject(intro, "Wire Anatomical Doctor Gaze Targets");
            intro.wardEntities = new[] { lead, nurse, observer };
            EditorUtility.SetDirty(intro);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("[HospitalWardEntitiesBuilder] Built 3 anatomical humanoid doctors with full hand/finger rigs and emissive 3D TMP '?' heads.");
    }

    public static Transform BuildAnatomicalDoctor(
        Transform parent, string name, Vector3 worldPos, Vector3 eulerRot,
        Material coatMat, Material pantsMat, Material shoeMat, Material scrubMat,
        Material skinMat, Material gloveMat, Material chromeMat, Material qMarkMat, DoctorMeshes meshes,
        bool isLeadHandler, PatientBreathingAndIntro intro)
    {
        GameObject root = new GameObject(name);
        root.transform.SetParent(parent, false);
        root.transform.position = worldPos;
        root.transform.rotation = Quaternion.Euler(eulerRot);

        // 1. Pelvis / Hips
        GameObject hips = CreateBone(root.transform, "Hips", new Vector3(0f, 0.94f, 0f), Vector3.zero);
        AttachMesh(hips.transform, "Pelvis_Mesh", meshes.pelvis, new Vector3(0f, 0.02f, 0f), Vector3.zero, Vector3.one, coatMat);

        // 2. Legs (UpperLeg -> LowerLeg -> Foot)
        BuildLegRig(hips.transform, "Left", -0.105f, meshes, pantsMat, shoeMat);
        BuildLegRig(hips.transform, "Right", 0.105f, meshes, pantsMat, shoeMat);

        // 3. Spine -> Chest -> Neck -> Head_QuestionMark
        GameObject spine = CreateBone(hips.transform, "Spine", new Vector3(0f, 0.08f, 0f), Vector3.zero);
        AttachMesh(spine.transform, "Coat_Waist_Mesh", meshes.waistCoat, Vector3.zero, Vector3.zero, Vector3.one, coatMat);

        GameObject chest = CreateBone(spine.transform, "Chest", new Vector3(0f, 0.19f, 0f), new Vector3(isLeadHandler ? 6f : 3f, 0f, 0f));
        AttachMesh(chest.transform, "Coat_Chest_Mesh", meshes.chestCoat, Vector3.zero, Vector3.zero, Vector3.one, coatMat);
        AttachMesh(chest.transform, "Scrub_VNeck_Mesh", meshes.scrubInset, new Vector3(0f, 0.16f, 0.105f), Vector3.zero, Vector3.one, scrubMat);
        AttachMesh(chest.transform, "Coat_Collar_L", meshes.collar, new Vector3(-0.075f, 0.25f, 0.06f), new Vector3(16f, -18f, 18f), Vector3.one, coatMat);
        AttachMesh(chest.transform, "Coat_Collar_R", meshes.collar, new Vector3(0.075f, 0.25f, 0.06f), new Vector3(16f, 18f, -18f), Vector3.one, coatMat);
        AttachMesh(chest.transform, "ID_Badge_Card", meshes.badge, new Vector3(0.11f, 0.13f, 0.135f), Vector3.zero, Vector3.one, gloveMat);
        AttachMesh(chest.transform, "Stethoscope_Tube_L", meshes.stethTube, new Vector3(-0.082f, 0.14f, 0.115f), new Vector3(14f, 0f, -10f), Vector3.one, shoeMat);
        AttachMesh(chest.transform, "Stethoscope_Tube_R", meshes.stethTube, new Vector3(0.082f, 0.14f, 0.115f), new Vector3(14f, 0f, 10f), Vector3.one, shoeMat);
        AttachMesh(chest.transform, "Stethoscope_Chestpiece", meshes.stethDisk, new Vector3(-0.065f, 0.01f, 0.145f), new Vector3(90f, 0f, 0f), Vector3.one, chromeMat);

        GameObject neck = CreateBone(chest.transform, "Neck", new Vector3(0f, 0.31f, 0f), Vector3.zero);
        AttachMesh(neck.transform, "Neck_Mesh", meshes.neck, new Vector3(0f, 0.045f, 0f), Vector3.zero, Vector3.one, skinMat);

        GameObject head = CreateBone(neck.transform, "Head_QuestionMark", new Vector3(0f, 0.24f, 0f), Vector3.zero);
        head.AddComponent<LookAtPlayer>();
        BuildQuestionMark(head.transform, qMarkMat);

        // 4. Arms & Anatomical Hands with Fingers (Shoulder -> UpperArm -> Forearm -> Hand -> 5 Fingers x 3 Phalanges)
        Transform leftUpperArm;
        Transform leftHand = BuildArmAndHandRig(
            chest.transform, "Left", -1f, isLeadHandler,
            meshes, coatMat, gloveMat, out leftUpperArm);

        Transform rightUpperArm;
        Transform rightHand = BuildArmAndHandRig(
            chest.transform, "Right", 1f, isLeadHandler,
            meshes, coatMat, gloveMat, out rightUpperArm);

        // 5. Build Humanoid Avatar & Animator (no controller so script poses stay authoritative)
        Avatar humanAvatar = BuildDoctorHumanoidAvatar(root);
        if (humanAvatar != null)
        {
            Animator animator = root.AddComponent<Animator>();
            animator.avatar = humanAvatar;
            animator.applyRootMotion = false;
        }

        // 6. Clean collider + Idle component
        CapsuleCollider bodyCollider = root.AddComponent<CapsuleCollider>();
        bodyCollider.center = new Vector3(0f, 0.95f, 0f);
        bodyCollider.height = 1.9f;
        bodyCollider.radius = 0.28f;

        WardEntityIdle idle = root.AddComponent<WardEntityIdle>();
        idle.torsoTransform = chest.transform;
        idle.headTransform = head.transform;
        idle.phaseOffset = worldPos.x * 1.3f;

        if (isLeadHandler && intro != null)
        {
            intro.handlerRoot = root.transform;
            intro.handlerTorso = chest.transform;
            intro.handlerLeftArm = leftUpperArm;
            intro.handlerRightArm = rightUpperArm;
            intro.handlerLeftHand = leftHand;
            intro.handlerRightHand = rightHand;
            intro.handlerIdle = idle;
        }

        return root.transform;
    }

    private static void BuildLegRig(
        Transform hips, string sidePrefix, float hipX,
        DoctorMeshes meshes, Material pantsMat, Material shoeMat)
    {
        GameObject upperLeg = CreateBone(hips, $"{sidePrefix}UpperLeg", new Vector3(hipX, -0.02f, 0f), Vector3.zero);
        AttachMesh(upperLeg.transform, $"{sidePrefix}_Thigh_Mesh", meshes.thigh, Vector3.zero, Vector3.zero, Vector3.one, pantsMat);

        GameObject lowerLeg = CreateBone(upperLeg.transform, $"{sidePrefix}LowerLeg", new Vector3(0f, -0.43f, 0f), Vector3.zero);
        AttachMesh(lowerLeg.transform, $"{sidePrefix}_Calf_Mesh", meshes.calf, Vector3.zero, Vector3.zero, Vector3.one, pantsMat);

        GameObject foot = CreateBone(lowerLeg.transform, $"{sidePrefix}Foot", new Vector3(0f, -0.43f, 0f), Vector3.zero);
        AttachMesh(foot.transform, $"{sidePrefix}_Shoe_Mesh", meshes.shoe, new Vector3(0f, -0.03f, 0.055f), Vector3.zero, Vector3.one, shoeMat);
    }

    private static Transform BuildArmAndHandRig(
        Transform chest, string sidePrefix, float sideSign, bool isLeadHandler,
        DoctorMeshes meshes, Material coatMat, Material gloveMat, out Transform upperArmTransform)
    {
        GameObject shoulder = CreateBone(chest, $"{sidePrefix}Shoulder", new Vector3(sideSign * 0.14f, 0.24f, 0f), Vector3.zero);
        AttachMesh(shoulder.transform, $"{sidePrefix}_ShoulderCap_Mesh", meshes.shoulderCap, new Vector3(sideSign * 0.04f, 0f, 0f), Vector3.zero, Vector3.one, coatMat);

        Vector3 upperArmEuler = isLeadHandler
            ? new Vector3(-30f, -sideSign * 15f, sideSign * 10f)
            : new Vector3(-10f, -sideSign * 8f, sideSign * 12f);

        GameObject upperArm = CreateBone(shoulder.transform, $"{sidePrefix}UpperArm", new Vector3(sideSign * 0.095f, -0.01f, 0f), upperArmEuler);
        AttachMesh(upperArm.transform, $"{sidePrefix}_UpperArm_Mesh", meshes.upperArm, Vector3.zero, Vector3.zero, Vector3.one, coatMat);
        upperArmTransform = upperArm.transform;

        Vector3 forearmEuler = isLeadHandler
            ? new Vector3(-32f, sideSign * 12f, 0f)
            : new Vector3(-18f, sideSign * 6f, 0f);

        GameObject forearm = CreateBone(upperArm.transform, $"{sidePrefix}Forearm", new Vector3(0f, -0.28f, 0f), forearmEuler);
        AttachMesh(forearm.transform, $"{sidePrefix}_Forearm_Mesh", meshes.forearm, Vector3.zero, Vector3.zero, Vector3.one, coatMat);

        Vector3 handEuler = isLeadHandler
            ? new Vector3(0f, sideSign * -18f, sideSign * -22f)
            : new Vector3(0f, 0f, sideSign * -10f);

        GameObject hand = CreateBone(forearm.transform, $"{sidePrefix}Hand", new Vector3(0f, -0.26f, 0f), handEuler);
        AttachMesh(hand.transform, $"{sidePrefix}_Palm_Mesh", meshes.palm, new Vector3(0f, -0.042f, 0f), Vector3.zero, Vector3.one, gloveMat);

        // Five anatomical fingers parented to the Hand bone: Thumb, Index, Middle, Ring, Little
        BuildFingerChain(hand.transform, sidePrefix, sideSign, "Thumb",
            new Vector3(-sideSign * 0.036f, -0.028f, 0.014f),
            new Vector3(12f, sideSign * -32f, sideSign * -38f),
            0.022f, 0.018f, 0.015f, 0.0085f, 18f, meshes.phalanx, gloveMat);

        BuildFingerChain(hand.transform, sidePrefix, sideSign, "Index",
            new Vector3(-sideSign * 0.025f, -0.084f, 0.008f),
            new Vector3(14f, 0f, sideSign * -4f),
            0.028f, 0.020f, 0.015f, 0.0068f, 22f, meshes.phalanx, gloveMat);

        BuildFingerChain(hand.transform, sidePrefix, sideSign, "Middle",
            new Vector3(-sideSign * 0.008f, -0.087f, 0.009f),
            new Vector3(16f, 0f, 0f),
            0.031f, 0.022f, 0.016f, 0.0070f, 24f, meshes.phalanx, gloveMat);

        BuildFingerChain(hand.transform, sidePrefix, sideSign, "Ring",
            new Vector3(sideSign * 0.009f, -0.085f, 0.008f),
            new Vector3(18f, 0f, sideSign * 3f),
            0.028f, 0.020f, 0.015f, 0.0066f, 26f, meshes.phalanx, gloveMat);

        BuildFingerChain(hand.transform, sidePrefix, sideSign, "Little",
            new Vector3(sideSign * 0.025f, -0.080f, 0.006f),
            new Vector3(20f, 0f, sideSign * 7f),
            0.022f, 0.016f, 0.013f, 0.0058f, 28f, meshes.phalanx, gloveMat);

        return hand.transform;
    }

    private static void BuildFingerChain(
        Transform hand, string sidePrefix, float sideSign, string fingerName,
        Vector3 baseLocalPos, Vector3 baseEuler,
        float len1, float len2, float len3, float radius, float curlDeg,
        Mesh phalanxMesh, Material gloveMat)
    {
        GameObject fingerRoot = CreateBone(hand, fingerName, baseLocalPos, baseEuler);

        GameObject proximal = CreateBone(fingerRoot.transform, $"{sidePrefix}_{fingerName}_Proximal", Vector3.zero, Vector3.zero);
        AttachScaledPhalanx(proximal.transform, phalanxMesh, radius, len1, gloveMat);

        GameObject intermediate = CreateBone(proximal.transform, $"{sidePrefix}_{fingerName}_Intermediate", new Vector3(0f, -len1, 0f), new Vector3(curlDeg, 0f, 0f));
        AttachScaledPhalanx(intermediate.transform, phalanxMesh, radius * 0.88f, len2, gloveMat);

        GameObject distal = CreateBone(intermediate.transform, $"{sidePrefix}_{fingerName}_Distal", new Vector3(0f, -len2, 0f), new Vector3(curlDeg * 0.9f, 0f, 0f));
        AttachScaledPhalanx(distal.transform, phalanxMesh, radius * 0.75f, len3, gloveMat);
    }

    private static void AttachScaledPhalanx(Transform bone, Mesh phalanxMesh, float radius, float length, Material mat)
    {
        GameObject meshObj = new GameObject("Segment");
        meshObj.transform.SetParent(bone, false);
        meshObj.transform.localPosition = Vector3.zero;
        meshObj.transform.localRotation = Quaternion.identity;
        meshObj.transform.localScale = new Vector3(radius * 2f, length, radius * 2f);

        MeshFilter mf = meshObj.AddComponent<MeshFilter>();
        mf.sharedMesh = phalanxMesh;
        MeshRenderer mr = meshObj.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
    }

    private static Avatar BuildDoctorHumanoidAvatar(GameObject root)
    {
        Transform[] allTransforms = root.GetComponentsInChildren<Transform>(true);
        List<SkeletonBone> skeletonBones = new List<SkeletonBone>(allTransforms.Length);
        Dictionary<string, Transform> byName = new Dictionary<string, Transform>(allTransforms.Length);

        for (int i = 0; i < allTransforms.Length; i++)
        {
            Transform tr = allTransforms[i];
            if (!byName.ContainsKey(tr.name))
            {
                byName.Add(tr.name, tr);
            }
            skeletonBones.Add(new SkeletonBone
            {
                name = tr.name,
                position = tr.localPosition,
                rotation = tr.localRotation,
                scale = tr.localScale
            });
        }

        List<HumanBone> humanBones = new List<HumanBone>();
        AddHumanBone(humanBones, byName, "Hips", "Hips");
        AddHumanBone(humanBones, byName, "Spine", "Spine");
        AddHumanBone(humanBones, byName, "Chest", "Chest");
        AddHumanBone(humanBones, byName, "Neck", "Neck");
        AddHumanBone(humanBones, byName, "Head", "Head_QuestionMark");

        AddHumanBone(humanBones, byName, "LeftUpperLeg", "LeftUpperLeg");
        AddHumanBone(humanBones, byName, "LeftLowerLeg", "LeftLowerLeg");
        AddHumanBone(humanBones, byName, "LeftFoot", "LeftFoot");
        AddHumanBone(humanBones, byName, "RightUpperLeg", "RightUpperLeg");
        AddHumanBone(humanBones, byName, "RightLowerLeg", "RightLowerLeg");
        AddHumanBone(humanBones, byName, "RightFoot", "RightFoot");

        AddHumanBone(humanBones, byName, "LeftShoulder", "LeftShoulder");
        AddHumanBone(humanBones, byName, "LeftUpperArm", "LeftUpperArm");
        AddHumanBone(humanBones, byName, "LeftLowerArm", "LeftForearm");
        AddHumanBone(humanBones, byName, "LeftHand", "LeftHand");

        AddHumanBone(humanBones, byName, "RightShoulder", "RightShoulder");
        AddHumanBone(humanBones, byName, "RightUpperArm", "RightUpperArm");
        AddHumanBone(humanBones, byName, "RightLowerArm", "RightForearm");
        AddHumanBone(humanBones, byName, "RightHand", "RightHand");

        string[] fingers = { "Thumb", "Index", "Middle", "Ring", "Little" };
        for (int i = 0; i < fingers.Length; i++)
        {
            string f = fingers[i];
            AddHumanBone(humanBones, byName, $"Left {f} Proximal", $"Left_{f}_Proximal");
            AddHumanBone(humanBones, byName, $"Left {f} Intermediate", $"Left_{f}_Intermediate");
            AddHumanBone(humanBones, byName, $"Left {f} Distal", $"Left_{f}_Distal");

            AddHumanBone(humanBones, byName, $"Right {f} Proximal", $"Right_{f}_Proximal");
            AddHumanBone(humanBones, byName, $"Right {f} Intermediate", $"Right_{f}_Intermediate");
            AddHumanBone(humanBones, byName, $"Right {f} Distal", $"Right_{f}_Distal");
        }

        HumanDescription desc = new HumanDescription
        {
            human = humanBones.ToArray(),
            skeleton = skeletonBones.ToArray(),
            upperArmTwist = 0.5f,
            lowerArmTwist = 0.5f,
            upperLegTwist = 0.5f,
            lowerLegTwist = 0.5f,
            armStretch = 0.05f,
            legStretch = 0.05f,
            feetSpacing = 0f,
            hasTranslationDoF = false
        };

        Avatar avatar = AvatarBuilder.BuildHumanAvatar(root, desc);
        if (avatar != null && avatar.isValid && avatar.isHuman)
        {
            avatar.name = $"{root.name}_Avatar";
            string avatarPath = $"{GeneratedMeshFolder}/{root.name}_Avatar.asset";
            Avatar existing = AssetDatabase.LoadAssetAtPath<Avatar>(avatarPath);
            if (existing != null) AssetDatabase.DeleteAsset(avatarPath);
            AssetDatabase.CreateAsset(avatar, avatarPath);
            return AssetDatabase.LoadAssetAtPath<Avatar>(avatarPath);
        }

        if (avatar != null) Object.DestroyImmediate(avatar);
        Debug.LogWarning($"[HospitalWardEntitiesBuilder] Humanoid avatar validation failed for {root.name}; rig hierarchy preserved without Avatar asset.");
        return null;
    }

    private static void AddHumanBone(List<HumanBone> list, Dictionary<string, Transform> byName, string humanName, string boneName)
    {
        if (!byName.ContainsKey(boneName)) return;
        list.Add(new HumanBone
        {
            humanName = humanName,
            boneName = boneName,
            limit = new HumanLimit { useDefaultValues = true }
        });
    }

    /// <summary>
    /// A real 3D "?" rendered with TextMeshPro and a dedicated emissive glow material.
    /// Rotated 180 on Y so LookAtPlayer (+Z toward camera) points the front face (-Z) at the player.
    /// </summary>
    private static void BuildQuestionMark(Transform parent, Material glowMaterial)
    {
        GameObject textObject = new GameObject("QMark_Text");
        textObject.transform.SetParent(parent, false);
        textObject.transform.localPosition = Vector3.zero;
        textObject.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

        TextMeshPro text = textObject.AddComponent<TextMeshPro>();
        TMP_FontAsset font = LoadDefaultTmpFont();
        if (font != null) text.font = font;

        text.text = "?";
        text.fontSize = 72f;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.enableAutoSizing = false;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Overflow;
        text.rectTransform.sizeDelta = new Vector2(1f, 1f);

        Material baseFontMat = text.fontSharedMaterial != null ? text.fontSharedMaterial : (font != null ? font.material : null);
        if (baseFontMat != null)
        {
            string matPath = $"{GeneratedMeshFolder}/Doc_QMark_TMP_Emissive.mat";
            Material qMarkTmpMat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (qMarkTmpMat == null)
            {
                qMarkTmpMat = new Material(baseFontMat);
                AssetDatabase.CreateAsset(qMarkTmpMat, matPath);
            }

            qMarkTmpMat.SetColor("_FaceColor", new Color(2.2f, 2.3f, 2.5f, 1f));
            qMarkTmpMat.EnableKeyword("GLOW_ON");
            qMarkTmpMat.SetColor("_GlowColor", new Color(1.4f, 1.8f, 2.4f, 1f));
            qMarkTmpMat.SetFloat("_GlowOffset", 0.15f);
            qMarkTmpMat.SetFloat("_GlowOuter", 0.35f);
            qMarkTmpMat.SetFloat("_GlowPower", 0.9f);
            EditorUtility.SetDirty(qMarkTmpMat);

            text.fontSharedMaterial = qMarkTmpMat;
        }
        else if (glowMaterial != null)
        {
            text.fontSharedMaterial = glowMaterial;
        }

        text.ForceMeshUpdate();

        float glyphHeight = text.textBounds.size.y;
        if (glyphHeight > 0.0001f)
        {
            float scale = 0.62f / glyphHeight;
            textObject.transform.localScale = Vector3.one * scale;
        }
    }

    private static TMP_FontAsset LoadDefaultTmpFont()
    {
        TMP_FontAsset font = null;
        try
        {
            font = TMP_Settings.defaultFontAsset;
        }
        catch
        {
            font = null;
        }

        if (font != null) return font;

        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/SharedAssets/TextMeshPro/Resources/FontsAndMaterials/LiberationSansSDF.asset");
        if (font != null) return font;

        return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/SharedAssets/TextMeshPro/Resources/Fonts & Materials/LiberationSans SDF.asset");
    }

    private static GameObject CreateBone(Transform parent, string name, Vector3 localPos, Vector3 localEuler)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = localPos;
        obj.transform.localRotation = Quaternion.Euler(localEuler);
        return obj;
    }

    private static void AttachMesh(Transform parent, string name, Mesh mesh, Vector3 localPos, Vector3 localEuler, Vector3 localScale, Material mat)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = localPos;
        obj.transform.localRotation = Quaternion.Euler(localEuler);
        obj.transform.localScale = localScale;

        MeshFilter mf = obj.AddComponent<MeshFilter>();
        mf.sharedMesh = mesh;
        MeshRenderer mr = obj.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
    }

    private static void EnsureGeneratedMeshFolder()
    {
        if (!AssetDatabase.IsValidFolder(GeneratedMeshFolder))
        {
            AssetDatabase.CreateFolder("Assets", "GeneratedMeshes");
        }
    }

    public sealed class DoctorMeshes
    {
        public Mesh pelvis;
        public Mesh waistCoat;
        public Mesh chestCoat;
        public Mesh scrubInset;
        public Mesh collar;
        public Mesh neck;
        public Mesh thigh;
        public Mesh calf;
        public Mesh shoe;
        public Mesh shoulderCap;
        public Mesh upperArm;
        public Mesh forearm;
        public Mesh palm;
        public Mesh phalanx;
        public Mesh badge;
        public Mesh stethTube;
        public Mesh stethDisk;
    }

    private static DoctorMeshes BuildOrLoadDoctorMeshes()
    {
        return new DoctorMeshes
        {
            pelvis = SaveMeshAsset("DocMesh_Pelvis", CreateTaperedLimbMesh(0.185f, 0.145f, 0.22f, 0.08f, -0.14f, 1.35f, 0.9f)),
            waistCoat = SaveMeshAsset("DocMesh_WaistCoat", CreateTaperedTorsoMesh(0.20f, 0.14f, 0.18f, 0.125f, 0.22f, 0f)),
            chestCoat = SaveMeshAsset("DocMesh_ChestCoat", CreateTaperedTorsoMesh(0.18f, 0.125f, 0.24f, 0.135f, 0.34f, 0.01f)),
            scrubInset = SaveMeshAsset("DocMesh_ScrubInset", CreateWedgeMesh(0.11f, 0.16f, 0.03f)),
            collar = SaveMeshAsset("DocMesh_Collar", CreateWedgeMesh(0.055f, 0.11f, 0.02f)),
            neck = SaveMeshAsset("DocMesh_Neck", CreateTaperedLimbMesh(0.056f, 0.048f, 0.11f, 0f, 0f, 1f, 1f)),
            thigh = SaveMeshAsset("DocMesh_Thigh", CreateTaperedLimbMesh(0.088f, 0.062f, 0.43f, 0f, -0.43f, 1.0f, 1.05f)),
            calf = SaveMeshAsset("DocMesh_Calf", CreateTaperedLimbMesh(0.064f, 0.044f, 0.43f, 0f, -0.43f, 1.0f, 1.05f)),
            shoe = SaveMeshAsset("DocMesh_Shoe", CreateShoeMesh(0.095f, 0.068f, 0.23f)),
            shoulderCap = SaveMeshAsset("DocMesh_ShoulderCap", CreateEllipsoidMesh(0.082f, 0.078f, 0.082f)),
            upperArm = SaveMeshAsset("DocMesh_UpperArm", CreateTaperedLimbMesh(0.066f, 0.052f, 0.28f, 0f, -0.28f, 1f, 1f)),
            forearm = SaveMeshAsset("DocMesh_Forearm", CreateTaperedLimbMesh(0.053f, 0.038f, 0.26f, 0f, -0.26f, 1f, 0.92f)),
            palm = SaveMeshAsset("DocMesh_Palm", CreateTaperedTorsoMesh(0.042f, 0.018f, 0.034f, 0.015f, 0.082f, 0f)),
            phalanx = SaveMeshAsset("DocMesh_Phalanx", CreateTaperedLimbMesh(0.50f, 0.36f, 1.0f, 0f, -1.0f, 1f, 1f)),
            badge = SaveMeshAsset("DocMesh_Badge", CreateWedgeMesh(0.068f, 0.044f, 0.008f)),
            stethTube = SaveMeshAsset("DocMesh_StethTube", CreateTaperedLimbMesh(0.011f, 0.010f, 0.28f, 0.14f, -0.14f, 1f, 1f)),
            stethDisk = SaveMeshAsset("DocMesh_StethDisk", CreateTaperedLimbMesh(0.024f, 0.024f, 0.012f, 0.006f, -0.006f, 1f, 1f))
        };
    }

    private static Mesh SaveMeshAsset(string assetName, Mesh mesh)
    {
        mesh.name = assetName;
        string path = $"{GeneratedMeshFolder}/{assetName}.asset";
        Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null)
        {
            existing.Clear();
            EditorUtility.CopySerialized(mesh, existing);
            Object.DestroyImmediate(mesh);
            EditorUtility.SetDirty(existing);
            return existing;
        }

        AssetDatabase.CreateAsset(mesh, path);
        return AssetDatabase.LoadAssetAtPath<Mesh>(path);
    }

    private static Mesh CreateTaperedLimbMesh(float topRadius, float bottomRadius, float height, float yTop, float yBottom, float scaleX, float scaleZ)
    {
        if (Mathf.Approximately(yTop, 0f) && Mathf.Approximately(yBottom, 0f))
        {
            yBottom = 0f;
            yTop = height;
        }

        const int radialSegs = 14;
        const int rings = 5;
        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();

        for (int r = 0; r <= rings; r++)
        {
            float v = (float)r / rings;
            float y = Mathf.Lerp(yTop, yBottom, v);
            float bulge = Mathf.Sin(v * Mathf.PI) * 0.08f;
            float rad = Mathf.Lerp(topRadius, bottomRadius, v) * (1f + bulge);
            if (r == 0 || r == rings) rad *= 0.85f;

            for (int s = 0; s < radialSegs; s++)
            {
                float angle = (float)s / radialSegs * Mathf.PI * 2f;
                verts.Add(new Vector3(Mathf.Cos(angle) * rad * scaleX, y, Mathf.Sin(angle) * rad * scaleZ));
            }
        }

        int topCenter = verts.Count;
        verts.Add(new Vector3(0f, yTop + topRadius * 0.15f, 0f));
        int botCenter = verts.Count;
        verts.Add(new Vector3(0f, yBottom - bottomRadius * 0.15f, 0f));

        for (int s = 0; s < radialSegs; s++)
        {
            int next = (s + 1) % radialSegs;
            tris.Add(topCenter);
            tris.Add(next);
            tris.Add(s);
        }

        for (int r = 0; r < rings; r++)
        {
            int rowA = r * radialSegs;
            int rowB = (r + 1) * radialSegs;
            for (int s = 0; s < radialSegs; s++)
            {
                int next = (s + 1) % radialSegs;
                tris.Add(rowA + s);
                tris.Add(rowA + next);
                tris.Add(rowB + next);

                tris.Add(rowA + s);
                tris.Add(rowB + next);
                tris.Add(rowB + s);
            }
        }

        int lastRow = rings * radialSegs;
        for (int s = 0; s < radialSegs; s++)
        {
            int next = (s + 1) % radialSegs;
            tris.Add(botCenter);
            tris.Add(lastRow + s);
            tris.Add(lastRow + next);
        }

        Mesh m = new Mesh();
        m.SetVertices(verts);
        m.SetTriangles(tris, 0);
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    private static Mesh CreateTaperedTorsoMesh(float botRx, float botRz, float topRx, float topRz, float height, float zOffsetTop)
    {
        const int radialSegs = 18;
        const int rings = 4;
        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();

        for (int r = 0; r <= rings; r++)
        {
            float v = (float)r / rings;
            float y = Mathf.Lerp(-height * 0.5f, height * 0.5f, v);
            float rx = Mathf.Lerp(botRx, topRx, v);
            float rz = Mathf.Lerp(botRz, topRz, v);
            float zShift = Mathf.Lerp(0f, zOffsetTop, v);

            for (int s = 0; s < radialSegs; s++)
            {
                float angle = (float)s / radialSegs * Mathf.PI * 2f;
                verts.Add(new Vector3(Mathf.Cos(angle) * rx, y, Mathf.Sin(angle) * rz + zShift));
            }
        }

        int botCenter = verts.Count;
        verts.Add(new Vector3(0f, -height * 0.5f, 0f));
        int topCenter = verts.Count;
        verts.Add(new Vector3(0f, height * 0.5f, zOffsetTop));

        for (int s = 0; s < radialSegs; s++)
        {
            int next = (s + 1) % radialSegs;
            tris.Add(botCenter);
            tris.Add(s);
            tris.Add(next);
        }

        for (int r = 0; r < rings; r++)
        {
            int rowA = r * radialSegs;
            int rowB = (r + 1) * radialSegs;
            for (int s = 0; s < radialSegs; s++)
            {
                int next = (s + 1) % radialSegs;
                tris.Add(rowA + s);
                tris.Add(rowB + next);
                tris.Add(rowA + next);

                tris.Add(rowA + s);
                tris.Add(rowB + s);
                tris.Add(rowB + next);
            }
        }

        int lastRow = rings * radialSegs;
        for (int s = 0; s < radialSegs; s++)
        {
            int next = (s + 1) % radialSegs;
            tris.Add(topCenter);
            tris.Add(lastRow + next);
            tris.Add(lastRow + s);
        }

        Mesh m = new Mesh();
        m.SetVertices(verts);
        m.SetTriangles(tris, 0);
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    private static Mesh CreateWedgeMesh(float width, float height, float depth)
    {
        float hw = width * 0.5f;
        float hh = height * 0.5f;
        float hd = depth * 0.5f;

        Vector3[] verts = new Vector3[]
        {
            new Vector3(-hw * 0.35f, -hh, -hd), new Vector3(hw * 0.35f, -hh, -hd), new Vector3(hw, hh, -hd), new Vector3(-hw, hh, -hd),
            new Vector3(-hw * 0.35f, -hh,  hd), new Vector3(hw * 0.35f, -hh,  hd), new Vector3(hw, hh,  hd), new Vector3(-hw, hh,  hd)
        };
        int[] tris = new int[]
        {
            0, 2, 1, 0, 3, 2,
            4, 5, 6, 4, 6, 7,
            3, 7, 6, 3, 6, 2,
            0, 1, 5, 0, 5, 4,
            0, 4, 7, 0, 7, 3,
            1, 2, 6, 1, 6, 5
        };

        Mesh m = new Mesh();
        m.vertices = verts;
        m.triangles = tris;
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    private static Mesh CreateShoeMesh(float width, float height, float length)
    {
        return CreateTaperedTorsoMesh(width * 0.45f, length * 0.5f, width * 0.38f, length * 0.38f, height, -length * 0.06f);
    }

    private static Mesh CreateEllipsoidMesh(float rx, float ry, float rz)
    {
        GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Mesh src = temp.GetComponent<MeshFilter>().sharedMesh;
        Vector3[] v = src.vertices;
        for (int i = 0; i < v.Length; i++)
        {
            v[i] = new Vector3(v[i].x * rx * 2f, v[i].y * ry * 2f, v[i].z * rz * 2f);
        }
        Mesh m = new Mesh();
        m.vertices = v;
        m.triangles = src.triangles;
        m.uv = src.uv;
        m.RecalculateNormals();
        m.RecalculateBounds();
        Object.DestroyImmediate(temp);
        return m;
    }
}
