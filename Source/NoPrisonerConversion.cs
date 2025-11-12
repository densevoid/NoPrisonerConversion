using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace NoPrisonerConversion
{
    public class NoPrisonerConversion : Mod
    {
        public NoPrisonerConversion(ModContentPack content) : base(content)
        {
            new Harmony("densevoid.noprisonerconversion").PatchAll(Assembly.GetExecutingAssembly());
        }
    }
}
