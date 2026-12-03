# Gerar APK pelo GitHub Actions

O workflow está em .github/workflows/android-apk.yml. Ele usa GameCI para abrir o projeto Unity 6.3 no runner do GitHub e compilar um APK Android ARM64.

**O workflow ainda não foi executado.** Ele precisa da licença Unity Personal adicionada como GitHub Actions Secrets.

## 1. Ativar licença Unity Personal
1. Instale/abra Unity Hub e entre na sua conta Unity.
2. Abra Preferences (ou Settings) > Licenses.
3. Escolha Add > Get a free Personal license.
4. Conclua a ativação.
5. No Windows, localize C:\ProgramData\Unity\Unity_lic.ulf.
6. Abra o arquivo com um editor de texto e copie o conteúdo completo. Não cole esse conteúdo no chat, em Issues, no README ou em arquivos do repositório.

Se usar outro sistema operacional, consulte a documentação GameCI para localizar o arquivo .ulf.

## 2. Guardar os três valores como Secrets
Abra https://github.com/maiconissoeoquee-cmd/mestre/settings/secrets/actions

Em Repository secrets, clique New repository secret e crie:
- UNITY_LICENSE: conteúdo completo do arquivo .ulf.
- UNITY_EMAIL: e-mail da conta Unity.
- UNITY_PASSWORD: senha da conta Unity.

Os três valores ficam no cofre de Secrets do GitHub. Não os coloque no código, no workflow, nos logs ou em mensagens. Nunca envie senha ou arquivo de licença neste chat.

O GameCI usa as credenciais para reativar a licença dentro do ambiente de build. Leia a documentação oficial: https://game.ci/docs/github/activation/

## 3. Executar a compilação
1. Abra https://github.com/maiconissoeoquee-cmd/mestre/actions/workflows/android-apk.yml
2. Clique em Run workflow.
3. Selecione a branch main.
4. Clique no botão verde Run workflow.
5. Abra a execução iniciada para acompanhar os passos.

A primeira execução baixa o Editor, pacotes e compila shaders. Pode levar vários minutos.

## 4. Baixar o APK
Quando todos os passos ficarem verdes:
1. Abra a execução concluída.
2. Vá até Artifacts.
3. Baixe KAIRO-Ecos-do-Ki-APK.
4. Extraia o ZIP; dentro estará KAIRO-Ecos-do-Ki.apk.
5. Transfira o APK para um Android ARM64 e instale para teste.

Esta é uma build de desenvolvimento/teste, não uma publicação pronta para Play Store. Para distribuição pública precisaremos configurar keystore de release, versão/código de versão, ícones, política de privacidade, testes e assinatura. O keystore e senhas devem ficar em Secrets e fora do Git.

## 5. Se falhar
- Falta Actions Secrets: crie os três nomes exatamente como aparecem acima.
- Erro de licença Unity: confira se o .ulf pertence ao Editor ativado e siga a documentação GameCI.
- Package Manager falhou: abra o log do job e revise Packages/manifest.json.
- Erro de compilação C#: abra o log Unity/Console da execução e corrija o arquivo indicado.
- APK não encontrado: confirme se KairoCIBuilder.BuildAndroid terminou com sucesso e se o Upload APK artifact encontrou o caminho.

## Documentação técnica
- GameCI Builder: https://game.ci/docs/github/builder/
- GameCI licença: https://game.ci/docs/github/activation/
- Unity 6.3 Android SDK: https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/getting-started/sdksetup
