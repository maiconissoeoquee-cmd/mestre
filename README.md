# KAIRO: Ecos do Ki

**Repositório público:** https://github.com/maiconissoeoquee-cmd/mestre

- Engine: Unity 6.3 LTS — 6000.3.29f1
- Renderização: URP 17.3
- Linguagem: C#
- Alvos planejados: Windows PC e Android ARM64 (APK)
- Identificador Android: `com.kairo.ecosdoki`

KAIRO é um RPG de ação e aventura 3D com direção anime, exploração e combate com poderes de Ki.

## Estado real do projeto

Este repositório contém a fundação técnica inicial e uma cena de blockout gerada pelo Editor. Não é ainda um jogo completo nem uma build final.

- [x] Documentação inicial de visão, história, regiões e arquitetura.
- [x] Projeto Unity inicial, manifesto de pacotes e assemblies Runtime/Editor.
- [x] Scripts iniciais de movimento, câmera orbital, Input System e controles touch.
- [x] Salvamento JSON versionado com cinco slots e backup.
- [x] Shader toon experimental com passe de contorno.
- [x] Gerador Editor para a cena geométrica de Hoshimura.
- [x] Workflow de validação estática do repositório.
- [x] Workflow de build Android preparado para GitHub Actions.
- [ ] Compilação real do Editor/URP e dos shaders no runner.
- [ ] APK compilado, baixado, instalado e testado em aparelho.
- [ ] Modelos, rigging, animações, texturas e áudio finais.
- [ ] Combate completo, progressão, missões, chefes e regiões restantes.

**Não há APK publicado neste momento.** As execuções anteriores pararam antes do Unity Builder porque os três GitHub Actions Secrets exigidos pelo GameCI não estavam configurados.

## Validar o repositório

O workflow **KAIRO - Repository checks** valida sintaxe C#, JSON, YAML e arquivos essenciais sem exigir licença Unity. É uma verificação estática; não substitui o Editor.

## Gerar e baixar o APK pelo GitHub

Workflow: https://github.com/maiconissoeoquee-cmd/mestre/actions/workflows/android-apk.yml

A build usa GameCI com Unity 6.3 e requer os Actions Secrets:
- `UNITY_LICENSE`: conteúdo do arquivo pessoal `.ulf` ativado pelo Unity Hub.
- `UNITY_EMAIL`: e-mail da conta Unity.
- `UNITY_PASSWORD`: senha da conta Unity.

Os valores devem ser cadastrados apenas em **Settings > Secrets and variables > Actions**. Nunca os coloque no código, issues, commits ou nesta conversa.

Depois que uma build terminar com sucesso, o workflow guarda o artefato e publica um GitHub Release com o APK para download direto:
https://github.com/maiconissoeoquee-cmd/mestre/releases

O APK será uma compilação de teste para Android ARM64, não uma publicação na Play Store.

## Documentos

- `docs/ETAPA_0_GDD.md`
- `docs/HISTORIA_E_PERSONAGENS.md`
- `docs/MUNDO_E_REGIOES.md`
- `docs/ARQUITETURA_TECNICA.md`
- `docs/ROADMAP_E_ARQUIVOS.md`
- `docs/GUIA_DE_INSTALACAO.md`
- `docs/GRAFICOS_E_QUALIDADE.md`
- `docs/PIPELINE_DE_ASSETS.md`
- `docs/ANDROID_APK_PIPELINE.md`
- `docs/BUILD_ON_GITHUB.md`

O projeto antigo `Android-jarvis` não foi alterado.
