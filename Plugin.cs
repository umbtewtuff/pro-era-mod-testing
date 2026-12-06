using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NFLProEra2TestMod
{
    [BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PLUGIN_GUID = "com.user.nflproera2.testmod";
        public const string PLUGIN_NAME = "NFLProEra2_TestMod";
        public const string PLUGIN_VERSION = "1.0.0";

        public static ManualLogSource Log;

        private float displayTimer = 0f;
        private bool speedApplied = false;
        private float originalSpeed = -1f;

        private void Awake()
        {
            Log = Logger;
            Log.LogInfo($"Plugin {PLUGIN_NAME} ({PLUGIN_VERSION}) initialized successfully.");

            SceneManager.sceneLoaded += OnSceneLoaded;

            Harmony harmony = new Harmony(PLUGIN_GUID);
            harmony.PatchAll();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            displayTimer = 5.0f;
            speedApplied = false;
            originalSpeed = -1f;
            Log.LogInfo($"Scene loaded: '{scene.name}'. UI timer reset to 5s, speed boost flag cleared.");
        }

        private void Update()
        {
            if (displayTimer > 0f)
            {
                displayTimer -= Time.deltaTime;
            }

            if (!speedApplied)
            {
                TryApplySpeedMultiplier();
            }
        }

        private void TryApplySpeedMultiplier()
        {
            MonoBehaviour[] allComponents = FindObjectsOfType<MonoBehaviour>();

            foreach (MonoBehaviour comp in allComponents)
            {
                if (comp == null) continue;

                Type compType = comp.GetType();
                string typeName = compType.Name.ToLower();

                if (typeName.Contains("playercontroller") || 
                    typeName.Contains("locomotion") || 
                    typeName.Contains("movement") || 
                    typeName.Contains("continuousmove") ||
                    typeName.Contains("vrplayer"))
                {
                    PropertyInfo speedProp = compType.GetProperty("moveSpeed", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)
                                           ?? compType.GetProperty("speed", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

                    FieldInfo speedField = compType.GetField("moveSpeed", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)
                                         ?? compType.GetField("speed", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)
                                         ?? compType.GetField("m_MoveSpeed", BindingFlags.NonPublic | BindingFlags.Instance)
                                         ?? compType.GetField("_moveSpeed", BindingFlags.NonPublic | BindingFlags.Instance);

                    if (speedProp != null && speedProp.CanRead && speedProp.CanWrite)
                    {
                        float currentVal = Convert.ToSingle(speedProp.GetValue(comp));
                        if (currentVal > 0f)
                        {
                            originalSpeed = currentVal;
                            float modifiedSpeed = originalSpeed * 1.15f;
                            speedProp.SetValue(comp, modifiedSpeed);
                            speedApplied = true;
                            Log.LogInfo($"Successfully applied 1.15x speed multiplier to property '{speedProp.Name}' on component '{compType.Name}'. Original: {originalSpeed}, Modified: {modifiedSpeed}");
                            break;
                        }
                    }
                    else if (speedField != null)
                    {
                        float currentVal = Convert.ToSingle(speedField.GetValue(comp));
                        if (currentVal > 0f)
                        {
                            originalSpeed = currentVal;
                            float modifiedSpeed = originalSpeed * 1.15f;
                            speedField.SetValue(comp, modifiedSpeed);
                            speedApplied = true;
                            Log.LogInfo($"Successfully applied 1.15x speed multiplier to field '{speedField.Name}' on component '{compType.Name}'. Original: {originalSpeed}, Modified: {modifiedSpeed}");
                            break;
                        }
                    }
                }
            }
        }

        private void OnGUI()
        {
            if (displayTimer > 0f)
            {
                GUIStyle bannerStyle = new GUIStyle(GUI.skin.box)
                {
                    fontSize = 22,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter
                };
                bannerStyle.normal.textColor = Color.yellow;

                float bannerWidth = 520f;
                float bannerHeight = 60f;
                float bannerX = (Screen.width - bannerWidth) / 2f;
                float bannerY = 40f;

                GUI.Box(new Rect(bannerX, bannerY, bannerWidth, bannerHeight), "TEST MOD LOADED: 1.15x SPEED ACTIVE", bannerStyle);
            }
        }
    }
}