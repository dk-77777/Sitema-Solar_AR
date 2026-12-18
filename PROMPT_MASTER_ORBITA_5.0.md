# Prompt mestre • Órbita 5.0 • revisão 7

Atue como desenvolvedor Unity especializado em AR Foundation, ARCore, interação multitoque e direção de arte para Android. Trabalhe no projeto local Sitema-Solar_AR, usando a versão 4.0 como referência, e entregue a versão 5.0 executável. Preserve a cópia anterior. A finalidade é observar e manipular astros em uma mesa ou no chão. Priorize o rastreamento, a manipulação e o acabamento visual, nessa ordem.

## Resultado esperado

Abra diretamente a experiência de câmera em retrato com a Terra selecionada. Ofereça Sistema Solar, Sol, oito planetas, Lua e buraco negro. Mantenha a opção sem câmera e os créditos em português. Preserve o símbolo dourado e o seletor compacto. Exclua quizzes, aulas, textos explicativos sobre os astros, geometria de demonstração, painel de velocidade e comandos permanentes adicionais.

## 1. Rastreamento e colocação

- Use raios dentro do polígono de planos horizontais voltados para cima. Rejeite planos subsumidos, distâncias inválidas e dados sem rastreamento. Mantenha o indicador visível durante a estabilização.
- Meça a dispersão das posições brutas em uma janela temporal, a velocidade e a variação de altura. Reinicie a avaliação se a referência mudar. Uma mira que se desloca a 30 cm/s não deve permitir confirmação. Uma superfície estável precisa liberar o toque sem demora perceptível.
- Projete uma mira de contraste duplo com o diâmetro efetivo e uma prévia translúcida do volume. Diferencie falta de área, movimento e perda de rastreamento. No início do toque, guarde o candidato. Ao soltar, revalide plano, posição e folga antes de criar a âncora. Aplique o mesmo critério no botão de confirmação.
- Compartilhe uma âncora entre todos os corpos da maquete. Ao mudar de lugar mantenha o estado anterior até a confirmação da nova âncora. Permita cancelar sem perder posição, escala ou orientação. Descarte operações assíncronas antigas e âncoras sem uso.
- Use a largura real visível pela câmera e a folga do local em cada colocação. Dimensões iniciais de referência em área livre de 38 cm para globos, 53 cm para Saturno e disco, 72 cm para o conjunto. A ordem de seleção não deve alterar esses limites. Se faltar espaço, reduza de forma previsível e mostre a dimensão antes de confirmar.
- Nas bordas, limite a área de apoio com o mesmo cálculo para mira, arraste, pinça e troca de modelo. Permita deslizar pela borda. Recupere planos equivalentes na mesma altura. Se perder a referência, preserve o estado, oriente o usuário e só reapresente a cena quando houver leituras coerentes. Evite saltos em correções abruptas. Trate suspensão e retomada.

## 2. Manipulação direta

- Um dedo sobre o globo gira livremente em dois eixos, incluindo os polos. Pausar a rotação automática durante o gesto e retomá-la suavemente. Proteger a mesa ao inclinar os anéis. Mover pela base, com indicação discreta da área sensível. Manter a maquete horizontal. Um toque breve em um planeta da maquete abre o detalhe. Dar feedback visual antes da seleção.
- Durante o arraste, recalcular o raio com a câmera atual e manter o deslocamento de contato. Evitar capturar movimentos fora da área interativa. Preservar o último ponto válido nas bordas.
- Na pinça, considerar o ponto médio dos dedos e compensar o deslocamento aparente com limites seguros sobre a mesa. Diferenciar intenção de zoom e torção com tolerância contínua. Permitir gestos combinados intencionais. Soltar um dedo não inicia outro gesto. Impedir que o toque na interface manipule a cena.
- Duplo toque no nome restaura escala e orientação mantendo o local. Toque longo na base abre a troca de lugar com indicador de progresso. Preservar a mira como alternativa acessível. Reduzir instruções repetidas e esconder controles ociosos, com retorno imediato e previsível.

## 3. Visual, integração e fluidez

- Fixar a luz principal do astro individual no espaço. Estimar brilho e cor do ambiente pela câmera com suavização, limites e aparência neutra de reserva. Manter o Sol como fonte da maquete. Sombras de contato devem acompanhar tamanho e altura. Usar profundidade de ambiente e oclusão onde suportadas, mantendo compatibilidade nos demais aparelhos.
- Refinar plasma e proeminências solares, relevo de Mercúrio, Lua e Marte, camadas de Vênus, atmosfera, nuvens e oceanos da Terra, faixas e tempestades dos gigantes gasosos, divisões e sombra dos anéis de Saturno, variações discretas em Urano e Netuno e assimetria luminosa e lente do buraco negro. Conservar a autoria dos mapas e distinguir estilização de dados científicos.
- Fazer transições breves sem perder a referência da superfície. Carregar primeiro o corpo solicitado, adiar objetos e efeitos de outras vistas, reutilizar malhas e materiais. Adaptar qualidade ao tempo de quadro e ao calor. Evitar alocações e gravações contínuas desnecessárias.

## 4. Verificação e entrega

Use Unity 6000.6.7f1, cena CosmicObservatory, URP, AR Foundation e ARCore locais. Mantenha o pacote com.cosmicobservatory.sistemasolar, Android ARM64, IL2CPP, API mínima 26, versão 5.0 e código 7. Atualize o gerador da cena e as ferramentas de verificação e empacotamento.

Execute testes de lógica e Play Mode com entradas sintéticas. Inclua mira parada e em movimento, troca de plano, bordas, retorno após salto, tamanho independente, rotação nos dois eixos, pinça, giro combinado, soltura de dedo, cancelamento e troca de superfície. Revise as 12 vistas, tela compacta, mira e opções. Corrija falhas antes de gerar o APK. Confira assinatura, identificador, versão, permissões, bibliotecas e integridade do pacote. Entregue o prompt, APK assinado para teste, projeto ZIP, capturas, vídeo e relatório com limitações.

No aparelho, medir deriva em 60 segundos e após cinco voltas ao redor de uma marca, tempo de recuperação, estabilidade em mesa clara, lisa ou texturizada, bordas, duas alturas, mudanças de luz, oclusão, pausa e aquecimento. Metas iniciais de retorno a até 2 cm da marca em quatro de cinco voltas e nove de dez gestos puros com desvio de giro abaixo de 3° ou de escala abaixo de 5%. Registrar resultados reais separadamente dos testes simulados. Se não houver celular disponível, deixar o APK pronto e marcar esses ensaios como pendentes.
