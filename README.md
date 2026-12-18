<div align="center">

# Órbita

**O Sistema Solar em realidade aumentada para Android**

Posicione a Terra sobre uma mesa, gire o globo até os polos e abra a maquete para acompanhar os planetas ao redor do Sol.

### [Baixar Órbita 5.0 r7 para Android · 60,6 MB](https://raw.githubusercontent.com/dk-77777/Sitema-Solar_AR/main/Android/Orbita_5.0_r7.apk)

[Instalação](#instalação) · [Gestos](#gestos) · [Abrir no Unity](#abrir-no-unity) · [Créditos](#créditos)

<img src="Documentation/Capturas/terra.png" alt="Terra na vista individual" width="23%"> <img src="Documentation/Capturas/sistema.png" alt="Maquete com as órbitas dos planetas" width="23%"> <img src="Documentation/Capturas/saturno.png" alt="Saturno e seus anéis" width="23%"> <img src="Documentation/Capturas/buraco-negro.png" alt="Buraco negro com disco de acreção" width="23%">

*Capturas do Unity no modo sem câmera. [Ver as 16 imagens](Documentation/Capturas).*

</div>

## Instalação

O APK de teste requer **Android 8.0 ou superior e processador ARM64**. Para usar a realidade aumentada, o aparelho precisa ser compatível com ARCore, ter os Serviços do Google Play para RA e permitir o acesso à câmera.

1. [Baixe o APK](https://raw.githubusercontent.com/dk-77777/Sitema-Solar_AR/main/Android/Orbita_5.0_r7.apk) no celular e abra o arquivo em **Downloads**.
2. Se o Android solicitar, autorize a instalação pelo navegador ou gerenciador de arquivos usado para abrir o APK. Toque em **Instalar**.
3. Abra **Órbita**. Para explorar sem usar a câmera, toque nos três pontos e escolha **Ver sem câmera**. Se a câmera estiver indisponível, toque no aviso que oferece esse modo.

<details>
<summary>Identificação do APK e verificação de integridade</summary>

| Campo | Valor |
| --- | --- |
| Arquivo | [Orbita_5.0_r7.apk](Android/Orbita_5.0_r7.apk) |
| Versão | 5.0 · código 7 |
| Pacote | `com.cosmicobservatory.sistemasolar` |
| Arquitetura | `arm64-v8a` |
| Assinatura | Certificado de teste local · APK Signature Scheme v2 |

Para conferir o download no PowerShell, execute o comando abaixo na pasta do arquivo e compare o resultado com o [SHA-256 publicado](Android/SHA256SUMS).

```powershell
Get-FileHash .\Orbita_5.0_r7.apk -Algorithm SHA256
```

</details>

## Primeira observação em RA

A Terra aparece primeiro. Aponte a câmera para uma superfície horizontal bem iluminada, de preferência com textura visível. Mova o celular devagar até o círculo de posicionamento aparecer. Ele indica quanto espaço o modelo vai ocupar.

Centralize o círculo na área livre e toque quando aparecer **Toque para fixar**. Mude o celular de posição para observar o globo de outro ângulo. Para ver o conjunto, toque no botão de órbitas à esquerda. Toque em um planeta da maquete para abri-lo de perto.

> **Se a mira não estabilizar**, procure uma área com mais detalhes e afaste a mira da borda da mesa. Se os controles sumirem, toque na tela para exibi-los novamente.

## Gestos

| Para | Faça assim |
| --- | --- |
| Girar um astro | Arraste um dedo sobre o globo. |
| Ampliar ou reduzir | Abra ou feche dois dedos. |
| Mudar a orientação | Gire dois dedos sobre a tela. |
| Mover na mesma superfície | Arraste a base dourada do astro ou o conjunto da maquete. |
| Trocar de astro | Deslize sobre o nome ou use as setas. |
| Restaurar tamanho e orientação | Toque duas vezes no nome. O ponto de apoio é mantido. |
| Escolher outra superfície | Toque na mira ou mantenha a base pressionada por pouco mais de meio segundo. Toque no **X** para cancelar. |
| Voltar à última vista individual | No sistema, toque novamente no botão de órbitas. |
| Ajustar o som ou alternar a câmera | Abra o menu de três pontos. |

## O que explorar

As **12 vistas** incluem o Sol, os oito planetas, a Lua, a maquete do Sistema Solar e uma representação de um buraco negro. As dimensões e distâncias da maquete foram adaptadas para caber no ambiente.

<div align="center">
<img src="Documentation/Capturas/sol.png" alt="Superfície do Sol" width="22%"> <img src="Documentation/Capturas/marte.png" alt="Superfície de Marte" width="22%"> <img src="Documentation/Capturas/jupiter.png" alt="Faixas atmosféricas de Júpiter" width="22%"> <img src="Documentation/Capturas/lua.png" alt="Crateras da Lua" width="22%">
</div>

Experimente girar Saturno até ver os anéis de perfil. Depois, aproxime a Lua para observar as crateras e compare a superfície com as faixas de Júpiter. Na vista do buraco negro, observe como o disco de acreção parece se curvar ao redor do centro.

## Abrir no Unity

1. Clone o repositório ou [baixe o projeto em ZIP](https://github.com/dk-77777/Sitema-Solar_AR/archive/refs/heads/main.zip) e extraia os arquivos.
2. No Unity Hub, adicione a pasta que contém `Assets`, `Packages` e `ProjectSettings`. Use **Unity 6000.6.7f1** com Android Build Support, SDK, NDK e OpenJDK.
3. Abra a cena [CosmicObservatory](Assets/Scenes/CosmicObservatory.unity) e pressione **Play** para iniciar a simulação sem câmera.

```bash
git clone https://github.com/dk-77777/Sitema-Solar_AR.git
cd Sitema-Solar_AR
```

### Compilar para Android

Com o Editor fechado, execute na raiz do projeto pelo PowerShell do Windows. Se o Unity estiver em outra pasta, defina a variável de ambiente `UNITY_EDITOR` com o caminho de `Unity.exe`.

```powershell
& .\Tools\build.ps1
```

O script executa as verificações e gera `Builds/AR_SistemaSolar.apk`. A pasta [Android](Android) guarda o APK publicado. O menu **Cosmic** também permite regenerar a cena e compilar. Salve alterações manuais em uma cópia da cena antes de regenerá-la.

### Onde encontrar o código

| Área | Arquivos |
| --- | --- |
| Detecção de superfícies e ancoragem | [ARPlacementController](Assets/Scripts/ARPlacementController.cs) · [PoseWindow](Assets/Scripts/PoseWindow.cs) · [SurfaceFit](Assets/Scripts/SurfaceFit.cs) |
| Entrada e gestos | [TouchInput](Assets/Scripts/TouchInput.cs) · [ModelGesture](Assets/Scripts/ModelGesture.cs) |
| Astros e efeitos | [Catálogo](Assets/Scripts/CosmicWorld.Catalog.cs) · [CosmicVisuals](Assets/Scripts/CosmicVisuals.cs) · [Shaders](Assets/Shaders) |
| Interface e som | [HUDController](Assets/Scripts/HUDController.cs) · [AudioDirector](Assets/Scripts/AudioDirector.cs) |
| Configuração | [Dependências](Packages/manifest.json) · [Qualidade gráfica](Assets/Scripts/QualityController.cs) · [Ferramentas](Tools) |

O projeto usa C#, URP 17.6.0, AR Foundation 6.6.2 e ARCore XR Plugin 6.6.2.

## Validação da revisão 7

O [relatório da versão](RELATORIO_VALIDACAO.md) registra **36 testes de Edit Mode** e **66 verificações de Play Mode** aprovados. A validação XR passou pelas oito regras sem erros ou avisos. A compilação Android terminou com cinco avisos e nenhum erro.

A posição da maquete em superfícies reais, a recuperação do rastreamento, a oclusão e o desempenho em sessões longas ainda precisam de validação em aparelhos físicos.

## Créditos

**Desenvolvimento** · Gustavo Henrique da Silva Barbosa Pereira e Louize Vinciaqui Garcia.

Os mapas planetários são de Solar System Scope / INOVE, sob CC BY 4.0. O projeto inclui modelos produzidos no Blender, áudio original e um efeito de interface de Kenney. Consulte os [créditos e licenças](THIRD_PARTY_NOTICES.md) e o [manifesto dos recursos](ASSET_MANIFEST.csv) para conferir as fontes, adaptações e condições de uso.

[Guia de execução](README_EXECUCAO.md) · [Direção visual](DIRECAO_VISUAL.md) · [Modelagem](Documentation/Modeling)
