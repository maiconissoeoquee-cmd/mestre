# Arquitetura técnica e árvore de pastas

## Decisões
- Unity 6.3 LTS, URP e C#; namespace raiz Kairo.
- Input System para teclado, mouse, controle e futura abstração de toque.
- Cinemachine para câmeras; Timeline para sequências.
- ScriptableObjects para dados; estado transitório fica em componentes/modelos de runtime.
- Máquinas de estado para Player e IA. Behavior tree apenas se a complexidade justificar.
- Eventos tipados e interfaces para desacoplar sistemas.
- JSON versionado para saves, com validação e migração.
- Addressables e carregamento aditivo para expansão do mundo.
- Assembly Definitions para separar Runtime, Editor e Tests quando houver massa crítica.

## Árvore alvo
A árvore abaixo é a estrutura planejada para a pasta do repositório e para o projeto Unity que será criado na Etapa 1. Diretórios serão materializados gradualmente, quando tiverem arquivos reais.

    MESTRE/
    ├── .gitignore
    ├── README.md
    ├── docs/
    └── KairoUnity/
        ├── Assets/
        │   └── _Project/
        │       ├── Art/ (Characters, Environments, Props, Textures, Materials)
        │       ├── Audio/ (Music, SFX, Ambience, Mixers)
        │       ├── Animations/
        │       ├── Prefabs/ (Characters, Enemies, World, UI, VFX)
        │       ├── Scenes/ (Bootstrap, Regions, Test)
        │       ├── ScriptableObjects/ (Powers, Items, Enemies, Quests, Regions, Progression)
        │       ├── Scripts/
        │       │   ├── Core/
        │       │   ├── Player/
        │       │   ├── Combat/
        │       │   ├── Powers/
        │       │   ├── Enemies/
        │       │   ├── AI/
        │       │   ├── World/
        │       │   ├── Quests/
        │       │   ├── Dialogue/
        │       │   ├── Inventory/
        │       │   ├── Progression/
        │       │   ├── UI/
        │       │   ├── Audio/
        │       │   ├── SaveLoad/
        │       │   ├── Utils/
        │       │   └── Editor/
        │       ├── Shaders/
        │       ├── VFX/
        │       ├── UI/
        │       ├── Settings/
        │       └── Tests/
        ├── Packages/ (manifest.json e packages-lock.json)
        └── ProjectSettings/

## Responsabilidade por sistema
- **Core:** bootstrap, ciclo de vida, estado do jogo, eventos e carregamento.
- **Player:** input, movimento, máquina de estados, câmera, travessia e ponte de animação.
- **Combat:** dano, hitboxes, combos, postura, esquiva, bloqueio, aparo, hit stop e impacto.
- **Powers:** técnicas, custos, cooldowns, elementos, reações e transformação.
- **Enemies/AI:** dados, percepção, navegação, estados, ataques, stagger e fases de chefes.
- **World:** regiões, chunks, interação, clima, dia/noite, recursos e fast travel.
- **Quests/Dialogue:** objetivos, condições, recompensas, conversas, escolhas e gatilhos.
- **Inventory/Progression:** itens, equipamentos, crafting, lojas, atributos e habilidades.
- **UI/Audio:** HUD, menus, mapa, mixagem, snapshots e música dinâmica.
- **SaveLoad/Utils/Editor:** persistência, migração, funções puras e ferramentas de geração/validação.

## Interfaces e padrões
- IDamageable para receber dano.
- IInteractable para interações no mundo.
- IElementalReceiver quando um alvo puder reagir a elementos.
- GameEvents com eventos tipados; evitar barramento global sem controle.
- StateMachine<TState> com transições explícitas.
- Object pooling para projéteis, impactos e efeitos repetidos.
- SaveData como DTO serializável, separado de MonoBehaviours.
- Namespaces Kairo.Core, Kairo.Player, Kairo.Combat etc.
- Runtime não depende de Editor ou Tests; UI observa estados e solicita comandos, sem implementar regras de combate.

## Save versionado
O save terá schemaVersion, slot, tempo de jogo, região/cena, posição segura, atributos, inventário, missões e estados persistentes. Dados serão validados antes de substituir um save válido. Migrações explícitas tratarão versões antigas e dados ausentes.

## Pacotes planejados
Universal Render Pipeline; Input System; Cinemachine; Shader Graph; Visual Effect Graph; Timeline; Addressables; AI Navigation; Splines; Terrain Tools; TextMeshPro; Test Framework. ProBuilder é opcional para blockout. Volumes e pós-processamento serão configurados via URP e Renderer Features; o legado Post Processing Stack v2 não será tratado como requisito do projeto.

As versões serão resolvidas pelo Package Manager para o Editor 6000.3 e gravadas nos arquivos de manifesto. Não fixar números de versão à mão antes de verificar compatibilidade.
