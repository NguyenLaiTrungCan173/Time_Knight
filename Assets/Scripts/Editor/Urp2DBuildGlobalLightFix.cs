using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace TimeKnight.EditorTools
{
    /// <summary>
    /// Safety guard for Unity 6 / URP 17.6 Light2DPrefilteringAnalysis.AnalyzeBuildScenes():
    /// Temporarily disables active Global Light2D components in currently open Editor scenes
    /// before URP's ShaderBuildPreprocessor (order 0) runs, and restores them at order +50
    /// before scenes are exported into the Player build.
    /// </summary>
    internal static class Urp2DBuildGlobalLightState
    {
        private static readonly List<Light2D> DisabledLights = new List<Light2D>();

        public static void DisableOpenSceneGlobalLights()
        {
            int sceneCount = SceneManager.sceneCount;
            for (int i = 0; i < sceneCount; i++)
            {
                Scene s = SceneManager.GetSceneAt(i);
                if (!s.isLoaded) continue;

                foreach (GameObject root in s.GetRootGameObjects())
                {
                    foreach (Light2D light in root.GetComponentsInChildren<Light2D>(true))
                    {
                        if (light != null && light.enabled && light.lightType == Light2D.LightType.Global)
                        {
                            light.enabled = false;
                            if (!DisabledLights.Contains(light))
                                DisabledLights.Add(light);
                        }
                    }
                }
            }

            if (DisabledLights.Count > 0)
            {
                EditorApplication.delayCall -= RestoreOpenSceneGlobalLights;
                EditorApplication.delayCall += RestoreOpenSceneGlobalLights;
            }
        }

        public static void RestoreOpenSceneGlobalLights()
        {
            for (int i = 0; i < DisabledLights.Count; i++)
            {
                if (DisabledLights[i] != null)
                {
                    DisabledLights[i].enabled = true;
                }
            }
            DisabledLights.Clear();
        }
    }

    public class Urp2DBuildGlobalLightGuardBefore : IPreprocessBuildWithContext
    {
        public int callbackOrder => -10000;

        public void OnPreprocessBuild(BuildCallbackContext context)
        {
            Urp2DBuildGlobalLightState.DisableOpenSceneGlobalLights();
        }
    }

    public class Urp2DBuildGlobalLightGuardAfter : IPreprocessBuildWithContext
    {
        public int callbackOrder => 50;

        public void OnPreprocessBuild(BuildCallbackContext context)
        {
            Urp2DBuildGlobalLightState.RestoreOpenSceneGlobalLights();
        }
    }
}
