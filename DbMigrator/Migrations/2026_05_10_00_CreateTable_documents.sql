CREATE TABLE documents
(
    id UUID PRIMARY KEY,
    file_name TEXT NOT NULL,


    status TEXT NOT NULL,

    extracted_text TEXT,

    created_at TIMESTAMP NOT NULL,
    processed_at TIMESTAMP NULL,

    error_message TEXT NULL
);
      

