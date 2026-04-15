#pragma once

#include "Modules/ModuleManager.h"

class FBonesEditorModule final : public IModuleInterface
{
public:
    virtual void StartupModule() override {}
    virtual void ShutdownModule() override {}
};
