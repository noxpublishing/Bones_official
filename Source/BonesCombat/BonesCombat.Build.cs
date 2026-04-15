using UnrealBuildTool;

public class BonesCombat : ModuleRules
{
    public BonesCombat(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

        PublicDependencyModuleNames.AddRange(
            new[]
            {
                "BonesGAS",
                "BonesRuntime",
                "Core",
                "CoreUObject",
                "Engine",
                "GameplayTags"
            });
    }
}
