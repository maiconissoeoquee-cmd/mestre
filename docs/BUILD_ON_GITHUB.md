# Gerar o APK pelo GitHub Actions

O GitHub Actions pode compilar o projeto Unity em nuvem. Você pode iniciar a execução e baixar o APK pelo navegador do celular; não precisa abrir o Editor no telefone.

## Pré-requisito obrigatório: licença Unity Personal

O GameCI exige a licença Personal ativada e as três credenciais da conta. A documentação oficial explica que a licença `.ulf` é criada ao ativar Unity Hub em um computador:

https://game.ci/docs/github/activation/

1. Em um computador, entre no Unity Hub com a conta que será usada no CI.
2. Abra Preferences/Settings > Licenses > Add e ative **Get a free Personal license**.
3. Localize o arquivo `Unity_lic.ulf`.
   - Windows: `C:\\ProgramData\\Unity\\Unity_lic.ulf`
   - macOS: `/Library/Application Support/Unity/Unity_lic.ulf`
   - Linux: `~/.local/share/unity3d/Unity/Unity_lic.ulf`
4. No GitHub, abra Settings > Secrets and variables > Actions.
5. Crie os três Repository Secrets, sem publicar os valores:
   - `UNITY_LICENSE`: conteúdo completo do arquivo `.ulf`.
   - `UNITY_EMAIL`: e-mail da conta Unity.
   - `UNITY_PASSWORD`: senha da conta Unity.
6. Depois de copiar a licença, encerre a sessão do Unity Hub conforme a orientação atual do GameCI para liberar a licença local.

**Importante:** não existe uma forma legítima de remover essa exigência apenas mudando o YAML. Não envie senha ou licença no chat, em commits, Issues ou arquivos públicos. O repositório é público; Actions Secrets são armazenados separadamente pelo GitHub.

Se você não tem acesso a um computador para ativar a licença Unity Personal, o workflow Unity não poderá concluir a build por enquanto. O restante do projeto e o APK continuam acessíveis pelo celular quando uma build válida for publicada.

## Executar a build pelo telefone

1. Abra:
   https://github.com/maiconissoeoquee-cmd/mestre/actions/workflows/android-apk.yml
2. Toque em **Run workflow**, selecione `main` e confirme.
3. Abra a execução mais recente. O passo **Build KAIRO Android ARM64 APK** só começa se a validação da licença passar.
4. Quando finalizar com sucesso, baixe o artefato `KAIRO-Ecos-do-Ki-APK` em Artifacts.
5. O workflow também publica o APK como um asset de GitHub Release:
   https://github.com/maiconissoeoquee-cmd/mestre/releases
6. No Android ARM64, baixe o arquivo `.apk` e instale. O Android poderá pedir autorização para instalar aplicativos dessa origem.

## O que o workflow faz

- Usa `KairoUnity` como pasta do projeto.
- Detecta a versão de Unity a partir de `ProjectSettings/ProjectVersion.txt`.
- Compila Android ARM64 via IL2CPP com GameCI.
- Executa `Kairo.EditorTools.KairoCIBuilder.BuildAndroid`.
- Confere se o APK existe e não está vazio.
- Publica o APK em Artifacts e em um Release com link estável para download.

## Diagnóstico

- **Secrets ausentes:** confirme os três nomes exatos no repositório.
- **Falha de ativação:** confira se o arquivo `.ulf` pertence à conta informada e se a ativação Personal foi concluída no Unity Hub.
- **Package Manager:** abra o log do GameCI e identifique o pacote que não foi resolvido.
- **Erro C#:** consulte o primeiro erro de compilação Unity; os erros seguintes podem ser consequência dele.
- **APK ausente:** confira o resultado do método `KairoCIBuilder.BuildAndroid` e o passo Verify APK output.

A validação estática `KAIRO - Repository checks` não exige licença Unity e ajuda a detectar erros de sintaxe C#, JSON e YAML, mas não substitui a compilação Unity.
