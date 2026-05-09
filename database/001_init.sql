CREATE TABLE IF NOT EXISTS boxes (
    number INTEGER PRIMARY KEY,
    label TEXT NOT NULL,
    color_hex TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS items (
    id UUID PRIMARY KEY,
    name TEXT NOT NULL,
    description TEXT NOT NULL,
    box_number INTEGER NOT NULL REFERENCES boxes(number),
    created_at TIMESTAMPTZ NOT NULL
);

CREATE TABLE IF NOT EXISTS item_embeddings (
    item_id UUID PRIMARY KEY REFERENCES items(id) ON DELETE CASCADE,
    embedding DOUBLE PRECISION[] NOT NULL
);

INSERT INTO boxes(number, label, color_hex)
SELECT v.number, CONCAT('Caixa ', v.number),
       CASE
           WHEN v.number % 3 = 0 THEN '#84DD15'
           WHEN v.number % 3 = 1 THEN '#B0C9EA'
           ELSE '#DAC49C'
       END
FROM generate_series(1, 24) AS v(number)
ON CONFLICT (number) DO NOTHING;
