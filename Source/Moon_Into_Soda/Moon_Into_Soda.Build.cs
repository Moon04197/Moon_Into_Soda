// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Moon_Into_Soda : ModuleRules
{
	public Moon_Into_Soda(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"Moon_Into_Soda",
			"Moon_Into_Soda/Variant_Platforming",
			"Moon_Into_Soda/Variant_Platforming/Animation",
			"Moon_Into_Soda/Variant_Combat",
			"Moon_Into_Soda/Variant_Combat/AI",
			"Moon_Into_Soda/Variant_Combat/Animation",
			"Moon_Into_Soda/Variant_Combat/Gameplay",
			"Moon_Into_Soda/Variant_Combat/Interfaces",
			"Moon_Into_Soda/Variant_Combat/UI",
			"Moon_Into_Soda/Variant_SideScrolling",
			"Moon_Into_Soda/Variant_SideScrolling/AI",
			"Moon_Into_Soda/Variant_SideScrolling/Gameplay",
			"Moon_Into_Soda/Variant_SideScrolling/Interfaces",
			"Moon_Into_Soda/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
