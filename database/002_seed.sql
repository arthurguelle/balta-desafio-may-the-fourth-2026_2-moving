-- Seed de itens e embeddings para validação local de busca semântica.

INSERT INTO items (id, name, description, box_number, created_at)
VALUES
    ('11111111-1111-1111-1111-111111111111', 'Carregador do notebook', 'USB-C cinza 65W', 7, NOW()),
    ('22222222-2222-2222-2222-222222222222', 'Mouse sem fio', 'Mouse preto com dongle USB', 3, NOW()),
    ('33333333-3333-3333-3333-333333333333', 'Headset gamer', 'Fone over-ear com microfone removivel', 12, NOW())
ON CONFLICT (id) DO UPDATE
SET
    name = EXCLUDED.name,
    description = EXCLUDED.description,
    box_number = EXCLUDED.box_number,
    created_at = EXCLUDED.created_at;

INSERT INTO item_embeddings (item_id, embedding)
VALUES
    (
        '11111111-1111-1111-1111-111111111111',
        (
            SELECT array_agg(
                CASE
                    WHEN idx = 1 THEN 1.00
                    WHEN idx = 2 THEN 0.92
                    WHEN idx = 3 THEN 0.80
                    ELSE 0.00
                END
                ORDER BY idx
            )
            FROM generate_series(1, 384) AS g(idx)
        )
    ),
    (
        '22222222-2222-2222-2222-222222222222',
        (
            SELECT array_agg(
                CASE
                    WHEN idx = 1 THEN 0.20
                    WHEN idx = 2 THEN 0.75
                    WHEN idx = 3 THEN 0.10
                    ELSE 0.00
                END
                ORDER BY idx
            )
            FROM generate_series(1, 384) AS g(idx)
        )
    ),
    (
        '33333333-3333-3333-3333-333333333333',
        (
            SELECT array_agg(
                CASE
                    WHEN idx = 1 THEN 0.05
                    WHEN idx = 2 THEN 0.15
                    WHEN idx = 3 THEN 0.90
                    ELSE 0.00
                END
                ORDER BY idx
            )
            FROM generate_series(1, 384) AS g(idx)
        )
    )
ON CONFLICT (item_id) DO UPDATE
SET embedding = EXCLUDED.embedding;