# Créditos e licenças

## Mapas planetários

Os 18 mapas de [Solar System Scope / INOVE](https://www.solarsystemscope.com/textures/) foram obtidos em 11/12/2026 sob [Creative Commons Atribuição 4.0 Internacional](https://creativecommons.org/licenses/by/4.0/). Mantenha autoria, link da origem, link da licença e indicação das adaptações ao redistribuir. Consulte a [página de origem arquivada](Documentation/Licenses/SolarSystemScope-textures.html) e o [manifesto](ASSET_MANIFEST.csv).

Os JPEGs e o PNG de anéis estão em Assets/Resources/Textures. O Unity gera mipmaps e comprime em ASTC 6×6 no Android. O shader usa a luminância das nuvens terrestres para transparência. Os mapas têm cores ajustadas e podem incluir preenchimento artístico de áreas sem cobertura. A Lua fornece uma textura ilustrativa às demais luas, sem pretensão cartográfica.

O diretório Ultra contém quatro JPEGs da coleção de alta resolução. Os arquivos de Sol e Júpiter têm 4096 × 2048 pixels na origem, apesar do prefixo 8k no endereço. Os da Terra e de Marte têm 8192 × 4096. O importador limita os quatro a 4096 × 2048. O APK recebe dados importados com mipmaps.

## Geometria

PlanetNear, PlanetFar e Rock foram produzidos localmente no Blender. As fontes e a auditoria estão em [Modeling](Documentation/Modeling). Anéis, disco, órbitas, jatos e brilhos são gerados no projeto. A [referência visual de acreção e lente da NASA](https://science.nasa.gov/universe/black-holes/anatomy/) orientou o efeito. Nenhuma imagem ou marca da agência é distribuída.

## Áudio e dados

O clique alternativo é click_002.ogg de [Interface Sounds 1.0, Kenney](https://kenney.nl/assets/interface-sounds), CC0. A [licença incluída](Documentation/Licenses/Kenney-Interface.txt) foi conferida antes da extração. A página de download gera um link temporário. O manifesto identifica a página e o caminho no ZIP. O Unity decodifica o trecho em mono e o app ajusta o ganho.

Os nove WAVs são síntese original sob [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). Os geradores estão em Tools. A trilha e os efeitos representam uma interpretação artística. Os dados de diâmetro e os períodos orbitais foram conferidos com a [Planetary Fact Sheet da NASA](https://nssdc.gsfc.nasa.gov/planetary/factsheet/). As dimensões da cena são estilizadas.

## Dependências e documentos

Unity, a fonte integrada LegacyRuntime e os pacotes em Packages conservam os próprios termos. A fonte LegacyRuntime é carregada diretamente pelo motor. Os documentos fornecidos pelo usuário e materiais da aula são referências do projeto e ficam fora do APK. A licença CC0 do áudio não se estende a esses arquivos. Os antigos mapas sintéticos estão em Documentation/SyntheticAssets, separados dos mapas usados na versão Android.
