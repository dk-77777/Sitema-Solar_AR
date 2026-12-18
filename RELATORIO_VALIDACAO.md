# Validação de Órbita 5.0 • revisão 7

15 de dezembro de 2026 • Unity 6000.6.7f1 • Windows • destino Android ARM64

## Ensaios automatizados

| Etapa | Resultado | Evidência |
|---|---|---|
| Edit Mode | 36 testes de lógica passaram | NUnit (arquivo local `Builds/editmode-final.xml`) |
| Play Mode | 66 verificações passaram, sem erros registrados na execução final | Resultados (arquivo local `Builds/runtime-review.txt`) |
| XR para Android | 8 regras registradas, zero erros e zero avisos na validação XR | Validação (arquivo local `Builds/ProjectValidation.txt`) |
| Recursos | 31 arquivos do manifesto conferidos por SHA-256, imagens decodificadas e picos dos WAVs conferidos | Verificação (arquivo local `Builds/asset-check.txt`) |
| Visual | 12 vistas, segunda captura da Terra, formato compacto, mira e opções | [16 capturas](Documentation/Capturas) |

A suíte de estabilidade usa sequências de pontos em metros. A mira recusou o deslocamento simulado de 30 cm/s a 15, 30, 60 e 120 quadros por segundo. Aceitou o ruído de 1 mm do cenário sintético e exigiu nova amostragem após interrupção. A região de apoio foi testada com as duas ordens de vértices do polígono, um ponto externo e uma área insuficiente.

O teste de escala reproduz uma largura visível de 1 m com 60 cm livres até a borda e verifica as dimensões de referência. Os testes de gestos cobrem ruído, troca de dedos, passagem por 180°, pinça com pequeno desvio angular, giro com pequena variação de distância e reação ao limite de escala.

O Play Mode exercita a abertura com a Terra, a criação dos demais corpos sob demanda, o ciclo das 12 vistas, navegação, cancelamento e confirmação em plano simulado. Um touchscreen virtual injeta pinça, torção, liberação de um dedo, deslocamento, toque longo e rotação do globo. O teste do duplo toque invoca o botão do nome duas vezes e verifica posição, tamanho e orientação. A revisão também confirma que a prévia some ao cancelar.

A visualização utiliza uma câmera virtual com fundo de estrelas. As mensagens do editor sobre subsistemas XR de entrada, raycast e âncora ausentes são esperadas nesse ambiente. O perfil de memória (arquivo local `Builds/profile-editor.txt`) inclui o editor. O vídeo (arquivo local `Builds/Demonstracao-Unity.mp4`) mostra as vistas renderizadas pelo Unity sem áudio.

## Ensaio físico pendente

Use o mesmo APK de teste em dois aparelhos compatíveis com ARCore, preferencialmente com diferentes capacidades gráficas. Registre modelo, versão do Android, iluminação, material da mesa, disponibilidade de profundidade e duração.

| Ação | Observar |
|---|---|
| Iniciar, negar e depois conceder a câmera | Orientação para permissão, opção sem câmera e retorno à RA |
| Visar uma parede, uma mesa e o piso | Recusa de planos inadequados, tempo até a mira ficar verde e compatibilidade entre prévia e tamanho real |
| Apoiar o celular por 60 s diante de uma marca | Deslocamento do ponto de apoio com a cena parada |
| Dar cinco voltas pela mesa e voltar ao enquadramento inicial | Meta inicial de até 2 cm de erro em quatro de cinco retornos |
| Cobrir a câmera por dois segundos, pausar e retomar | Tempo de recuperação da sessão e da âncora, eventuais saltos |
| Mover para as bordas e entre mesas de alturas diferentes | Área de apoio, estabilidade do arraste e recuperação do local ao cancelar |
| Repetir dez pinças e dez giros isolados | Meta inicial de nove acertos em dez, com menos de 3° de giro acidental ou 5% de mudança de escala |
| Girar pelos polos, segurar a marca e tocar duas vezes no nome | Precisão da interação e restauração no lugar |
| Passar a mão diante do planeta e alterar a luz da sala | Oclusão quando houver profundidade, transição de luz e comportamento no perfil econômico |
| Manter o aplicativo aberto por 15 minutos | Fluidez, aquecimento, som, vibração e consumo de memória |

As metas físicas são critérios propostos. A precisão do ARCore, a posição real da mesa, o tempo de aquisição, a resposta da câmera, a oclusão e o desempenho dependem de validação no dispositivo.

## Pacote de teste

Consulte o resumo da compilação (arquivo local `Builds/build-summary.txt`), a inspeção do APK (arquivo local `Builds/APK-verification.json`), a assinatura (arquivo local `Builds/AR_SistemaSolar.apk.signature.txt`) e o [hash](Android/SHA256SUMS). O pacote usa assinatura de teste local. A chave privada fica fora do ZIP.

A revisão 7 revalida o ponto no momento de soltar o dedo. O filtro rejeita coordenadas inválidas, amostras repetidas e movimentos contínuos de 8 cm/s no teste adicional a 60 quadros por segundo. A recuperação também considera rotação da âncora. A pinça usa compensação lateral quando a projeção sobre a mesa fica quase horizontal. A textura Ultra é solicitada de forma assíncrona para o corpo em foco quando o perfil e o mapa permitem.

A sombra é uma aproximação em tempo real. O relevo usa a luminância dos mapas como referência artística. A profundidade depende do aparelho e do perfil de qualidade. A resposta da câmera e da iluminação ambiente deve ser avaliada na sessão física.

O build Android terminou com zero erros e cinco avisos. O log inclui compilação de métodos grandes do TextMeshPro, cache de exemplos e um recurso de teste do ARCore. O APK 5.0 código 7 usa o mesmo pacote e certificado de teste da revisão 6. O ADB não detectou telefone conectado.
