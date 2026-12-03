# Pipeline Android — APK ARM64

## Alvo
- Unity 6.3 LTS 6000.3.29f1.
- Android ARM64, IL2CPP e orientação horizontal.
- ID: com.kairo.ecosdoki.
- APK para instalação de teste.
- Workflow: .github/workflows/android-apk.yml.

## Build pelo GitHub
O método Kairo.EditorTools.KairoCIBuilder.BuildAndroid prepara URP e Hoshimura, configura Player Settings e gera o APK. O workflow KAIRO - Build Android APK executa esse método em GameCI e publica o arquivo como GitHub Actions Artifact.

**O APK ainda não foi criado.** A compilação exige licença Unity Personal nos GitHub Actions Secrets. Consulte docs/BUILD_ON_GITHUB.md. Nunca envie sua senha ou arquivo .ulf em mensagens.

## Configuração
- IL2CPP e ARM64.
- Landscape Left.
- Minimum Android API 25.
- Target API automático/mais alto instalado.
- Vulkan e OpenGL ES 3.
- APK (não AAB) para a primeira validação.

## Testar
1. Configure UNITY_LICENSE, UNITY_EMAIL e UNITY_PASSWORD como Actions Secrets.
2. Abra https://github.com/maiconissoeoquee-cmd/mestre/actions/workflows/android-apk.yml
3. Execute Run workflow na branch main.
4. Se concluído, baixe KAIRO-Ecos-do-Ki-APK em Artifacts.
5. Instale em Android ARM64 e valide orientação, analógico, câmera, pulo e corrida.
6. Analise Logcat em caso de fechamento inesperado.

A build será para teste. Para publicar, configurar keystore de release e secrets adicionais, versionCode, ícone, política de privacidade e testes de distribuição.

## Galaxy A51
O Galaxy A51 é um dispositivo de teste, não uma garantia de que um mundo aberto com efeitos máximos terá desempenho constante. O projeto deve conservar a direção artística e permitir qualidade escalável. Medir temperatura, memória, frame time e estabilidade em sessões reais.

## Diagnóstico
- Falha no preflight: faltam Actions Secrets.
- Falha de licença: validar ativação Unity Personal e instruções GameCI.
- Pacote falhou: revisar Packages/manifest.json e logs de importação.
- Erro C#: revisar a mensagem do compilador no log GameCI.
- APK ausente: confirmar Build Summary e caminho build/Android/KAIRO-Ecos-do-Ki.apk.

## Referências
- GameCI Builder: https://game.ci/docs/github/builder/
- GameCI Activation: https://game.ci/docs/github/activation/
- Unity Android setup: https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/getting-started/sdksetup
