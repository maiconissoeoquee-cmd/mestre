# Guia de instalação e abertura do projeto

## Editor fixado
Use **Unity 6.3 LTS — 6000.3.29f1**. A série LTS recebe suporte até dezembro de 2027; use o patch definido no repositório para evitar divergência de API.

## 1. Instalar Unity Hub e Editor
1. Abra https://unity.com/download e instale Unity Hub.
2. Entre ou crie uma conta Unity.
3. Na aba Installs, instale Unity 6000.3.29f1.
4. Para Windows, inclua Windows Build Support (IL2CPP).
5. Para Android, inclua Android Build Support, Android SDK & NDK Tools e OpenJDK.
6. Aguarde todos os módulos concluírem a instalação.

A Unity 6.3 suporta Android nativo a partir do API 25, arquitetura ARM64 e APIs gráficas Vulkan/OpenGL ES. O Hub instala dependências compatíveis com o Editor; para Unity 6, NDK r27c e OpenJDK 17 fazem parte da matriz suportada.

## 2. Baixar o repositório
MESTRE é privado. Use GitHub Desktop, Git ou o download autenticado do seu repositório para obter os arquivos. Não compartilhe token de acesso em chats.

Estrutura do projeto Unity: MESTRE/KairoUnity. No Unity Hub, use Add > Add project from disk e escolha a pasta KairoUnity. Não selecione a raiz MESTRE.

## 3. Primeira abertura
1. Abra KairoUnity na versão 6000.3.29f1.
2. O Package Manager vai resolver os pacotes declarados em Packages/manifest.json.
3. Aguarde a importação e a compilação dos shaders.
4. Se o Editor pedir para habilitar o Input System, aceite e reinicie.
5. Em Edit > Project Settings > Player, defina Active Input Handling como **Both**. A base usa Input System para gameplay e StandaloneInputModule para interações do HUD touch.
6. Aguarde até a barra de progresso sumir e confira Window > General > Console.

## 4. Gerar a cena de Hoshimura
1. No menu superior, escolha KAIRO > World > Gerar cena inicial Hoshimura.
2. O Editor cria materiais, terreno geométrico, árvores de cerejeira, duas casas, torii, personagem-cápsula, câmera, alvo de treino e HUD touch.
3. A cena é salva em Assets/_Project/Scenes/Regions/Hoshimura_Blockout.unity e adicionada às cenas de build.
4. Abra a cena se não estiver aberta.
5. Aperte Play. Use WASD/setas para mover, mouse para olhar, Espaço para pular e Shift para correr.

O blockout é uma área de teste gerada por geometria. Não é a arte final do mundo, nem contém ainda combate funcional, missões ou chefes.

## 5. Gerar APK Android
1. Confirme que os três módulos Android estão instalados no Unity Hub.
2. Abra KAIRO > Android > 1 - Configurar projeto para APK.
3. Confirme Active Input Handling = Both nas configurações do Player.
4. Abra KAIRO > Android > 2 - Gerar APK.
5. O Editor troca para Android, usa IL2CPP e ARM64, configura paisagem e grava o APK em Builds/Android/KAIRO-Ecos-do-Ki.apk.
6. Instale no aparelho e teste movimento, câmera, pulo, sprint, interface, orientação, memória e aquecimento.

O script usa Target API Automatic/Highest Installed. Mantenha as ferramentas SDK instaladas pelo Unity Hub; se a loja exigir um nível específico de Target API, atualize o SDK/Editor conforme a regra vigente e confira Player Settings.

## 6. Teclado, controle e touch
- PC: WASD/setas, mouse, Espaço, Shift e botão esquerdo do mouse.
- Controle: analógico esquerdo, analógico direito, botão sul e botão oeste.
- Android: analógico virtual no canto inferior esquerdo, arraste na área direita para câmera e botões de pulo, ataque e corrida.

## 7. Erros comuns
- **Package Manager falha:** confira internet, proxy, versão do Editor e Console; não altere versões aleatoriamente.
- **Shader fica rosa:** confirme URP 17.3 e que o projeto não foi aberto em Built-In.
- **Touch não funciona:** confirme Active Input Handling = Both, EventSystem e StandaloneInputModule na cena.
- **Build Android indisponível:** instale Android Build Support, SDK & NDK Tools e OpenJDK pela instalação correta do Hub.
- **Vulkan apresenta erro em algum aparelho:** teste OpenGL ES 3 como API alternativa e faça build novamente.
- **APK instala, mas fecha ao abrir:** capture Logcat, confirme ARM64, shader compatibility, memória e a cena incluída na build.
- **Build falha por cena ausente:** gere Hoshimura e confirme que a cena está habilitada em File > Build Profiles.

## Referências oficiais
- Download: https://unity.com/download
- Suporte LTS: https://unity.com/releases/unity-6/support
- Unity 6.3 Android setup: https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/getting-started/sdksetup
- Dependências Android: https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/getting-started/sdksetup/supported-dependency-versions
- Requisitos: https://docs.unity.com/en-us/engine/6000.3/manual/get-started/install-and-upgrade/getting-started-installing-unity/system-requirements
