# Figma Prototype Brief - Moving Mission Deck

## Objetivo do prototipo
Validar o fluxo antes da implementacao Blazor:
1. Cadastrar item com caixa numerada.
2. Perguntar em linguagem natural onde esta o item.
3. Destacar visualmente a caixa encontrada na prateleira.

## Estrutura de paginas no Figma
1. Frame 1 - Dashboard Desktop (1440x1024)
- Hero com titulo e subtitulo
- Painel esquerdo: formulario de cadastro
- Painel direito: consulta natural
- Prateleira com 24 caixas numeradas (grid 6x4)
- Lista de ultimos itens

2. Frame 2 - Estado de sucesso da consulta (1440x1024)
- Mesmo layout do Frame 1
- Caixa correta com glow e leve escala
- Mensagem: "O item X esta na caixa N"

3. Frame 3 - Estado sem confianca (1440x1024)
- Mensagem orientando a detalhar melhor
- Nenhuma caixa destacada

4. Frame 4 - Mobile (390x844)
- Hero compacto
- Cards em coluna
- Prateleira em grid 3 colunas
- Lista de itens em coluna

## Componentes (component set)
1. BoxCard
- Variants: default, highlighted
- Props: boxNumber, label, colorHex

2. ActionButton
- Variants: primary, ghost

3. InputField
- Variants: default, focus

4. StatusMessage
- Variants: success, warning

## Microanimacoes sugeridas (Smart Animate)
1. Highlight da caixa
- Escala: 1.00 -> 1.02 -> 1.00
- Glow externo na cor da caixa
- Duracao: 500ms

2. Entrada de painel
- Opacidade: 0 -> 100
- TranslateY: 8px -> 0
- Duracao: 240ms

## Checklist de validacao no Figma
1. Fluxo de cadastro esta claro.
2. Fluxo de pergunta natural esta claro.
3. Caixa encontrada fica obvia em menos de 2s.
4. Layout mobile preserva legibilidade.
5. Cores e tipografia batem com design.md.

## Nome sugerido do arquivo Figma
Moving - Mission Deck - Prototype v1
