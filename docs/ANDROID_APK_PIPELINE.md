# Pipeline Android — gerar e testar APK

## Alvo
- Unity 6.3 LTS 6000.3.29f1.
- Android ARM64 (IL2CPP).
- Paisagem, controles touch, salvamento local.
- ID: com.kairo.ecosdoki.
- Saída: Builds/Android/KAIRO-Ecos-do-Ki.apk.

## Módulos obrigatórios
No Unity Hub, na instalação 6000.3.29f1, adicionar Android Build Support, Android SDK & NDK Tools e OpenJDK. Use as ferramentas distribuídas pelo Hub, não misture SDK/NDK aleatórios de outras instalações.

## Configuração feita pelo menu
O script KairoAndroidBuild oferece:
1. KAIRO > Android > 1 - Configurar projeto para APK.
2. KAIRO > Android > 2 - Gerar APK.

A configuração define identificador do pacote, IL2CPP, arquitetura ARM64, mínimo Android API 25, target API Automatic/Highest Installed, paisagem, Linear Color Space, Vulkan e OpenGL ES como opções gráficas, e saída APK em vez de AAB.

## Input
O gameplay usa Input System. O HUD touch é composto por EventSystem + StandaloneInputModule. Em Edit > Project Settings > Player, defina Active Input Handling = Both e reinicie se o Editor solicitar. Sem isso, os botões e o analógico virtual podem não receber eventos do EventSystem.

## Build de teste
1. Gere a cena blockout pelo menu KAIRO > World.
2. Confirme que Hoshimura_Blockout está na lista de cenas habilitadas.
3. Configure Android.
4. Gere APK.
5. Instale no telefone e valide orientação, joystick, câmera, pulo e corrida.
6. Verifique Logcat caso o app feche ou apresente tela preta.

## Sobre o Galaxy A51
O A51 é um aparelho de teste útil, mas não é uma garantia de que um mundo aberto com efeitos máximos terá desempenho estável. O projeto terá perfil Android com qualidade ajustável. Faça build e perfil no dispositivo real antes de definir o preset padrão. Não force resolução, sombras ou efeitos acima do que o aparelho sustenta sem monitorar temperatura, memória e estabilidade.

## Assinatura
Para testes locais, o Unity pode usar assinatura de desenvolvimento/debug. Para distribuir publicamente, crie um keystore próprio, guarde-o fora do Git, faça backup seguro e não compartilhe senhas. A perda do keystore pode impedir atualizações assinadas do mesmo app.

## Diagnóstico
- Android Build Support ausente: instale módulos pelo Hub.
- Sem cenas incluídas: gere Hoshimura e habilite a cena.
- Vulkan crash: teste OpenGL ES e compare Logcat.
- Touch sem resposta: defina Input Handling = Both.
- APK instala mas fecha: recolha Logcat, confira memória, ABI e shaders.
- APK muito grande: verificar texturas, áudio, modelos, cenas e Addressables.
- Android exige target SDK mais recente: atualize SDK pelo Hub e mantenha target API como Auto ou defina o nível exigido pela loja.
