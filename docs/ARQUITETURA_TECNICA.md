# Arquitetura técnica — KAIRO

## Base de produção
- Unity 6.3 LTS 6000.3.29f1.
- Universal Render Pipeline 17.3.
- C# e namespace raiz Kairo.
- Input System para teclado/mouse/gamepad; controles touch por componentes UI.
- Cinemachine será adotado para rig final e cutscenes. A câmera da base inicial é um rig simples independente para permitir testar o movimento antes do pacote de câmera.
- Addressables para conteúdo sob demanda; cenas de regiões carregadas aditivamente.
- ScriptableObjects para dados estáticos; estado salvo em DTOs JSON.
- Máquinas de estado para personagem, inimigos e fluxo global; eventos tipados para desacoplamento.
- IL2CPP ARM64 para Android.

## Árvore de pastas planejada

MESTRE/
- README.md, .gitignore
- docs/ — visão, narrativa, mundo, arquitetura, roadmap, instalação, assets, gráficos e APK
- KairoUnity/
  - Assets/_Project/
    - Art/Characters, Environments, Props, Textures, Materials
    - Audio/Music, SFX, Ambience, Mixers
    - Animations
    - Prefabs/Characters, Enemies, World, UI, VFX
    - Scenes/Bootstrap, Regions, Test
    - ScriptableObjects/Powers, Items, Enemies, Quests, Regions, Progression
    - Scripts/Core
    - Scripts/Player/Input, Camera, States, Traversal
    - Scripts/Combat
    - Scripts/Powers
    - Scripts/Enemies
    - Scripts/AI
    - Scripts/World
    - Scripts/Quests
    - Scripts/Dialogue
    - Scripts/Inventory
    - Scripts/Progression
    - Scripts/UI
    - Scripts/Audio
    - Scripts/SaveLoad
    - Scripts/Settings
    - Scripts/Utils
    - Scripts/Editor
    - Shaders/Toon, Environment
    - VFX
    - UI
    - Settings
    - Tests
  - Packages/manifest.json, packages-lock.json
  - ProjectSettings/

Pastas serão materializadas pelo gerador ou conforme novos arquivos forem adicionados; evitar diretórios vazios sem conteúdo.

## Arquivos que já existem nesta base

- Core/GameEvents.cs, GameState.cs, GameStateMachine.cs, GameBootstrap.cs.
- SaveLoad/SaveData.cs, SaveMigrator.cs, SaveService.cs.
- Player/Input/PlayerInputReader.cs.
- Player/PlayerController.cs, ThirdPersonCameraRig.cs.
- UI/MobileVirtualJoystick.cs, MobileLookPad.cs, MobileControlButton.cs.
- Settings/KairoQualityBootstrap.cs.
- World/TrainingDummy.cs.
- Editor/KairoWorldGenerator.cs e KairoAndroidBuild.cs.
- Shaders/Toon/ToonLitOutline.shader.
- ProjectVersion.txt e Packages/manifest.json.

Esses arquivos estão no GitHub, mas ainda precisam ser abertos e testados no Unity Editor.

## Sistemas e contratos futuros
- IDamageable: recebe dano, origem, elemento e resposta de postura.
- IInteractable: interações de mundo com resultado explícito.
- IElementalReceiver: alvo que aceita reação elemental.
- StateMachine<TState>: transições explícitas, sem estado implícito em dezenas de booleans.
- GameEvents: eventos tipados, sem referência circular entre Player, UI e Quest.
- ObjectPool: projéteis, impactos, números de dano e VFX frequentes.
- ScriptableObjects: definição de poderes, inimigos, itens, quests e regiões.
- Assembly Definitions: Runtime, Editor e Tests isolados quando a base estiver estável.
- SaveData: DTO independente de GameObjects; migração de schema explícita.

## Dependências do projeto
Versões declaradas para Unity 6000.3: Input System 1.20.1; Cinemachine 3.1.8; Addressables 2.10.3; AI Navigation 2.0.17; Splines 2.9.2; Terrain Tools 5.3.4; Timeline 1.8.13. URP 17.3 é pacote core distribuído com o Editor; Shader Graph e VFX Graph também são pacotes core.

Visual Effect Graph não pode ser requisito de gameplay Android. A documentação da Unity descreve suporte completo URP/mobile como ainda em desenvolvimento; no Android, as mecânicas visuais críticas precisam de Particle System, meshes, trails e shaders alternativos.

## Persistência
Save em Application.persistentDataPath/Kairo/Saves, slots 0–4, JSON versionado, arquivo temporário e backup. Guardar região, posição segura, rotação, atributos, inventário, missões, flags e fast travel. Nunca salvar caminho recebido diretamente do usuário sem validação.

## Diretrizes de dependência
Core não depende de Player, Combat ou UI. UI observa estado e envia comandos. Runtime não referencia Editor ou Tests. Dados de ScriptableObject não devem ser usados como estado mutável da partida. Sistemas com carregamento assíncrono precisam liberar Addressables e cancelar operações ao trocar de cena.
