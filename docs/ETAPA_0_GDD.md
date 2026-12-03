# KAIRO: Ecos do Ki — documento de visão do jogo

## 1. Identidade e posicionamento

**Título:** KAIRO: Ecos do Ki.  
**Antigo título de trabalho:** ENERGIA NINJA.  
**Gênero:** RPG de ação e aventura 3D, mundo aberto, foco single-player.  
**Câmera:** terceira pessoa com orbit, lock-on e enquadramentos cinematográficos.  
**Direção visual:** anime moderno, cel-shading, contorno expressivo, paletas de sombra controladas e VFX de energia.  
**Tecnologia:** Unity 6.3 LTS, URP 17, C#.

KAIRO é um título provisório original. Antes de publicar comercialmente, pesquisar marcas e nomes semelhantes. As obras citadas como inspiração são referência de ritmo e sensação, não de personagens, roteiros, cenários ou técnicas copiadas.

## 2. Fantasia principal

O jogador começa em uma vila pequena, sem domínio sobre a energia do mundo. Ao despertar o Ki, passa a perceber correntes de energia em pessoas, ruínas e paisagens. Cada poder novo muda tanto a forma de lutar quanto os caminhos que podem ser explorados.

O objetivo não é criar somente um jogo de combate: o jogador deve desejar atravessar uma montanha, descobrir uma ruína, conhecer alguém e entender o que aconteceu com o mundo.

## 3. Pilares

1. **Movimento com identidade:** corrida, salto, dash, escalada e planar precisam responder com precisão e ter animações claras.
2. **Combate com leitura:** o jogador precisa identificar preparação, alcance, risco, janela de aparo e recuperação dos inimigos.
3. **Poder com consequência:** gastar Ki deve ser uma escolha; técnicas fortes devem ter custo, risco e recuperação compreensíveis.
4. **Exploração que recompensa:** cada segredo oferece história, recurso, atalho, puzzle ou domínio de uma mecânica.
5. **Regiões memoráveis:** cada região apresenta silhueta, cor, iluminação, vegetação, clima, som e inimigos próprios.
6. **Progressão com expressão:** equipamento e árvore de habilidades mudam opções de combate, não apenas números.
7. **Arquitetura expansível:** conteúdo novo deve usar dados e componentes reaproveitáveis, não duplicar sistemas inteiros.

## 4. Primeira entrega jogável — Hoshimura Vertical Slice

A primeira entrega será uma experiência curta, polida e fechada, planejada para 20–30 minutos. Ela provará a qualidade do movimento, câmera, combate, exploração, narrativa e apresentação antes de ampliarmos o mundo.

### Conteúdo da slice
- Praça da vila, oficina de Toma, casa de Hana, riacho, Caminho das Cerejeiras, clareira de treino, trilha da floresta e santuário.
- Nao controlável, teclado/mouse, gamepad e HUD touch.
- Andar, correr, sprint, pulo, controle de câmera e esquiva na versão de gameplay seguinte.
- Um combo corpo a corpo, ataque carregado, defesa simples e duas técnicas de Ki.
- Dois inimigos com padrões distintos e um minichefe com telegráficos.
- Uma missão principal, uma missão secundária, um puzzle curto e um desafio de travessia.
- Baú, ponto de descoberta, recompensa e ponto de fast travel.
- HUD, pausa, salvamento e retorno ao jogo.
- Áudio de ambiente, interface e combate com mixagem clara.

O primeiro gerador atual cria um blockout geométrico de Hoshimura para validar câmera, movimento e controles. Ele não deve ser confundido com a versão de arte final nem com a vertical slice completa.

## 5. Loop principal

Descobrir uma pista → explorar uma rota → observar uma ameaça → lutar ou resolver um desafio → obter recurso/conhecimento → melhorar habilidade/equipamento → desbloquear uma nova rota → avançar na história.

## 6. Sistemas previstos no jogo completo

- Locomoção: andar, correr, sprint, salto duplo, dash aéreo, planar, escalar, corrida em paredes, natação e voo curto de Ki.
- Combate: cinco golpes encadeados, ataque carregado, golpes aéreos, esquiva perfeita, bloqueio, aparo, postura, stagger, finalizadores e hit stop.
- Ki: esfera, feixe, tiro carregado, teleporte curto, escudo, explosão, ultimate e Despertar.
- Elementos: Fogo, Raio, Vento, Água, Sombra e Luz, com reações entre estados.
- RPG: nível, atributos, três ramos de habilidades, equipamentos, raridades, gemas, runas, crafting, melhorias e lojas.
- Mundo: missões, caçadas, tesouros, puzzles, torres, fast travel, masmorras, pesca, corrida e eventos.
- NPCs: rotinas de dia/noite simplificadas, diálogos com escolhas e companheiros com IA de apoio.
- Inimigos: 12 arquétipos e seis chefes principais com fases e padrões distintos.
- UI: título, HUD, mapa, inventário, habilidades, diário, pausa, áudio, gráficos, controles e slots de save.
- Áudio: música por estado, ambientes regionais, efeitos de combate e áudio espacial.
- Cutscenes: Timeline e câmeras Cinemachine.

## 7. Direção técnica e plataformas

O projeto terá uma única base URP e dois conjuntos de qualidade. PC poderá usar iluminação, sombras, pós-processamento, vegetação e efeitos de maior custo. Android receberá materiais e efeitos equivalentes, mas compatíveis com Vulkan/OpenGL ES, memória e largura de banda de dispositivos móveis.

VFX Graph será reservado para efeitos de PC onde for adequado. No Android, efeitos importantes devem ter alternativa por Particle System, mesh trails, shader simples e partículas limitadas. O projeto não será dependente de VFX Graph para gameplay.

O alvo de PC será uma experiência de alta qualidade. O alvo Android será ARM64 com controles touch, orientação horizontal, salvamento local e build IL2CPP. A versão Android será testada em aparelho real e receberá níveis de qualidade apropriados. Não existe promessa de que um único preset Ultra rode bem em todos os aparelhos.

## 8. Critérios de qualidade

- Nenhuma etapa é concluída só porque os arquivos existem.
- Cada sistema deve ter uma cena de teste e passos de reprodução.
- Erros de compilação, referências ausentes e avisos importantes precisam ser resolvidos antes de integrar conteúdo.
- FPS, memória, aquecimento e tempo de carregamento serão medidos em hardware real.
- Assets de terceiros exigem licença e crédito registrados.
- Builds estáveis serão preservados antes de alterações estruturais.
