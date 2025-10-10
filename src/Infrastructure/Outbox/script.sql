CREATE TABLE outbox_messages (
    id UUID PRIMARY KEY,
    occurred_on_utc TIMESTAMP WITH TIME ZONE NOT NULL,
    type VARCHAR(255) NOT NULL,
    content JSONB NOT NULL,
    processed_on_utc TIMESTAMP WITH TIME ZONE NULL,
    error TEXT NULL
);

-- We can consider adding this index since we will be querying for unprocessed messages often
-- and it will contain the rows in the correct sort order for our query.
CREATE INDEX IF NOT EXISTS idx_outbox_messages_unprocessed
ON outbox_messages (occurred_on_utc, processed_on_utc)
INCLUDE (id, type, content)
WHERE processed_on_utc IS NULL;