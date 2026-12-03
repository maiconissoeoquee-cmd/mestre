# Etapa 1 — base técnica gravada no repositório

## O que foi criado
- Projeto Unity definido para 6000.3.29f1 e URP.
- Pacotes base no manifesto.
- GameBootstrap, GameEvents, GameState e GameStateMachine.
- PlayerInputReader para teclado, mouse, controle e integração de comandos virtuais.
- PlayerController com CharacterController, corrida e pulo.
- ThirdPersonCameraRig com orbit, suavização e colisão.
- Componentes de analógico virtual, área de câmera touch e botões de ação.
- SaveData, SaveMigrator e SaveService com slots JSON e backup.
- KairoQualityBootstrap com defaults distintos para PC e Android.
- ToonLitOutline.shader.
- KairoWorldGenerator e KairoAndroidBuild.

## O que o gerador cria
A ferramenta de Editor gera uma cena Hoshimura_Blockout com piso, caminho, riacho, casas, cerejeiras, torii, jogador-cápsula, alvo de treino, câmera, luz e HUD touch. Os elementos visuais são geometria provisória.

## Como testar no Editor
1. Abrir KairoUnity no Unity 6000.3.29f1.
2. Aguardar pacotes e scripts compilarem.
3. Configurar Active Input Handling = Both.
4. Executar KAIRO > World > Gerar cena inicial Hoshimura.
5. Apertar Play.
6. Validar WASD, mouse, pulo, corrida, câmera e ausência de erros no Console.

## Como testar APK
1. Instalar os módulos Android no Hub.
2. Executar menu de configuração e depois menu de build APK.
3. Instalar em Android ARM64 e validar controles touch.
4. Coletar Logcat e corrigir erros antes de seguir.

## Limitações atuais
A cena é blockout, o ataque apenas gera input e não existe ainda sistema de dano/combo conectado ao jogador. A câmera é um rig simples; Cinemachine ainda não substituiu o rig. Não há história jogável, inventário, inimigos completos ou arte final. Os arquivos estão commitados, mas aguardam validação real no Unity Editor.
