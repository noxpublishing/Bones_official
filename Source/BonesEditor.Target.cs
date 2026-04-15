using UnrealBuildTool;
using System.Collections.Generic;

public class BonesEditorTarget : TargetRules
{
    public BonesEditorTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Editor;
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
                "BonesOnline",
                "BonesEditor"
            });
    }
}
