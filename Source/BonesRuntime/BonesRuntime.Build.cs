using UnrealBuildTool;

public class BonesRuntime : ModuleRules
{
    public BonesRuntime(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

        PublicDependencyModuleNames.AddRange(
            new[]
            {
                "Core",
                "CoreUObject",
                "Engine",
                "EnhancedInput",
                "GameplayTags",
                "InputCore"
            });
    }
}
