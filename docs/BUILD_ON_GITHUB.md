# Gerar o APK pelo GitHub Actions

O GitHub Actions compila o projeto Unity na nuvem. Você pode iniciar a execução e baixar o APK pelo navegador do celular; não precisa instalar o Unity Editor no Android.

## Requisito obrigatório: licença Unity Personal

O GameCI precisa de uma licença Unity Personal ativada e das três credenciais guardadas como GitHub Actions Secrets. O repositório foi verificado e, no momento da última checagem, não tinha nenhum Secret configurado.

A licença `.ulf` é obtida ao ativar o Unity Hub em um computador. Não é possível fabricar uma licença válida, removê-la por YAML ou usar uma senha fictícia.

### 1. Obter a licença

1. Em um computador, instale e abra o Unity Hub.
2. Entre com a conta Unity que será usada no GitHub Actions.
3. Abra Preferences/Settings > Licenses.
4. Escolha Add e ative uma licença Unity Personal gratuita, se elegível.
5. Localize o arquivo `Unity_lic.ulf` criado pelo Unity Hub.

Documentação do GameCI: https://game.ci/docs/github/activation/

### 2. Cadastrar os Secrets no GitHub

1. Abra https://github.com/maiconissoeoquee-cmd/mestre
2. Entre em Settings.
3. Abra Secrets and variables > Actions.
4. Toque em New repository secret e crie estes três nomes, exatamente:

| Nome | Valor |
|---|---|
| `UNITY_LICENSE` | Conteúdo completo do arquivo `.ulf` |
| `UNITY_EMAIL` | E-mail da conta Unity |
| `UNITY_PASSWORD` | Senha da conta Unity |

Não publique esses valores em código, commits, Issues ou conversas. O GitHub os armazena como Secrets e não mostra seus valores depois de salvos.

### 3. Executar o build no celular

1. Abra https://github.com/maiconissoeoquee-cmd/mestre/actions/workflows/android-apk.yml
2. Toque em Run workflow.
3. Selecione `main` e confirme Run workflow.
4. Abra a execução mais recente.
5. Aguarde os jobs de validação e compilação terminarem.
6. Se tudo passar, baixe `KAIRO-Ecos-do-Ki-APK` em Artifacts ou abra Releases para baixar o APK publicado.

## Diagnóstico atual

- A validação estática do repositório passou na execução mais recente consultada.
- O projeto tem metadados Unity 6000.3.29f1.
- O workflow de APK parou no job de licença porque os três Secrets ainda não existem.
- Enquanto os Secrets não forem configurados, nenhum APK será produzido.
- Um teste estático de sintaxe não substitui a compilação real do Unity nem o teste do APK em um aparelho.

## Se o build falhar depois da licença

Abra o job `Build KAIRO Android ARM64 APK`, expanda o primeiro passo com erro e consulte também o artefato `KAIRO-Unity-Diagnostics`, se ele tiver sido publicado. O primeiro erro do log é normalmente a causa principal; erros posteriores podem ser consequência.
