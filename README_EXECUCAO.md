# Órbita 5.0 • revisão 7

Aplicativo Android de astronomia em realidade aumentada. O ícone tem um planeta dourado em fundo azul. A instalação usa o pacote com.cosmicobservatory.sistemasolar e o código de versão 7.

## Usar no celular

Instale [AR_SistemaSolar.apk](Builds/AR_SistemaSolar.apk) em um Android ARM64 compatível com ARCore. Autorize a câmera. Aponte para uma mesa bem iluminada e mova o celular devagar.

1. A Terra é a seleção inicial. Escolha outro astro pelas setas ou deslize sobre o nome.
2. Mire o centro da área livre. O círculo indica o diâmetro previsto. Toque quando aparecer “Toque para fixar”.
3. Deslize sobre o globo para girá-lo em qualquer direção. Arraste pela base dourada para mover sobre a mesa. Na maquete, arraste o conjunto ou toque em um planeta. Abra, feche ou gire dois dedos para mudar o tamanho e a orientação. Toque duas vezes no nome para restaurar tamanho e orientação no mesmo local.
4. Use a mira ou segure a base por pouco mais de meio segundo para escolher outra superfície. O X cancela e recupera a posição anterior.
5. O botão de órbitas à esquerda alterna entre o sistema e a última vista individual. No sistema, toque em um planeta para vê-lo de perto.
6. Os três pontos abrem o som, a opção sem câmera e os créditos. A imagem de estrelas aparece apenas na visualização sem câmera. Os controles se recolhem após inatividade. Toque na tela para vê-los novamente.

## Projeto

Abra esta pasta no Unity 6000.6.7f1 com Android Build Support, SDK, NDK e OpenJDK. Use a cena [CosmicObservatory](Assets/Scenes/CosmicObservatory.unity). No editor, Play inicia a simulação sem câmera. O menu Cosmic regenera a cena e compila o APK. Salve mudanças manuais em outra cena antes de regenerar.

Em PowerShell, execute `& .\Tools\build.ps1` com o editor fechado. O script roda os testes e compila o APK. Use `& .\Tools\verify_apks.ps1` para conferir pacote, assinatura e bibliotecas. A ferramenta de gravação é Cosmic.Editor.DemoRecording.Run em batch mode. Depois de gerar a gravação, execute Tools/package_release.py para montar o ZIP.

Consulte o [prompt mestre](PROMPT_MASTER_ORBITA_5.0.md), [validação](RELATORIO_VALIDACAO.md), [direção visual](DIRECAO_VISUAL.md) e [créditos](THIRD_PARTY_NOTICES.md).
