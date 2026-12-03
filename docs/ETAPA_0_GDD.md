# Etapa 0 — Documento de visão e design

## Identidade
**Título escolhido:** KAIRO: Ecos do Ki.  
**Título anterior:** ENERGIA NINJA.  
**Gênero:** RPG de ação e aventura 3D em mundo aberto.  
**Câmera:** terceira pessoa, lock-on opcional e câmeras cinematográficas em golpes especiais.  
**Estilo:** anime moderno, cel-shading, contorno estilizado, paleta própria por região e efeitos de energia.  
**Engine:** Unity 6.3 LTS, URP e C#.

O nome KAIRO sugere um caminho ou fluxo que atravessa o mundo. O subtítulo liga a fantasia de poder ao mistério central. O nome ainda é provisório e deverá passar por pesquisa de marca antes de um lançamento comercial.

## Fantasia do jogador
O jogador começa como alguém comum em uma vila isolada. Ao despertar o Ki, passa a perceber correntes invisíveis de energia, alcançar lugares antes inacessíveis e enfrentar criaturas corrompidas. A jornada revela que a história do mundo foi deliberadamente escondida.

## Pilares de design
1. **Movimento expressivo:** explorar e atravessar o cenário deve ser divertido sem combate.
2. **Combate legível:** efeitos espetaculares não podem esconder alcance, telegráficos ou estados dos inimigos.
3. **Exploração recompensadora:** segredos revelam história, atalhos, técnicas ou recursos úteis.
4. **Poder com custo:** Ki permite ações extraordinárias, mas exige decisões sobre consumo e recuperação.
5. **Identidade regional:** cada região tem silhueta, iluminação, vegetação, clima, som e desafios próprios.
6. **Expansão sustentável:** novas regiões e inimigos usam sistemas reutilizáveis.

## Primeira entrega jogável — vertical slice
A primeira região será o Vale de Hoshimura. A duração-alvo de uma primeira visita é de 20 a 30 minutos. Conteúdo de aceite:
- Vila de Hoshimura como hub, com NPCs e pontos de interação.
- Caminho das Cerejeiras, clareira de treino, santuário e pequena área de floresta.
- Jogador com andar, correr, sprint, pulo, esquiva e primeiro impulso de Ki.
- Câmera de terceira pessoa e lock-on básico.
- Um combo corpo a corpo, um ataque carregado e duas técnicas de Ki.
- Dois inimigos comuns com padrões distintos e um minichefe.
- Uma missão principal curta, uma secundária e um desafio de travessia.
- Um baú, um ponto de descoberta e um ponto de viagem rápida desbloqueável.
- HUD essencial, pausa e salvamento/carregamento.

A primeira entrega não terá ainda todas as regiões, seis chefes, multiplayer ou todos os movimentos avançados. Esses conteúdos pertencem a marcos posteriores.

## Loop principal
1. Receber uma pista ou missão.
2. Explorar rotas, recursos e ameaças.
3. Combater ou resolver um desafio ambiental.
4. Obter experiência, materiais, informações ou um novo caminho.
5. Melhorar atributos/equipamentos e técnicas.
6. Avançar na história e abrir uma nova parte do mundo.

## Sistemas previstos para o jogo completo
- Movimento: andar, correr, sprint, pulo duplo, dash aéreo, planar, escalar, correr em paredes, nadar e voo curto de Ki.
- Combate: cinco golpes encadeados, ataque carregado, golpes aéreos, esquiva perfeita, bloqueio, aparo, postura, stagger e finalizadores.
- Ki: projétil, feixe, disparo carregado, teleporte curto, escudo, explosão em área, ultimate e Despertar.
- Elementos: Fogo, Raio, Vento, Água, Sombra e Luz; Água + Raio pode gerar descarga em área.
- RPG: níveis, atributos, três ramos de habilidades, equipamento, raridades, gemas, runas, crafting, melhorias e lojas.
- Mundo: missões, caçadas, tesouros, puzzles, torres, viagem rápida, masmorras, pesca, corrida e eventos.
- NPCs com rotinas simples, diálogos com escolhas e companheiros assistidos por IA.
- Doze arquétipos de inimigos e seis chefes principais.
- HUD, mapa, inventário, habilidades, diário, pausa, configurações e slots de save.
- Áudio dinâmico e cutscenes com Timeline e Cinemachine.

## Direção visual e desempenho
URP com shader toon, faixas de luz, rim light e especular estilizado. Outline por inverted hull nos personagens selecionados; soluções de tela serão avaliadas por qualidade e custo. Volumes URP por região controlarão color grading, bloom moderado, vinheta e efeitos cinematográficos. Céu, água, vegetação, clima e efeitos terão níveis de detalhe escaláveis.

Metas: 60 FPS em PC de referência a definir; presets Baixo, Médio, Alto e Ultra. LOD, culling, pooling, GPU instancing e streaming serão aplicados e medidos. A qualidade final depende também de modelos, rigging, animações, áudio, direção de arte e hardware. Android será uma adaptação posterior, não uma promessa de que todos os efeitos de PC rodarão iguais em qualquer celular.

## Regras de qualidade
Cada etapa terá arquivos completos, referências do Inspector, pacotes, cena de teste, passos para executar, critérios de aceite e soluções para erros comuns. Scripts escritos mas não testados no Editor não serão considerados etapa concluída.
