# Direção gráfica e presets de qualidade

## Objetivo visual
Buscar uma apresentação anime forte e consistente: formas limpas, silhueta legível, cores por região, iluminação com intenção, sombra controlada, rim light, materiais estilizados e VFX com ritmo. Gráfico de alta qualidade não significa colocar todos os efeitos ao máximo em toda plataforma; significa usar cada recurso onde ele realmente melhora a imagem.

## PC — preset Extreme
- URP com Render Scale 1.0 ou superior apenas se a GPU suportar.
- Sombras suaves com cascatas, distância ampliada e resolução alta.
- SSAO via Renderer Feature compatível, color grading, bloom controlado, vignette sutil e depth of field apenas em cutscenes.
- Reflection Probes e probes de iluminação; iluminação baked/mixed para cenário e dinâmica para personagem/efeitos.
- Shader toon com faixas de luz, outline inverted-hull, rim light e especular estilizado.
- VFX Graph para efeitos de PC quando apropriado; trails, decals, partículas e distorções em golpes.
- Vegetação GPU-instanced, LODs, occlusion culling e Addressables.
- Motion blur apenas em momentos curtos e opcionais, nunca para esconder baixa nitidez.

## Android — preset Ultra Mobile
- Mesma direção artística e os mesmos materiais base, mas com variantes de custo.
- ARM64, Vulkan como primeira opção e OpenGL ES como alternativa de compatibilidade.
- Sombras dinâmicas limitadas por distância e número de luzes; iluminação baked onde for possível.
- Bloom e grading com valores moderados; evitar cadeia excessiva de pós-processamento.
- Partículas e trails com limites explícitos; sem depender de VFX Graph para mecânicas importantes.
- Vegetação com instancing e densidade ajustável; LOD e culling desde o início.
- Resolução e qualidade configuráveis; cenas carregadas por região.
- Testar aquecimento, memória, stutter e drenagem de bateria em aparelho real.

## Shader toon inicial
O projeto inclui ToonLitOutline.shader: duas passagens de renderização, outline por inverted hull, iluminação toon com limiar e suavidade, rim light e especular estilizado. É uma base de shader, não um pacote artístico final. Espessura do contorno depende de escala e distância da câmera e deverá ser ajustada por tipo de modelo.

## VFX e plataformas
A documentação da Unity para 6000.3 observa que o suporte completo do Visual Effect Graph a URP e dispositivos mobile ainda está em desenvolvimento. Portanto:
- PC: VFX Graph poderá criar grandes auras, feixes, campos de energia e tempestades.
- Android: reproduzir a mesma linguagem com Particle System, meshes, trails, shaders e pooling.
- Não colocar lógica de dano ou gameplay dentro de um efeito visual.
- Efeitos devem ser desligáveis por preset e por acessibilidade.

## Presets
- **Baixo:** menos sombras dinâmicas, menor distância de vegetação, partículas reduzidas e pós-processamento mínimo.
- **Médio:** sombras limitadas, densidade moderada e bloom simples.
- **Alto:** sombras melhores, LOD distante, mais vegetação e efeitos completos.
- **Ultra PC:** sombras em cascata, pós-processamento completo, densidade elevada, maior distância de visão e VFX avançados.
- **Ultra Mobile:** alta qualidade dentro dos recursos disponíveis, com sombras e partículas controladas; não é idêntico ao Ultra PC.

## Critérios de aceitação
Medir GPU/CPU frame time, memória, draw calls, carregamento e temperatura. A meta de 60 FPS é uma meta de teste, não uma garantia. O preset mais alto deve ter opção de retorno e nunca impedir o usuário de baixar qualidade.
