# Guia de instalação — Windows e Unity

## 1. Computador necessário
O Unity Editor precisa de um computador Windows; um telefone Android poderá testar uma build depois, mas não substitui o Editor. Para trabalhar confortavelmente em um jogo 3D, recomendamos Windows 10/11 de 64 bits, SSD, 16 GB de RAM ou mais e GPU dedicada compatível com DirectX 12. Essa é uma recomendação de conforto, não o requisito mínimo oficial.

## 2. Instalar Unity Hub
1. Acesse https://unity.com/download.
2. Baixe e instale Unity Hub.
3. Abra o Hub e entre ou crie uma conta Unity.
4. Em Installs, escolha Install Editor.
5. Selecione Unity 6.3 LTS (Editor 6000.3), a versão LTS indicada para este plano.
6. Adicione Windows Build Support (IL2CPP) se estiver disponível.
7. Termine a instalação e confirme que o Editor aparece em Installs.

A Unity recomenda versões LTS para projetos que precisam fixar uma versão de produção. Consulte: https://unity.com/releases/unity-6/support

## 3. Criar projeto URP
1. No Hub, abra Projects e clique New Project.
2. Escolha Unity 6.3 LTS.
3. Selecione o template Universal 3D (URP), não o template Built-In.
4. Nomeie o projeto KairoUnity.
5. Salve em uma pasta local com espaço livre, por exemplo Documentos/UnityProjects/KairoUnity.
6. Clique Create Project e aguarde a importação inicial terminar.

O template URP já prepara o pipeline básico. Não instale um segundo render pipeline por cima dele.

## 4. Pacotes planejados
Na Etapa 1, abra Window > Package Manager, selecione Unity Registry e instale as versões compatíveis sugeridas pelo próprio Editor:

| Pacote | Uso |
|---|---|
| Input System | teclado, mouse e controle |
| Cinemachine | câmera e cutscenes |
| Shader Graph | materiais toon |
| Visual Effect Graph | VFX de GPU para PC |
| Timeline | sequências |
| Addressables | conteúdo carregável |
| AI Navigation | NavMesh e IA |
| Splines | rios, estradas e caminhos |
| Terrain Tools | edição de terreno |
| TextMeshPro | textos e HUD |
| Test Framework | testes automatizados |

URP já oferece Volumes e recursos de renderização para pós-processamento. Não instale Post Processing Stack v2 como requisito obrigatório de URP. A lista é planejada; a Etapa 1 instalará primeiro apenas o que for usado pela fundação. Package Manager registra versões resolvidas em Packages/manifest.json e packages-lock.json.

## 5. Ativar Input System
Depois de instalar Input System, aceite a solicitação de habilitação/reinício se aparecer. Se não aparecer, vá a Edit > Project Settings > Player > Other Settings e confira Active Input Handling. Use Input System Package (New), ou Both durante a migração se a etapa instruir. Reinicie quando solicitado.

## 6. GitHub
MESTRE é um repositório privado. Na Etapa 1 conectaremos a pasta local usando GitHub Desktop ou Git. Não envie Library, Temp, Obj, Builds e Logs. Mantenha arquivos .meta, Packages/manifest.json, Packages/packages-lock.json e ProjectSettings versionados.

## 7. Android futuramente
Quando a versão PC estiver estável:
1. No Hub, abra Installs e use Add modules na instalação do Editor.
2. Instale Android Build Support, Android SDK & NDK Tools e OpenJDK.
3. No Editor, use File > Build Profiles e adicione Android.
4. Teste em dispositivo real e ajuste sombras, vegetação, resolução de efeitos e pós-processamento.

O Android será uma adaptação com presets e alternativas visuais; não presumiremos que os efeitos de PC terão o mesmo custo em qualquer celular.

## 8. Problemas comuns
- **Template URP não aparece:** confirme a versão do Editor e aguarde o Hub atualizar a lista de templates.
- **Materiais magenta/rosa:** confira se o projeto foi criado como Universal 3D (URP) e se o shader é compatível.
- **Input não responde:** confira Active Input Handling e se a Action Map está habilitada.
- **Pacote falha:** confira conexão, compatibilidade com Editor 6000.3 e Console; não copie DLLs aleatórias.
- **Android não aparece:** instale os três módulos Android pelo Hub e reinicie o Editor.

## 9. Referências oficiais
- Unity Hub: https://unity.com/download
- Lançamentos Unity 6: https://unity.com/releases/unity-6
- Suporte LTS: https://unity.com/releases/unity-6/support
- Manual Unity 6.3: https://docs.unity.com/en-us/engine/6000.3/manual
