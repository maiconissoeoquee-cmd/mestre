# KAIRO — Ecos do Ki

**Projeto Android nativo. Unity removida.**

KAIRO agora usa Java + Android SDK + OpenGL ES 2.0. Não usa Unity, GameCI, licença Unity, HTML ou navegador.

## Estado honesto

Esta primeira base nativa contém uma Activity Android em tela cheia, renderização 3D OpenGL ES, cenário placeholder, personagem, alvo visual e interação por toque. Ainda não é o RPG de mundo aberto completo: faltam animações, modelos finais, combate real, missões, saves e regiões.

## Gerar APK

O GitHub Actions compila automaticamente em cada push e também pode ser iniciado manualmente em **Actions → KAIRO Android APK → Run workflow**. O APK debug sai em `app/build/outputs/apk/debug/app-debug.apk` e é publicado como artefato e Release.

- [Executar build](https://github.com/maiconissoeoquee-cmd/mestre/actions/workflows/android-apk.yml)
- [Baixar APKs publicados](https://github.com/maiconissoeoquee-cmd/mestre/releases)

## Tecnologia

- Java 17
- Android Gradle Plugin 8.7.3 / Gradle 8.9
- Android SDK 35, minSdk 23
- OpenGL ES 2.0
- Identificador: `com.kairo.ecosdoki`

O repositório é público. O APK de debug é para instalação e testes, não é uma versão assinada para publicação na Play Store.
