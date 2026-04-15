using UnrealBuildTool;

public class BonesSave : ModuleRules
{
    public BonesSave(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

        PublicDependencyModuleNames.AddRange(
            new[]
            {
                "BonesRuntime",
                "Core",
                "CoreUObject",
                "Engine",
                "Json",
                "JsonUtilities"
            });
    }
}
