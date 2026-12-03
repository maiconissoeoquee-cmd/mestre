# Roadmap e inventário de arquivos

## Etapa 0 — visão e produção documental
Documentos de visão, narrativa, regiões, arquitetura, roadmap, instalação, pipeline de assets, gráficos e APK.

## Etapa 1 — fundação técnica (arquivos base gravados; validação Unity pendente)
- ProjectSettings/ProjectVersion.txt
- Packages/manifest.json
- Scripts/Core/GameBootstrap.cs
- Scripts/Core/GameEvents.cs
- Scripts/Core/GameState.cs
- Scripts/Core/GameStateMachine.cs
- Scripts/SaveLoad/SaveData.cs
- Scripts/SaveLoad/SaveMigrator.cs
- Scripts/SaveLoad/SaveService.cs
- Scripts/Player/Input/PlayerInputReader.cs
- Scripts/Player/PlayerController.cs
- Scripts/Player/ThirdPersonCameraRig.cs
- Scripts/UI/MobileVirtualJoystick.cs
- Scripts/UI/MobileLookPad.cs
- Scripts/UI/MobileControlButton.cs
- Scripts/Settings/KairoQualityBootstrap.cs
- Scripts/World/TrainingDummy.cs
- Scripts/Editor/KairoWorldGenerator.cs
- Scripts/Editor/KairoAndroidBuild.cs
- Shaders/Toon/ToonLitOutline.shader

Critério de aceite ainda pendente: abrir Unity 6000.3.29f1, importar pacotes, gerar Hoshimura, entrar em Play Mode, testar desktop e touch, compilar e instalar APK ARM64.

## Etapa 2 — player e travessia
- PlayerStateMachine.cs e estados Grounded, Airborne, Dash, Climb e Glide.
- PlayerTraversal.cs, WallRunController.cs, SwimController.cs e PlayerAnimatorBridge.cs.
- Avatar, Animator Controller, clips e cena de travessia.
- Pulo duplo, dash aéreo, planar e protótipos de escalada.

## Etapa 3 — combate
- CombatController.cs, AttackDefinition.cs, Hitbox.cs, Hurtbox.cs, IDamageable.cs.
- ComboTracker.cs, PostureComponent.cs, DodgeWindow.cs, ParryResolver.cs.
- HitStop.cs, CameraImpulse.cs, HitEffectPool.cs e LockOnController.cs.
- Arena, dummy reativo e teste de regressão.

## Etapa 4 — Ki, elementos e VFX
- KiResource.cs, KiAbilityDefinition.cs, KiAbilityRunner.cs.
- ElementType.cs, ElementalReactionResolver.cs, AwakeningController.cs.
- ScriptableObjects de poderes, custos, cooldowns e reações.
- Graphs VFX para PC; Particle Systems/trails/meshes equivalentes no Android.

## Etapa 5 — inimigos, IA e chefes
- EnemyController.cs, EnemyDefinition.cs, EnemyPerception.cs.
- EnemyStateMachine.cs, PatrolState.cs, InvestigateState.cs, ChaseState.cs, AttackState.cs, RecoverState.cs.
- BossPhaseController.cs e dados para 12 arquétipos e seis chefes.
- NavMesh e cena de combate.

## Etapa 6 — visual anime e atmosfera
- ToonLit.shader, outline final, shader de água e materiais de região.
- Volumes URP, color grading, bloom, SSAO compatível, céu, nuvens e ciclo dia/noite.
- WeatherController.cs, WindController.cs, PetalSpawner.cs, WaterSurface.cs.
- LOD, GPU instancing e qualidade por plataforma.

## Etapa 7 — mundo e Hoshimura final
- WorldRegionDefinition.cs, WorldChunkLoader.cs, WorldGenerator.cs.
- WorldGenerationWindow.cs, BiomeDefinition.cs, VegetationSpawner.cs.
- Splines para rios/trilhas, Terrain, props, vila, santuário e navegação.
- Substituir blockout por modelos, materiais, animações e iluminação final.

## Etapa 8 — RPG e economia
- ItemDefinition.cs, InventoryModel.cs, EquipmentModel.cs.
- CraftingService.cs, CharacterProgression.cs, SkillTreeDefinition.cs, SkillUnlockService.cs.
- Dados de equipamentos, raridades, runas, gemas, receitas e lojas.

## Etapa 9 — missões e diálogos
- QuestDefinition.cs, QuestRuntime.cs, QuestService.cs.
- DialogueGraph.cs, DialogueRunner.cs e escolhas.
- NPCSchedule.cs, FastTravelService.cs, DiscoveryService.cs e CompanionBrain.cs.

## Etapa 10 — interface e áudio
- MainMenuController.cs, HudController.cs, PauseMenuController.cs.
- InventoryView.cs, QuestJournalView.cs, MapView.cs, SettingsController.cs.
- AudioManager.cs, MusicStateController.cs, AudioMixer e snapshots.
- HUD final PC/touch e acessibilidade.

## Etapa 11 — cutscenes, chefes e final
- CutsceneTrigger.cs, StoryFlagService.cs, FinalBossController.cs.
- Timeline, câmeras Cinemachine, arenas, epílogo e cenas das regiões finais.

## Etapa 12 — polimento e lançamento
- Presets Baixo/Médio/Alto/Ultra PC e perfis Android separados.
- Testes de regressão, benchmark, memória, aquecimento e carregamento.
- Build Windows, APK Android assinado, checklist de instalação, créditos e licenças.
- Revisão de privacidade, termos, classificação etária e loja de distribuição.

Cada etapa precisa compilar, abrir uma cena de teste e cumprir critérios de aceite. Arquivos no GitHub não equivalem automaticamente a uma build testada.
