using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class HospitalSceneAutoUpdater
{
    static HospitalSceneAutoUpdater()
    {
        EditorApplication.delayCall += TryUpgradeOpenHospitalScene;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredEditMode)
        {
            EditorApplication.delayCall += TryUpgradeOpenHospitalScene;
        }
    }

    private static void TryUpgradeOpenHospitalScene()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            return;
        }

        GameObject xrOrigin = GameObject.Find("XR Origin (VR)");
        if (xrOrigin == null)
        {
            return;
        }

        bool needsDoctorUpgrade = GameObject.Find("Chest_Cube") != null
                                  || GameObject.Find("Left_Index_Proximal") == null
                                  || GameObject.Find("Stethoscope_Chestpiece") == null;
        bool needsCameraUpgrade = Vector3.Distance(xrOrigin.transform.position, new Vector3(-1.5f, 0.65f, -3.2f)) > 0.05f
                                  || Quaternion.Angle(xrOrigin.transform.rotation, Quaternion.Euler(65f, 0f, 0f)) > 2f;

        if (!needsDoctorUpgrade && !needsCameraUpgrade)
        {
            return;
        }

        HospitalPropsAndTerminalBuilder.BuildPropsAndTerminal();
        HospitalExperienceSetup.BuildPlayableExperience();
        EditorSceneManager.SaveOpenScenes();

        Debug.Log("[HospitalSceneAutoUpdater] Upgraded open scene with lying XR Origin pose and anatomical doctors with fingers.");
    }
}
