#pragma once

#include "Engine/GameInstance.h"

#include "BonesGameInstance.generated.h"

UCLASS(Config=Game)
class BONESRUNTIME_API UBonesGameInstance : public UGameInstance
{
    GENERATED_BODY()

public:
    virtual void Init() override;
    virtual void Shutdown() override;
};
