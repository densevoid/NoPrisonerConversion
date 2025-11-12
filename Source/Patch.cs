using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Verse;
using static UnityEngine.Scripting.GarbageCollector;

namespace NoPrisonerConversion
{
    [HarmonyPatch(typeof(ITab_Pawn_Visitor), "DrawExclusiveInteractionRow")]
    class ITab_Pawn_Visitor__DrawExclusiveInteractionRow__Patch
    {
        static bool Prefix(PrisonerInteractionModeDef mode)
        {
            if (mode == PrisonerInteractionModeDefOf.Convert) return false;

            return true;
        }
    }
}
