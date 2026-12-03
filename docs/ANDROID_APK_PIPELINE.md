# Pipeline Android — APK ARM64

## Alvo de build

- Unity 6.3 LTS: `6000.3.29f1`
- URP 17.3
- Android ARM64
- IL2CPP
- Orientação horizontal
- Identificador: `com.kairo.ecosdoki`
- Saída: `build/Android/KAIRO-Ecos-do-Ki.apk`

## Build em nuvem

O workflow `.github/workflows/android-apk.yml` executa GameCI no GitHub Actions. Ele só compila quando os Actions Secrets `UNITY_LICENSE`, `UNITY_EMAIL` e `UNITY_PASSWORD` estão configurados com uma licença Unity Personal válida.

Ao concluir com sucesso:
1. Faz upload do artefato `KAIRO-Ecos-do-Ki-APK` por 30 dias.
2. Publica um GitHub Release com o arquivo `KAIRO-Ecos-do-Ki.apk`.
3. Calcula SHA-256 do APK nos logs da execução.

Link do workflow: https://github.com/maiconissoeoquee-cmd/mestre/actions/workflows/android-apk.yml
Link dos Releases: https://github.com/maiconissoeoquee-cmd/mestre/releases

## O que já está configurado no código

- IL2CPP e ARM64.
- API mínima Android 25 e API-alvo automática do Editor.
- Vulkan com OpenGL ES 3 como alternativa.
- Landscape Left.
- Cena Hoshimura gerada no Editor e incluída na lista de cenas habilitadas.
- BuildPlayerOptions com BuildTarget.Android.

## Estado de validação

As execuções iniciais falharam antes de iniciar o Unity Builder porque faltavam os Secrets de licença. Ainda não existe evidência de que o Editor importou todos os pacotes, compilou os scripts/shaders ou produziu um APK. Não considerar o pipeline validado até obter uma execução verde e instalar o APK em um aparelho real.

## Dispositivo de teste

O Galaxy A51 com Exynos 9611 é um alvo de teste ARM64. A qualidade deve ser validada em sessões reais, medindo FPS, memória, temperatura e estabilidade. Não configurar gráficos extremos como padrão sem medir o aparelho.
