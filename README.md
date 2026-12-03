# KAIRO: Ecos do Ki

**Nome de trabalho anterior:** ENERGIA NINJA  
**Engine:** Unity 6.3 LTS — 6000.3.29f1  
**Renderização:** URP 17.3  
**Linguagem:** C#  
**Alvos:** Windows PC e Android ARM64 (APK)  
**Identificador Android planejado:** com.kairo.ecosdoki

KAIRO é um RPG de ação e aventura 3D de mundo aberto com direção de arte anime, cel-shading, exploração vertical, combate técnico, poderes de Ki e uma história original ambientada no continente de Arah.

## Estado real do repositório

- [x] Documentação revisada do conceito, narrativa, regiões, arquitetura, arte e APK.
- [x] Projeto Unity inicial criado em KairoUnity.
- [x] Pacotes base declarados no Package Manager.
- [x] Fundação C#: eventos, estados, movimento, input, câmera e salvamento JSON.
- [x] Controles touch: analógico, área de câmera e botões de pulo, ataque e corrida.
- [x] Shader toon inicial com outline inverted-hull, rim light e iluminação em faixas.
- [x] Ferramenta de Editor para gerar uma cena blockout de Hoshimura.
- [x] Ferramenta de Editor para configurar Android ARM64 e gerar APK.
- [ ] Abrir no Unity Editor, aguardar importação e corrigir qualquer incompatibilidade de pacote/Editor.
- [ ] Gerar Hoshimura, entrar em Play Mode e testar no PC.
- [ ] Gerar e instalar APK em aparelho real; só então considerar a base validada.
- [ ] Construir campanha, combate, poderes, inimigos, assets finais, missões, chefes e as oito regiões.

**Transparência:** os arquivos foram gravados no GitHub, mas este ambiente não executou o Unity Editor. Portanto, não há alegação de compilação Unity ou APK já gerado. O projeto tem automação para que esses testes sejam feitos no Editor.

## Abrir e testar

1. Clone o repositório privado.
2. Abra a pasta KairoUnity pelo Unity Hub com Unity 6000.3.29f1.
3. Aguarde o Package Manager e a compilação terminarem.
4. No menu superior do Editor, escolha KAIRO > World > Gerar cena inicial Hoshimura.
5. Abra a cena gerada e aperte Play.

## Gerar APK

Instale Android Build Support, Android SDK & NDK Tools e OpenJDK pelo Unity Hub. No Editor, configure Active Input Handling como Both, depois use:

1. KAIRO > Android > 1 - Configurar projeto para APK.
2. KAIRO > Android > 2 - Gerar APK.

Saída planejada: Builds/Android/KAIRO-Ecos-do-Ki.apk. Consulte docs/ANDROID_APK_PIPELINE.md antes do primeiro build.

## Documentação

- [Visão e escopo](docs/ETAPA_0_GDD.md)
- [História e personagens](docs/HISTORIA_E_PERSONAGENS.md)
- [Mundo e regiões](docs/MUNDO_E_REGIOES.md)
- [Arquitetura técnica](docs/ARQUITETURA_TECNICA.md)
- [Roadmap e arquivos](docs/ROADMAP_E_ARQUIVOS.md)
- [Guia de instalação](docs/GUIA_DE_INSTALACAO.md)
- [Pipeline de assets](docs/PIPELINE_DE_ASSETS.md)
- [Direção gráfica e qualidade](docs/GRAFICOS_E_QUALIDADE.md)
- [Pipeline de APK Android](docs/ANDROID_APK_PIPELINE.md)

O repositório MESTRE é privado. O repositório Android-jarvis não foi alterado.
