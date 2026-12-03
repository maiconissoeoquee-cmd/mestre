# Guia de instalação e abertura do projeto

## Editor fixado
Use Unity 6.3 LTS — 6000.3.29f1. O patch está fixado em KairoUnity/ProjectSettings/ProjectVersion.txt para reduzir diferenças entre máquinas.

## 1. Instalar Unity Hub e Editor
1. Acesse https://unity.com/download e instale Unity Hub.
2. Entre ou crie uma conta Unity.
3. Em Installs, instale Unity 6000.3.29f1.
4. Adicione Windows Build Support (IL2CPP) se for gerar build de PC.
5. Adicione Android Build Support, Android SDK & NDK Tools e OpenJDK para gerar APK.
6. Aguarde todos os módulos terminarem.

## 2. Baixar o repositório
MESTRE é privado. Use GitHub Desktop, Git ou download autenticado. Não compartilhe token de acesso.

No Unity Hub, selecione Add > Add project from disk e escolha MESTRE/KairoUnity. Abra com 6000.3.29f1. O manifesto instalará URP e os pacotes declarados.

## 3. Configurar URP na primeira abertura
O repositório inclui os scripts e o manifesto, mas o asset de renderização URP e os arquivos gráficos específicos do Editor ainda precisam ser inicializados na primeira abertura.

1. Aguarde o Package Manager concluir a instalação.
2. Na janela Project, abra Assets/_Project/Settings.
3. Clique com o botão direito e escolha Create > Rendering > URP Asset (with Universal Renderer). Nomeie como KAIRO_URP_Main.
4. Abra Edit > Project Settings > Graphics.
5. Arraste KAIRO_URP_Main para o campo Default Render Pipeline.
6. Abra Edit > Project Settings > Quality.
7. Atribua KAIRO_URP_Main aos níveis de qualidade que serão usados no PC. Para Android, usaremos variante ajustada em etapa própria.
8. Salve o projeto.

O URP Asset é o que configura e instancia o render pipeline; instalar o pacote URP sozinho não o atribui automaticamente às Graphics Settings. Consulte o manual oficial da versão 6000.3.

## 4. Primeira compilação de scripts
1. Espere a importação e compilação terminarem.
2. Se o Unity pedir para habilitar Input System, aceite e reinicie.
3. Em Edit > Project Settings > Player, defina Active Input Handling = Both.
4. Abra Window > General > Console.
5. Corrija todos os erros vermelhos antes de continuar. Avisos amarelos devem ser avaliados; não copie DLLs aleatórias para resolver erros.

## 5. Gerar cena de Hoshimura
1. No menu do Editor, selecione KAIRO > World > Gerar cena inicial Hoshimura.
2. O gerador cria materiais, piso, caminho, riacho, casas, cerejeiras, torii, personagem-cápsula, câmera, luz, alvo de treino e HUD touch.
3. A cena é gravada em Assets/_Project/Scenes/Regions/Hoshimura_Blockout.unity e adicionada às cenas de build.
4. Aperte Play. Use WASD/setas para mover, mouse para câmera, Espaço para pular e Shift para correr.

O blockout é geometria temporária para validar o fluxo técnico. Não é a arte final, não contém ainda combate completo, missões, história cinematográfica ou chefes.

## 6. Gerar APK Android
1. Instale os três módulos Android pelo Hub.
2. Confirme Active Input Handling = Both.
3. Execute KAIRO > Android > 1 - Configurar projeto para APK.
4. Execute KAIRO > Android > 2 - Gerar APK.
5. Se o Editor ainda estiver em PC, o menu troca a plataforma e para. Aguarde a reimportação e execute o item 2 novamente.
6. O APK é gravado em Builds/Android/KAIRO-Ecos-do-Ki.apk.
7. Instale em aparelho ARM64 e teste orientação, joystick, câmera, pulo, corrida, memória e aquecimento.

## 7. Controles
- PC: WASD/setas, mouse, Espaço, Shift e botão esquerdo do mouse.
- Gamepad: analógico esquerdo/direito, botão sul e botão oeste.
- Android: analógico virtual à esquerda, arraste no lado direito para câmera, botões de pulo, ataque e corrida.

## 8. Problemas comuns
- **Pacotes falham:** confira conexão, versão do Editor e Console.
- **Materiais rosa:** atribua KAIRO_URP_Main em Graphics e Quality.
- **Touch sem resposta:** Active Input Handling = Both; confira EventSystem e StandaloneInputModule.
- **Android Build Support ausente:** instale módulos Android no Hub.
- **Vulkan falha no aparelho:** teste OpenGL ES 3 e compare Logcat.
- **APK instala e fecha:** capture Logcat e verifique memória, ABI e compatibilidade de shaders.
- **Cena ausente na build:** gere Hoshimura e confira File > Build Profiles.

## Referências oficiais
- Unity Hub: https://unity.com/download
- Suporte LTS: https://unity.com/releases/unity-6/support
- Unity 6.3 Android SDK setup: https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/getting-started/sdksetup
- Versões suportadas das dependências Android: https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/getting-started/sdksetup/supported-dependency-versions
- Criar URP Asset: https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/urp-quality-settings/urp-asset-create
