# Pipeline Android — APK ARM64

## Configuração-alvo
- Unity 6.3 LTS 6000.3.29f1.
- ARM64 + IL2CPP.
- Orientação horizontal.
- ID do pacote: com.kairo.ecosdoki.
- Mínimo Android API 25; Target API automático/mais alto instalado.
- Vulkan e OpenGL ES 3 como APIs gráficas.
- APK (não AAB) para instalação de teste.
- Saída: Builds/Android/KAIRO-Ecos-do-Ki.apk.

## Módulos Unity Hub
Na instalação 6000.3.29f1, adicionar Android Build Support, Android SDK & NDK Tools e OpenJDK. Use os componentes recomendados pelo Hub e pela matriz oficial de suporte do Editor.

## Menu de build
O script KairoAndroidBuild oferece:
1. KAIRO > Android > 1 - Configurar projeto para APK.
2. KAIRO > Android > 2 - Gerar APK.

O primeiro menu configura Player Settings. O segundo verifica se Android Build Support está presente e se existe cena habilitada. Se a plataforma ativa ainda for PC, ele troca para Android e para; depois da reimportação, execute o item 2 de novo. Esse passo separado evita iniciar BuildPlayer durante a troca de plataforma/domínio do Editor.

## Configurações manuais necessárias
- Active Input Handling = Both para combinar Input System do personagem com StandaloneInputModule do HUD de toque.
- URP Asset atribuído em Graphics Settings e Quality Settings.
- Cena Hoshimura_Blockout habilitada na lista de cenas da build.

## Teste
1. Gerar Hoshimura.
2. Configurar Android.
3. Gerar APK.
4. Instalar em dispositivo Android ARM64.
5. Verificar orientação, analógico, look pad, pulo, sprint e estabilidade.
6. Registrar versão de Android, GPU, memória e Logcat em caso de falha.

## Galaxy A51
O Galaxy A51 é um dispositivo real útil para testar a compatibilidade, mas não há garantia de que um mundo aberto final com efeitos máximos rode nele com desempenho constante. A meta é a mesma direção artística, com níveis de qualidade e efeitos escaláveis. Medir temperatura, memória, frame time e estabilidade em sessão longa.

## Assinatura
Build local pode usar assinatura de debug. Para distribuição pública, criar keystore próprio, guardar fora do Git e fazer backup seguro. Não enviar senhas ou keystore ao repositório.

## Diagnóstico
- Módulos ausentes: instalar pelo Unity Hub.
- Cena ausente: gerar Hoshimura e habilitar a cena.
- Touch sem resposta: Active Input Handling = Both.
- Vulkan crash: testar OpenGL ES e examinar Logcat.
- APK instala e fecha: analisar Logcat, ABI, memória e shaders.
- APK grande: revisar texturas, áudio, modelos e cenas; usar Addressables quando adequado.
