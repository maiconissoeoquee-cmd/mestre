# KAIRO: Ecos do Ki

Engine: Unity 6.3 LTS — 6000.3.29f1
Renderização: URP 17.3
Linguagem: C#
Alvos: Windows PC e Android ARM64 (APK)
Identificador Android: com.kairo.ecosdoki

KAIRO é um RPG de ação e aventura 3D com direção anime, cel-shading, exploração vertical, combate técnico e poderes de Ki.

## Estado real do repositório

- [x] Documentação de visão, história, regiões, arquitetura, qualidade gráfica e APK.
- [x] Projeto Unity inicial e manifesto de pacotes.
- [x] Core, input, movimento, câmera, salvamento JSON e controles touch.
- [x] Shader toon inicial e geração de Hoshimura blockout pelo Editor.
- [x] Correções estáticas para assemblies, módulo de UI, câmera, ataque e backups de save.
- [x] Método customizado de build Android e workflow GitHub Actions.
- [ ] Primeira importação/compilação real no Unity Editor ou runner GameCI.
- [ ] APK compilado, instalado e testado em hardware real.
- [ ] Combate completo, progressão, conteúdo narrativo, assets finais e oito regiões.

**Não existe APK gerado ainda.** O workflow requer os GitHub Actions Secrets UNITY_LICENSE, UNITY_EMAIL e UNITY_PASSWORD. Configure-os conforme docs/BUILD_ON_GITHUB.md.

## Build Android pelo GitHub

https://github.com/maiconissoeoquee-cmd/mestre/actions/workflows/android-apk.yml

Depois de configurar os três Secrets, clique em Run workflow. Ao terminar, baixe o artefato KAIRO-Ecos-do-Ki-APK.

## Build local
Abra KairoUnity com Unity 6000.3.29f1, configure o URP, habilite o Input System, gere a cena por KAIRO > World > Gerar cena inicial Hoshimura e teste no Play Mode.

## Documentos
- docs/ETAPA_0_GDD.md
- docs/HISTORIA_E_PERSONAGENS.md
- docs/MUNDO_E_REGIOES.md
- docs/ARQUITETURA_TECNICA.md
- docs/ROADMAP_E_ARQUIVOS.md
- docs/GUIA_DE_INSTALACAO.md
- docs/GRAFICOS_E_QUALIDADE.md
- docs/PIPELINE_DE_ASSETS.md
- docs/ANDROID_APK_PIPELINE.md
- docs/BUILD_ON_GITHUB.md

O repositório MESTRE é privado. O repositório Android-jarvis permanece intacto.
