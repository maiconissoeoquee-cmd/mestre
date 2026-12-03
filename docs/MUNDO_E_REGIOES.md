# Mundo e regiões — Arah

Arah é um continente cercado por mares e correntes de Ki. As oito regiões formam uma rota narrativa e serão carregadas como cenas conectadas, com chunks quando necessário. O mundo completo não será uma única cena gigante.

## As oito regiões

1. **Vale de Hoshimura — inicial:** vila rural, cerejeiras, riachos e santuário antigo. Paleta rosa, verde e madeira quente; vento com pétalas. Hub, treino, primeira missão, descoberta e minichefe. Marco: Sino de Ressonância silencioso. Esta é a vertical slice inicial.
2. **Floresta de Shizuka:** bambuzal denso, neblina, raízes e ruínas. Verdes profundos e luz ciano. Desafios de orientação por som, armadilhas naturais e inimigos furtivos. Marco: Bosque dos Sussurros.
3. **Cordilheira de Aokami:** picos, pontes, cavernas e cachoeiras. Azuis frios e pedra. Escalada, vento, quedas d'água e plataformas. Marco: Observatório das Nuvens.
4. **Deserto de Kharuun:** dunas, cânions, ruínas enterradas e cidades de pedra. Ocre, dourado e sombra violeta. Tempestades, puzzles de luz e exploração subterrânea. Marco: Biblioteca Soterrada.
5. **Arquipélago Celeste de Tenkuu:** ilhas flutuantes, pontes de energia e jardins suspensos. Branco, turquesa e dourado. Planar, correntes ascendentes e controle de Ki no ar. Marco: Jardim do Primeiro Vento.
6. **Neo-Kyoto:** metrópole futurista sobre ruínas, letreiros, trens elevados e bairros contrastantes. Magenta, ciano e azul noturno. Combate urbano, perseguições e puzzles de circuito de Ki. Marco: Torre de Ressonância.
7. **Caldeira de Kuron:** vulcão sombrio, rios de lava, forjas e cinzas. Carvão e laranja incandescente. Calor, plataformas temporárias e inimigos resistentes. Marco: Forja do Véu.
8. **Reino Espiritual — Yomi no Ura:** espaço de memórias, árvores suspensas, águas espelhadas e arquitetura fragmentada. Branco perolado, lavanda e dourado. Provas de memória e arenas mutáveis. Marco: Coração-Raiz.

## Progressão e conexões
Hoshimura inicia a jornada. Shizuka apresenta exploração furtiva; Aokami amplia travessia vertical; Kharuun aprofunda puzzles; Tenkuu exige planar; Neo-Kyoto revela a Ordem do Véu; Kuron testa domínio elemental; Yomi no Ura conclui a campanha. Atalhos, retornos e viagens rápidas serão liberados por habilidades e marcos narrativos.

## Vertical slice Hoshimura
A área inicial contém praça, oficina de Toma, casa de Hana, ponte do riacho, Caminho das Cerejeiras, clareira de treino, entrada da floresta e santuário. A borda da slice será explicada por trilhas bloqueadas, portões antigos e diálogos — sem fingir que outras regiões já estão prontas.

## Implementação Unity
Uma cena de bootstrap; uma cena por região; subcenas/chunks quando necessário; Addressables para conteúdo carregável; pontos de entrada e saída nomeados; NavMesh por região; Splines para rios, estradas e trilhas; dados de região em ScriptableObjects. LOD, culling e instancing serão aplicados após medições.
