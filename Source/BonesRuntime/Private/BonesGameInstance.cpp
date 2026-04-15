#include "BonesGameInstance.h"

#include "Engine/Engine.h"
#include "Logging/LogMacros.h"

void UBonesGameInstance::Init()
{
    Super::Init();
    UE_LOG(LogTemp, Log, TEXT("BonesGameInstance initialized."));
}

void UBonesGameInstance::Shutdown()
{
    UE_LOG(LogTemp, Log, TEXT("BonesGameInstance shutdown."));
    Super::Shutdown();
}
