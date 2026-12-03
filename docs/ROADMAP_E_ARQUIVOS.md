# Roadmap e inventário de arquivos

O inventário lista arquivos de autoria previstos. Metadados .meta, assets importados, arquivos gerados e testes adicionais serão acrescentados quando necessários. A lista não afirma que os arquivos futuros já existem.

## Etapa 0 — concluída
README.md, .gitignore e os sete documentos em docs.

## Etapa 1 — fundação
- Scripts/Core/GameBootstrap.cs
- Scripts/Core/GameState.cs
- Scripts/Core/GameStateMachine.cs
- Scripts/Core/GameEvents.cs
- Scripts/Core/SceneLoader.cs
- Scripts/Player/Input/PlayerInputReader.cs
- Scripts/SaveLoad/SaveData.cs
- Scripts/SaveLoad/SaveService.cs
- Scripts/SaveLoad/SaveMigrator.cs
- Scenes/Bootstrap/Bootstrap.unity
- Settings para URP, Input Actions e qualidade; testes iniciais.

## Etapa 2 — jogador e travessia
- Scripts/Player/PlayerController.cs
- Scripts/Player/PlayerMotor.cs
- Scripts/Player/PlayerStateMachine.cs
- Scripts/Player/States/GroundedState.cs
- Scripts/Player/States/AirborneState.cs
- Scripts/Player/States/DashState.cs
- Scripts/Player/PlayerTraversal.cs
- Scripts/Player/PlayerAnimatorBridge.cs
- Prefab do jogador, Avatar, Animator Controller e cena de teste.

## Etapa 3 — combate
- Scripts/Combat/CombatController.cs
- Scripts/Combat/AttackDefinition.cs
- Scripts/Combat/Hitbox.cs
- Scripts/Combat/IDamageable.cs
- Scripts/Combat/ComboTracker.cs
- Scripts/Combat/PostureComponent.cs
- Scripts/Combat/HitStop.cs
- Scripts/Combat/LockOnController.cs
- Prefabs de impacto e arena de teste.

## Etapa 4 — Ki, elementos e VFX
- Scripts/Powers/KiResource.cs
- Scripts/Powers/KiAbilityDefinition.cs
- Scripts/Powers/KiAbilityRunner.cs
- Scripts/Powers/ElementType.cs
- Scripts/Powers/ElementalReactionResolver.cs
- Scripts/Powers/AwakeningController.cs
- ScriptableObjects de poderes/elementos e efeitos visuais de aura, projétil, feixe e impacto.

## Etapa 5 — inimigos, IA e chefes
- Scripts/Enemies/EnemyController.cs
- Scripts/Enemies/EnemyDefinition.cs
- Scripts/AI/EnemyStateMachine.cs
- Scripts/AI/States/PatrolState.cs
- Scripts/AI/States/ChaseState.cs
- Scripts/AI/States/AttackState.cs
- Scripts/AI/States/RecoverState.cs
- Scripts/Enemies/Boss/BossPhaseController.cs
- Dados de 12 arquétipos, seis chefes e NavMesh de teste.

## Etapa 6 — visual anime
- Shaders/Toon/ToonCharacter.shadergraph
- Shaders/Toon/ToonOutline.shadergraph ou solução validada
- Shaders/Environment/Water.shadergraph
- Scripts/World/DayNightController.cs
- Scripts/World/WeatherController.cs
- Scripts/World/WindController.cs
- Volumes URP, materiais, céu, água, pétalas e vegetação de teste.

## Etapa 7 — mundo e Hoshimura
- Scripts/World/WorldRegionDefinition.cs
- Scripts/World/WorldChunkLoader.cs
- Scripts/World/WorldGenerator.cs (Editor)
- Scripts/World/VegetationSpawner.cs
- Scripts/World/PointsOfInterest.cs
- Scripts/Editor/WorldGenerationWindow.cs
- Scenes/Regions/Hoshimura.unity
- Prefabs da vila, trilhas, santuário, árvores e rochas; dados de bioma.

## Etapa 8 — RPG e economia
- Scripts/Inventory/ItemDefinition.cs
- Scripts/Inventory/InventoryModel.cs
- Scripts/Inventory/EquipmentModel.cs
- Scripts/Inventory/CraftingService.cs
- Scripts/Progression/CharacterProgression.cs
- Scripts/Progression/SkillTreeDefinition.cs
- Scripts/Progression/SkillUnlockService.cs
- Dados de itens, raridades, gemas, runas e receitas.

## Etapa 9 — missões e diálogos
- Scripts/Quests/QuestDefinition.cs
- Scripts/Quests/QuestRuntime.cs
- Scripts/Quests/QuestService.cs
- Scripts/Dialogue/DialogueGraph.cs
- Scripts/Dialogue/DialogueRunner.cs
- Scripts/World/FastTravelService.cs
- Scripts/World/DiscoveryService.cs
- Dados de missões, NPCs, escolhas e pontos de viagem.

## Etapa 10 — UI e áudio
- Scripts/UI/MainMenuController.cs
- Scripts/UI/HudController.cs
- Scripts/UI/PauseMenuController.cs
- Scripts/UI/InventoryView.cs
- Scripts/UI/QuestJournalView.cs
- Scripts/UI/SettingsController.cs
- Scripts/Audio/AudioManager.cs
- Scripts/Audio/MusicStateController.cs
- Prefabs de UI, AudioMixer, snapshots e cenas de menu.

## Etapa 11 — cutscenes e conclusão
- Scripts/World/CutsceneTrigger.cs
- Scripts/Dialogue/StoryFlagService.cs
- Scripts/Enemies/Boss/FinalBossController.cs
- Timelines, câmeras Cinemachine, arenas finais, regiões restantes e epílogo.

## Etapa 12 — polimento e build
- Scripts/Core/BuildInfo.cs
- Scripts/Utils/PerformanceTelemetry.cs (ferramenta interna opcional)
- Testes de regressão e validação de dados
- Presets Baixo/Médio/Alto/Ultra
- Cenas de benchmark, perfil de memória e checklist de build
- Documentação de controles, créditos, licenças e versão.

## Critério de aceite
Cada etapa deverá compilar, abrir uma cena de teste e apresentar um fluxo verificável. Scripts não testados no Editor não contam como etapa concluída. Ao final de cada etapa haverá passos de teste, erros comuns e correções.
