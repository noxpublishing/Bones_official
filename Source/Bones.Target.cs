using UnrealBuildTool;
using System.Collections.Generic;

public class BonesTarget : TargetRules
{
    public BonesTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Game;
        DefaultBuildSettings = BuildSettingsVersion.V5;
        IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_4;
        ExtraModuleNames.AddRange(
            new string[]
            {
                "BonesRuntime",
                "BonesGAS",
                "BonesCombat",
                "BonesProtagonist",
                "BonesSave",
                "BonesOnline"
            });
    }
}
