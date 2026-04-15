using UnrealBuildTool;

public class BonesProtagonist : ModuleRules
{
    public BonesProtagonist(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

        PublicDependencyModuleNames.AddRange(
            new[]
            {
                "BonesCombat",
                "BonesGAS",
                "BonesRuntime",
                "Core",
                "CoreUObject",
                "Engine",
                "EnhancedInput",
                "GameplayTags"
            });
    }
}
