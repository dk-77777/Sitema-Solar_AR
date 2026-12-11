<div align="center">

<img src="Documentation/Media/cosmic-observatory.svg" alt="Cosmic Observatory — AR Sistema Solar. Ilustração conceitual, não captura do aplicativo." width="100%" />

# 🪐 AR Sistema Solar

**Cosmic Observatory · Aprenda, explore e descubra em realidade aumentada.**

![Unity](https://img.shields.io/badge/Unity-6000.0.23f1-102238?logo=unity&logoColor=white)
![Android](https://img.shields.io/badge/Android-ARM64-102238?logo=android&logoColor=63DFFF)
![URP](https://img.shields.io/badge/Render-URP%2017-102238)
![Idioma](https://img.shields.io/badge/Idioma-Portugu%C3%AAs-102238)
![Status](https://img.shields.io/badge/Status-Em%20desenvolvimento-FFCA71?labelColor=102238)

[Começar](#-comece-por-aqui) · [Experiências](#-experiências) · [Arquitetura](#-arquitetura) · [Build Android](#-build-android) · [Validação](#-qualidade-e-validação) · [Roadmap](#-roadmap)

</div>

---

> **Estado atual:** projeto recriado do zero, com código-fonte e assets procedurais. **Ainda não foi importado, compilado ou executado no Unity. Não há APK disponível.** Os recursos descritos como presentes existem no código, mas dependem de validação no Editor e em um Android compatível. O banner é uma ilustração conceitual.

## ✨ A proposta

Transformar uma mesa em um pequeno observatório: posicionar o Sistema Solar no ambiente real, explorar os planetas, observar órbitas, experimentar escalas didáticas e alternar para uma representação artística de um buraco negro.

A experiência foi concebida para Android com **AR Foundation + Google ARCore**, renderização **URP**, interface em português e recursos locais, sem depender de streaming de conteúdo durante a exploração.

Três princípios orientam o projeto:

- **Exploração acessível:** aprender com interação, cartões de informação, tour e quiz.
- **Identidade própria:** painéis azul profundo, ciano para interação, dourado solar e violeta para fenômenos extremos.
- **Transparência científica:** escalas comprimidas, sons artísticos e aproximações visuais devem ser identificados.

## 🔭 Experiências

| Área | Presente no código | Estado de validação |
| :--- | :--- | :--- |
| **Sistema Solar** | Sol, oito planetas, Lua, órbitas, cinturão e cometa | Não executado no Unity |
| **Realidade aumentada** | Superfícies horizontais, retículo, criação de âncora e uma raiz de conteúdo | Tracking e ancoragem não testados |
| **Manipulação** | Arrastar, pinça, rotação com dois dedos, bloqueio e reposicionamento | Gestos não testados em Android |
| **Simulação** | Relógio próprio, pausa, velocidades de 0,25× a 100× | Testes NUnit preparados, não executados |
| **Aprendizado** | Dados planetários, comparação de tamanhos, disposição de eclipse, tour de 64 s e quiz | Revisão funcional e científica pendente |
| **Buraco negro** | Núcleo, disco de linhas, parâmetros visuais e matéria com quantidade limitada | Aproximação inicial; efeitos avançados pendentes |
| **Interface** | HUD em português, painel de dados, configurações e tratamento de safe area | Sem revisão visual em aparelho |
| **Áudio** | Três sons próprios e volumes por canal em código | Sem teste auditivo; AudioMixer pendente |
| **Demonstração** | Visualização sem tracking, destinada ao desenvolvimento | Não executada no Editor |

### O que as representações significam

Os tamanhos e as distâncias usam **escalas diferentes e comprimidas** para caber na mesa. Os mapas incluídos são **sintéticos e estilizados**, sem precisão cartográfica. O áudio é design sonoro artístico. O buraco negro é uma aproximação gráfica e didática, sem simulação relativística.

O modo de demonstração não comprova funcionamento de RA. A disposição de eclipse ainda não representa uma implementação completa de sombras físicas.

## 🚀 Comece por aqui

### 1. Obtenha o projeto

```bash
git clone https://github.com/dk-77777/Sitema-Solar_AR.git
cd Sitema-Solar_AR
```

Esses comandos se aplicam **após o projeto ser enviado ao remoto**. Se recebeu um ZIP, extraia-o e localize a pasta que contém `Assets`, `Packages` e `ProjectSettings`.

### 2. Prepare o Unity

| Requisito | Configuração declarada |
| :--- | :--- |
| Editor | Unity **6000.0.23f1** |
| Módulos | Android Build Support, Android SDK & NDK Tools e OpenJDK |
| Renderização | Universal Render Pipeline |
| Dispositivo para teste físico | Android compatível com ARCore, câmera e Serviços do Google Play para RA |
| Conectividade de preparação | Download do Editor, módulos e pacotes |

No **Unity Hub**, adicione a pasta do projeto e abra com a versão indicada. Aguarde a resolução dos pacotes antes de usar os menus do projeto.

> As versões estão declaradas, mas ainda não foram resolvidas e verificadas no Editor. Para migrar para Unity 6.3 LTS, preserve uma cópia e confira compatibilidade de pacotes, APIs e shaders.

### 3. Gere a cena

No Editor, execute:

```text
Cosmic → 1. Preparar projeto e cena
```

O gerador em [`ProjectBuilder.cs`](Assets/Editor/ProjectBuilder.cs) foi escrito para criar:

- Cena `Assets/Scenes/CosmicObservatory.unity`.
- Prefab de aplicação `Assets/Prefabs/CosmicApplication.prefab`.
- Configurações de URP e AR Background.
- AR Session, XR Origin, câmera e gerenciadores de planos, raycasts e âncoras.
- Configurações Android e seleção do provedor ARCore.

**Esses arquivos gerados ainda não existem no checkout inicial.** A geração exige que o código compile e que as APIs sejam compatíveis com os pacotes resolvidos. Revise o Console e o XR Project Validation antes de continuar.

### 4. Execute e valide

Use **Play** para inspecionar o modo de demonstração. Para RA real, compile e instale em um Android compatível, autorize a câmera e aponte para uma mesa ou piso com textura e boa iluminação.

O fluxo detalhado está em [`README_EXECUCAO.md`](README_EXECUCAO.md).

## 🎮 Controles previstos no código

| Ação | Controle |
| :--- | :--- |
| Posicionar | Toque em uma superfície horizontal válida |
| Mover | Arraste sobre a superfície, com posição desbloqueada |
| Redimensionar | Pinça com dois dedos |
| Girar | Rotação com dois dedos |
| Explorar um planeta | Toque no corpo ou use Anterior / Próximo |
| Pausar o universo | Pausar / Retomar |
| Alterar tempo | Velocidade: 0,25× → 1× → 10× → 100× |
| Alternar experiência | Sistema Solar / Buraco negro |
| Explorar fenômenos | Erupção, Eclipse e Lançar matéria |
| Aprender | Tour e Quiz |
| Ajustar acessibilidade | Rótulos, movimento reduzido, áudio e vibração |

A implementação de entrada, o bloqueio de toques sobre a UI e as dimensões reais dos alvos de toque precisam ser verificados no dispositivo.

## 🧩 Arquitetura

```mermaid
flowchart TD
    Builder[ProjectBuilder · Editor] --> Scene[Cena e configurações]
    Scene --> AR[ARPlacementController]
    Scene --> HUD[HUDController]
    AR --> Tracking[Planos · Raycasts · Âncoras]
    AR --> World[CosmicWorld]
    HUD --> AR
    HUD --> World
    HUD --> Audio[AudioDirector]
    World --> Data[PlanetData]
    World --> Clock[SimulationClock]
    World --> Effects[CosmicEffects]
    World --> Assets[Texturas · Shaders · Primitivas]
```

| Componente | Responsabilidade |
| :--- | :--- |
| [`ARPlacementController`](Assets/Scripts/ARPlacementController.cs) | Disponibilidade de RA, câmera, posicionamento e manipulação |
| [`CosmicWorld`](Assets/Scripts/CosmicWorld.cs) | Construção procedural dos corpos e alternância das experiências |
| [`PlanetData`](Assets/Scripts/PlanetData.cs) | Dados dos oito planetas e relógio de simulação independente |
| [`CosmicEffects`](Assets/Scripts/CosmicEffects.cs) | Arcos solares procedurais com quantidade limitada |
| [`HUDController`](Assets/Scripts/HUDController.cs) | Interface, configurações, cartões, tour e quiz |
| [`AudioDirector`](Assets/Scripts/AudioDirector.cs) | Fontes de áudio, volumes e persistência das preferências de áudio |
| [`ProjectBuilder`](Assets/Editor/ProjectBuilder.cs) | Geração da cena e entrada para compilação Android |

### Estrutura do repositório

```text
Sitema-Solar_AR/
├── Assets/
│   ├── Editor/                 # Geração da cena e build
│   ├── Resources/
│   │   ├── Audio/              # Sons sintetizados originais
│   │   └── Textures/           # Mapas planetários sintéticos
│   ├── Scripts/                # RA, simulação, UI, dados e áudio
│   ├── Shaders/                # Planetas e nuvens
│   └── Tests/Editor/           # Testes NUnit preparados
├── Documentation/
│   ├── Media/                  # Identidade visual do repositório
│   └── Originais/              # Prompt mestre e material da aula
├── Packages/manifest.json      # Dependências declaradas
├── ProjectSettings/            # Versão do Editor
├── Tools/                      # Assets, verificações e build
├── ASSET_MANIFEST.csv
├── CONTINUAR_NO_OUTRO_CHAT.md
├── DIRECAO_VISUAL.md
├── README_EXECUCAO.md
├── RELATORIO_VALIDACAO.md
└── THIRD_PARTY_NOTICES.md
```

### Dependências declaradas

| Pacote | Versão |
| :--- | :--- |
| Universal RP | `17.0.3` |
| AR Foundation | `6.0.3` |
| Google ARCore XR Plugin | `6.0.3` |
| XR Interaction Toolkit | `3.0.5` |
| XR Plug-in Management | `4.5.0` |
| Input System | `1.11.2` |
| Unity UI | `2.0.0` |
| Test Framework | `1.4.5` |

A fonte de verdade é [`Packages/manifest.json`](Packages/manifest.json). O Toolkit está declarado; a manipulação atual foi escrita diretamente no controlador de RA. A presença de um pacote não significa que todos os seus recursos sejam utilizados ou tenham sido validados.

## 📦 Build Android

Configuração prevista pelo gerador:

| Propriedade | Valor |
| :--- | :--- |
| Identificador | `com.cosmicobservatory.sistemasolar` |
| Arquitetura | ARM64 |
| Backend | IL2CPP |
| API gráfica | OpenGLES3 |
| Android mínimo | API 26 |
| Target SDK | Maior versão instalada compatível; confirmar no build |
| Orientação | Retrato |
| Saída | `Builds/AR_SistemaSolar.apk` |

### Windows · PowerShell

```powershell
$env:UNITY_EDITOR = 'C:\Program Files\Unity\Hub\Editor\6000.0.23f1\Editor\Unity.exe'
.\Tools\build.ps1
```

### Linux · Bash

```bash
export UNITY_EDITOR='/caminho/para/Unity/Editor/Unity'
bash Tools/build.sh
```

Também existe o menu `Cosmic → 2. Compilar APK Android` no Editor.

Os scripts verificam a presença do APK e calculam SHA-256 após sucesso. O gerador solicita um build sem `BuildOptions.Development`. **Build de release, assinatura e execução real ainda precisam ser confirmados.** Chaves de assinatura não devem entrar no Git.

Não há `AR_Base.apk` nem `AR_SistemaSolar.apk` nesta revisão. `Builds/`, APKs e AABs são ignorados pelo Git.

## 🧪 Qualidade e validação

### Verificações locais disponíveis

Com Python e um ambiente virtual:

```bash
python -m venv .venv
# Windows: .venv\Scripts\Activate.ps1
# Linux/macOS: source .venv/bin/activate
python -m pip install -r Tools/requirements-tools.txt
python Tools/check_sources.py
```

A verificação estática cobre:

- Parsing sintático dos arquivos C# com tree-sitter.
- Leitura dos JSONs de dependências e assemblies.
- Integridade SHA-256 dos 15 assets do manifesto.
- Decodificação dos PNGs e verificação de WAV mono sem pico no limite digital.

Ela **não compila C# ou shaders**, não resolve APIs Unity e não mede qualidade visual, áudio percebido ou desempenho.

### Testes Unity preparados

Em `Assets/Tests/Editor/CosmicTests.cs`, há cinco testes para dados planetários, pausa, velocidade, repetição de ângulo orbital e rejeição de delta de tempo negativo. Devem ser executados no **Test Runner / EditMode** após a importação.

| Verificação | Resultado registrado |
| :--- | :--- |
| Parsing dos oito arquivos C# | Passou |
| JSONs e 15 hashes de assets | Passaram |
| PNGs e limites digitais dos WAVs | Passaram |
| Sintaxe do script Bash | Passou |
| Testes NUnit | Não executados |
| Importação Unity e compilação de shaders | Não executadas |
| Geração de APK | Bloqueada pela ausência do Editor no ambiente de criação |
| Tracking, instalação e gestos Android | Não executados |
| Desempenho, memória e aquecimento | Não medidos |

Há um workflow de [verificações estáticas](.github/workflows/static-checks.yml) preparado para GitHub Actions. A execução remota só poderá ser confirmada após o envio do repositório ao GitHub.

Evidências e limitações completas: [`RELATORIO_VALIDACAO.md`](RELATORIO_VALIDACAO.md).

## 🎨 Arte, áudio e licenças

Os recursos incluídos foram gerados por [`Tools/generate_assets.py`](Tools/generate_assets.py): **12 texturas sintéticas e três sons originais**. São disponibilizados sob **CC0 1.0**, conforme [`THIRD_PARTY_NOTICES.md`](THIRD_PARTY_NOTICES.md). A geração é determinística; os arquivos atuais estão registrados no manifesto.

```bash
python Tools/generate_assets.py
python Tools/check_sources.py
```

A regeneração sobrescreve os assets procedurais e o manifesto: use-a apenas quando desejar regenerá-los, preservando qualquer trabalho posterior.

A CC0 dos assets originais **não se aplica automaticamente ao código, aos documentos da aula, ao Unity ou às dependências**. Não há uma licença geral de código declarada nesta revisão.

### Fontes previstas para aprimoramento

- [Solar System Scope](https://www.solarsystemscope.com/textures/): mapas planetários, com licença a reconferir por aquisição.
- [NASA 3D Resources](https://science.nasa.gov/3d-resources/): referências e candidatos, com condições por item.
- [Kenney Interface Sounds](https://kenney.nl/assets/interface-sounds): candidatos para a interface.
- [Freesound](https://freesound.org/): candidatos de sound design, com licença individual.
- [NASA Planetary Fact Sheet](https://nssdc.gsfc.nasa.gov/planetary/factsheet/): referência para revisão dos dados.

Nenhum asset dessas bibliotecas foi incorporado. O acesso à Solar System Scope recebeu bloqueio de rede no ambiente de criação. Cada importação futura deve registrar procedência, licença, atribuição, resolução e alterações no manifesto.

## 🛠 Roadmap

### Fundação e integração

- [x] Criar a estrutura de projeto, assemblies e scripts de build.
- [x] Escrever a primeira implementação procedural e o HUD.
- [x] Incluir assets próprios com manifesto e hashes.
- [x] Preparar testes NUnit e verificações estáticas.
- [ ] Resolver pacotes, compilar e corrigir incompatibilidades no Unity.
- [ ] Gerar a cena e verificar materiais, referências e Project Validation.
- [ ] Validar o primeiro APK funcional em Android.

### Experiência e acabamento

- [ ] Integrar mapas reais licenciados e revisar orientação, UV e compressão.
- [ ] Completar atmosferas, nuvens de Vênus e luas identificadas.
- [ ] Refinar anéis, atividade solar e visualização de eclipse.
- [ ] Implementar distorção local, jatos e acabamento do buraco negro.
- [ ] Adicionar inspeção isolada e comparação de distâncias.
- [ ] Completar AudioMixer, áudio espacial e transições sonoras.
- [ ] Revisar ancoragem, ciclo de vida Android e tratamento de permissões.
- [ ] Validar HUD em duas proporções, safe areas e dimensões de toque.

### Entrega

- [ ] Executar testes Unity e testes físicos de tracking e gestos.
- [ ] Medir CPU/GPU quando acessível, memória e sessão de dez minutos.
- [ ] Ajustar perfis Econômico, Equilibrado e Ultra com medições.
- [ ] Gerar APKs base/final, logs, hashes e capturas reais.

## 📚 Documentação

| Documento | Quando consultar |
| :--- | :--- |
| [Guia de execução](README_EXECUCAO.md) | Abertura no Unity e primeiros passos |
| [Relatório de validação](RELATORIO_VALIDACAO.md) | Evidências, lacunas e próximos testes |
| [Direção visual](DIRECAO_VISUAL.md) | Paleta, referências e acabamento |
| [Manifesto de assets](ASSET_MANIFEST.csv) | Procedência, formato, tamanho e hashes |
| [Créditos e direitos](THIRD_PARTY_NOTICES.md) | Escopo das licenças |
| [Continuidade em outra tarefa](CONTINUAR_NO_OUTRO_CHAT.md) | Contexto para retomar em ambiente local |
| [Prompt mestre](Documentation/Originais/AR_SistemaSolar_Prompt_Master.txt) | Escopo completo solicitado |
| [Contribuição](CONTRIBUTING.md) | Rotina de desenvolvimento e revisão |

---

<div align="center">

**Um observatório na palma da mão. Uma construção em andamento.**

Android · Unity · Educação · Realidade aumentada

</div>
