using UnrealBuildTool;

public class BonesEditor : ModuleRules
{
    public BonesEditor(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

        PublicDependencyModuleNames.AddRange(
            new[]
            {
                "BonesCombat",
                "BonesGAS",
                "BonesOnline",
                "BonesProtagonist",
                "BonesRuntime",
                "BonesSave",
                "Core",
                "CoreUObject",
                "Engine",
                "UnrealEd"
            });
    }
}
