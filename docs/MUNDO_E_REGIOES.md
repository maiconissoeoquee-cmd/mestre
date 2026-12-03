# Mundo e regiões — continente de Arah

Arah será dividido em oito regiões conectadas narrativamente. A estrutura técnica usa uma cena de bootstrap e cenas de região, com subcenas/chunks e Addressables quando necessário. Isso permite ampliar o mundo sem carregar tudo na memória de uma vez.

## 1. Vale de Hoshimura — região inicial
**Silhueta:** vale amplo, montanhas distantes, vila de telhados inclinados, cerejeiras e um riacho.  
**Cores:** rosa de pétalas, verde primaveril, madeira quente e azul claro.  
**Clima:** primavera, vento leve, pétalas em suspensão.  
**Locais:** praça, oficina, casa de Hana, ponte, clareira de treino, caminho da floresta e santuário.  
**Conteúdo:** tutorial, primeira missão, puzzle do sino e minichefe.  
**Marco narrativo:** Sino de Ressonância silencioso.  
**Status:** primeiro blockout gerado por código; arte final e conteúdo de campanha ainda faltam.

## 2. Floresta de Shizuka
Bambuzal denso, névoa baixa, raízes e ruínas tomadas pela vegetação. Verdes escuros com luz ciano filtrada. O jogador aprende a ler sons, rastros e movimentos furtivos. O Bosque dos Sussurros guarda registros contraditórios sobre o ritual antigo.

## 3. Cordilheira de Aokami
Picos, cavernas, pontes, plataformas naturais e grandes cachoeiras. Azuis frios, cinza de pedra e vegetação alpina. O conteúdo aprofunda escalada, vento, saltos e travessia vertical. Marco: Observatório das Nuvens.

## 4. Deserto de Kharuun
Dunas, cânions, ruínas enterradas e cidades de pedra. Ocre, dourado e sombra violeta. Tempestades de areia e puzzles de luz conduzem à Biblioteca Soterrada, que contém registros sobre os oito selos.

## 5. Arquipélago Celeste de Tenkuu
Ilhas flutuantes, jardins suspensos, pontes de energia e correntes ascendentes. Branco, turquesa, azul profundo e dourado. Planar e administrar Ki no ar são essenciais. Marco: Jardim do Primeiro Vento.

## 6. Neo-Kyoto
Metrópole futurista construída sobre fundações antigas. Letreiros luminosos, trens elevados, bairros densos e pátios silenciosos. Magenta, ciano e azul noturno. O jogador descobre a estrutura contemporânea da Ordem do Véu na Torre de Ressonância.

## 7. Caldeira de Kuron
Vulcão sombrio, lava, cinzas, forjas abandonadas e cavernas quentes. Carvão, vermelho escuro e laranja incandescente. O jogador enfrenta áreas de perigo ambiental, inimigos resistentes e plataformas instáveis. Marco: Forja do Véu.

## 8. Reino Espiritual — Yomi no Ura
Lugar liminar composto por memórias, árvores suspensas, água espelhada e arquitetura fragmentada. Branco perolado, lavanda, preto profundo e dourado. As regras de arenas variam para testar o domínio do jogador. Marco: Coração-Raiz e confronto final.

## Progressão e retorno
Hoshimura é o hub inicial. Shizuka apresenta exploração furtiva; Aokami expande travessia vertical; Kharuun aprofunda puzzles; Tenkuu exige planar; Neo-Kyoto expõe a Ordem do Véu; Kuron testa domínio elemental; Yomi no Ura fecha a campanha.

O jogo deverá permitir retornos a regiões anteriores, atalhos e fast travel desbloqueado. Não será necessário tornar todas as regiões abertas desde o começo: a liberdade cresce conforme habilidades, chaves narrativas e descobertas.

## Implementação de mundo
- Bootstrap persistente e uma cena por região.
- Chunks carregados/descarregados por distância e estado narrativo.
- Addressables para conteúdo pesado e carregamento sob demanda.
- Splines para rios, estradas, trilhas e percursos.
- Terrain e heightmaps gerados por ferramenta de Editor, com seed configurável.
- NavMesh por região/chunk, com links para saltos e travessias.
- Vegetação por GPU instancing quando suportado; densidade e distância por plataforma.
- LOD, occlusion culling e reflection probes conforme medições.

## Regras do primeiro mapa
O mapa Hoshimura deve ser reconhecível pela silhueta e pelos landmarks, não apenas por área grande. A vila, o santuário e a cerejeira de referência precisam orientar o jogador. Limites da vertical slice devem ser explicados por trilhas bloqueadas, portões e diálogos — sem fingir que regiões ainda não produzidas estão prontas.
