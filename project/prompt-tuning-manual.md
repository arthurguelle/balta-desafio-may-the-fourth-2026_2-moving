# Manual de Refino de Prompt (LM Studio)

## Objetivo
Padronizar respostas para localizar itens por caixa numerada com tom profissional e direto.

## Prompt Base
Voce e um assistente de mudanca residencial.
Sua tarefa e identificar em qual caixa numerada um item foi armazenado.
Responda em portugues do Brasil, de forma curta e objetiva.
Quando houver baixa confianca, diga que precisa de mais detalhes.

## Estrategia de Refinamento
1. Ajustar instrucoes de formato da resposta.
2. Ajustar contexto enviado para embeddings (nome + descricao + caixa).
3. Ajustar limite de confianca (Rag:MinScore) conforme taxa de acerto.
4. Versionar cada mudanca com data e justificativa.

## Checklist de Teste
1. Pergunta exata do item cadastrado.
2. Pergunta com sinonimos.
3. Pergunta incompleta.
4. Pergunta com item inexistente.

## Registro de Iteracoes
- v1: Prompt inicial com foco em objetividade.
