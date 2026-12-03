# Pipeline de assets — modelos, materiais, animações e áudio

## Princípios
Placeholders gerados por código servem para testar proporção, gameplay e colisão; não serão apresentados como assets finais. Conteúdo artístico final requer revisão de modelagem, UVs, materiais, rig, animação, iluminação e coerência de estilo.

Antes de integrar qualquer arquivo, verificar licença, uso comercial, redistribuição, atribuição e compatibilidade. Manter fonte, autor, URL, licença e data em CREDITS.md.

## Fontes de conteúdo
- Kenney — https://kenney.nl/assets
- Quaternius — https://quaternius.com
- Poly Haven — https://polyhaven.com
- Unity Asset Store — https://assetstore.unity.com
- itch.io — https://itch.io/game-assets
- Mixamo — https://www.mixamo.com
- Synty — https://syntystore.com
- Freesound — https://freesound.org
- OpenGameArt — https://opengameart.org

A página do asset é a fonte definitiva da licença; não assumir que todos os produtos de uma plataforma têm os mesmos termos. Mixamo e Synty também exigem leitura de condições específicas.

## Importação de modelos humanoides
1. Coloque FBX em Assets/_Project/Art/Characters/Nome/Models.
2. Coloque texturas em Textures e materiais em Materials.
3. No Inspector do FBX, verifique escala, eixos, compressão e rig.
4. Configure Humanoid somente se o esqueleto for compatível; valide Avatar.
5. Crie Animator Controller em Assets/_Project/Animations/Nome.
6. Separe locomotion, combate, reações, travessia e cutscenes.
7. Teste numa cena isolada antes de trocar o placeholder.

## Direção de personagem
A linguagem deve combinar silhuetas claras, proporções estilizadas, formas reconhecíveis e materiais controlados. Todos os personagens precisam pertencer ao mesmo universo visual. Evitar modelos de estilos, escalas ou proporções incompatíveis na mesma cena.

## Materiais e texturas
Usar URP shaders. Base Color em sRGB; mapas de normal no tipo Normal Map; máscaras e dados lineares configurados como Non-Color quando aplicável. Controlar tamanho de textura por plataforma e usar mipmaps para objetos 3D distantes. Texturas grandes devem ter variantes Android com resolução e compressão apropriadas.

## Áudio
Termos de pesquisa:
- Passos: wood footsteps soft, grass footsteps, stone footsteps, sand footsteps.
- Ambiente: bamboo forest wind ambience, mountain waterfall ambience, desert wind ambience, volcano rumble ambience.
- Combate: anime sword whoosh, light punch impact, heavy impact thud, energy charge up, energy projectile whoosh, electric crackle.
- Interface: fantasy menu confirm, soft menu cancel, quest complete chime.
- Criaturas: monster growl short, stone creature movement, boss roar fantasy.

Evitar extração de trilhas, vozes, personagens ou efeitos de jogos/animes comerciais. Para música final, preferir composição original ou licenciada.

## Estrutura
- Modelos: Art/Characters, Environments e Props.
- Texturas: Art/Textures.
- Materiais: Art/Materials.
- Animações: Animations.
- SFX, música e ambientes: Audio/SFX, Audio/Music e Audio/Ambience.
- Prefabs aprovados: Prefabs.
- Fontes e licença: docs/CREDITS.md ou CREDITS.md no repositório.

## Checklist
- [ ] Licença e uso pretendido verificados.
- [ ] Autor/fonte e atribuição documentados.
- [ ] Escala, pivô e orientação corretos.
- [ ] Texturas e materiais sem erros.
- [ ] Rig/Avatar válidos.
- [ ] Performance medida em PC e Android de referência.
- [ ] Estilo visual compatível com KAIRO.
