# Pipeline de arte, modelos, animações e áudio

## Princípio
Placeholders serão gerados por código quando ajudarem a testar mecânicas, mas não serão chamados de assets finais. Personagens e cenários finais precisam de modelos, UVs, materiais, rig, animação, iluminação e revisão artística.

Antes de baixar qualquer asset, conferir licença, atribuição, uso comercial, redistribuição e compatibilidade com Unity. Gratuito não significa automaticamente livre de restrições.

## Modelos, ambientes e materiais
- Kenney — https://kenney.nl/assets
- Quaternius — https://quaternius.com
- Poly Haven — https://polyhaven.com (texturas, HDRIs e modelos com licença CC0)
- Unity Asset Store — https://assetstore.unity.com (filtrar Free e ler termos do asset)
- itch.io — https://itch.io/game-assets (conferir licença de cada item)

A estética anime exige direção visual unificada. Não misturar pacotes incompatíveis sem retrabalhar escala, paleta, materiais e iluminação.

## Personagens e animações
- Mixamo — https://www.mixamo.com; conferir os termos atuais da Adobe/Mixamo.
- Synty — https://syntystore.com; verificar a licença do pacote específico.
- Animações próprias ou contratadas serão separadas em locomotion, combate, reação, travessia e cutscenes.

Importação básica:
1. Colocar FBX em Assets/_Project/Art/Characters/Nome/Models.
2. Colocar texturas e materiais em subpastas próprias.
3. Conferir escala, orientação, rig e Avatar no Inspector.
4. Usar Humanoid apenas quando a estrutura do modelo for compatível.
5. Criar Animator Controller em Assets/_Project/Animations/Nome.
6. Testar clips e transições numa cena isolada antes de substituir o placeholder.

## Áudio
Fontes para pesquisar:
- Freesound — https://freesound.org
- Kenney Audio — https://kenney.nl/assets
- OpenGameArt — https://opengameart.org
- Pixabay Sound Effects — https://pixabay.com/sound-effects/

Termos de busca recomendados:
- Passos: wood footsteps soft; grass footsteps; stone footsteps; sand footsteps.
- Ambiente: bamboo forest wind ambience; mountain waterfall ambience; desert wind ambience; volcano rumble ambience.
- Combate: anime sword whoosh; light punch impact; heavy impact thud; energy charge up; energy projectile whoosh; electric crackle.
- Interface: fantasy menu confirm; soft menu cancel; quest complete chime.
- Criaturas: monster growl short; stone creature movement; boss roar fantasy.

Não extrair músicas, vozes, personagens ou efeitos de jogos/animes comerciais. Para música final, preferir composição original ou licenciada. Antes do lançamento, manter CREDITS.md com fonte, autor, licença, data e atribuições.

## Organização
- Modelos: Assets/_Project/Art/Characters, Environments e Props.
- Texturas: Assets/_Project/Art/Textures.
- Materiais: Assets/_Project/Art/Materials.
- Animações: Assets/_Project/Animations.
- Sons: Assets/_Project/Audio/SFX, Music e Ambience.
- Prefabs aprovados: Assets/_Project/Prefabs.

## Placeholders e aprovação
Ferramentas do Editor podem gerar blockout de terreno, cubos, cápsulas, árvores simples, rochas, pontos de spawn, volumes de teste e UI temporária. Geração procedural não substitui modelagem, texturização, rigging, animação ou composição final.

Checklist de asset:
- [ ] Licença e uso pretendido conferidos.
- [ ] Fonte, autor e atribuição registrados.
- [ ] Escala, orientação e texturas verificadas.
- [ ] Rig/Avatar válido quando aplicável.
- [ ] Performance aceitável em cena de teste.
- [ ] Estilo visual compatível com KAIRO.
