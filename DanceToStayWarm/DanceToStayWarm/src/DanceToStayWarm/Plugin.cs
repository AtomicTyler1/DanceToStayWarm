using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;

namespace DanceToStayWarm
{
    [BepInAutoPlugin]
    public partial class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log { get; private set; } = null!;

        public Harmony harmony = null!;

        public static ConfigEntry<float> statusRemovalAmount;

        private void Awake()
        {
            Log = Logger;
            Log.LogInfo($"Plugin {Name} is loaded!");

            statusRemovalAmount = Config.Bind("General", "Removal per tick", 0.02f, "How much cold should be removed every tick whilst dancing.");

            harmony = new Harmony(Id);
            harmony.PatchAll();
        }
    }

    public class DanceToStayWarm : MonoBehaviour
    {
        private const float StatusInterval = 0.2f;

        private float statusTimer;

        public bool startLosingAffliction = false;
        public Character character;

        public void Awake()
        {
            character = gameObject.GetComponent<Character>();
        }

        public void FixedUpdate()
        {
            if (!character.refs.animations.emoting)
            {
                startLosingAffliction = false;
                return;
            }
            if (character == null || !startLosingAffliction) { return; }

            statusTimer += Time.fixedDeltaTime;

            if (statusTimer >= StatusInterval)
            {
                character.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.Cold, Plugin.statusRemovalAmount.Value);
                statusTimer -= StatusInterval;
            }
        }
    }

    [HarmonyPatch]
    public class Patches
    {
        [HarmonyPostfix]
        [HarmonyPatch(typeof(CharacterAnimations), nameof(CharacterAnimations.PlayEmote))]
        public static void CharacterAnimations_PlayerEmote_Postfix(CharacterAnimations __instance, string emoteName)
        {
            if (emoteName == "A_Scout_Emote_Dance1" || emoteName == "A_Scout_Emote_Dance2")
            {
                if (__instance.character.GetComponent<DanceToStayWarm>()) 
                { 
                    __instance.character.GetComponent<DanceToStayWarm>().startLosingAffliction = true;
                    return;
                }

                DanceToStayWarm dance = __instance.character.gameObject.AddComponent<DanceToStayWarm>();
                dance.startLosingAffliction = true;
            }
        }
    }
}
