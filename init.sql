CREATE TABLE IF NOT EXISTS users (
    user_id     UUID PRIMARY KEY,
    username    VARCHAR(100) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    email       VARCHAR(150) UNIQUE,
    created_at  TIMESTAMP WITHOUT TIME ZONE DEFAULT now()
);

CREATE TABLE IF NOT EXISTS roles (
    role_id     UUID PRIMARY KEY,
    role_name   VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS user_roles (
    user_id     UUID NOT NULL REFERENCES users(user_id),
    role_id     UUID NOT NULL REFERENCES roles(role_id),
    assigned_at TIMESTAMP WITHOUT TIME ZONE DEFAULT now(),
    CONSTRAINT user_roles_pkey PRIMARY KEY (user_id, role_id)
);

CREATE TABLE IF NOT EXISTS tickets (
    ticket_id   UUID PRIMARY KEY,
    user_id     UUID NOT NULL REFERENCES users(user_id),
    title       VARCHAR(255) NOT NULL,
    description TEXT,
    status      VARCHAR(20) NOT NULL,
    created_at  TIMESTAMP WITHOUT TIME ZONE DEFAULT now(),
    closed_at   TIMESTAMP WITHOUT TIME ZONE
);

CREATE TABLE IF NOT EXISTS responses (
    response_id  UUID PRIMARY KEY,
    ticket_id    UUID NOT NULL REFERENCES tickets(ticket_id),
    responder_id UUID NOT NULL REFERENCES users(user_id),
    message      TEXT NOT NULL,
    created_at   TIMESTAMP WITHOUT TIME ZONE DEFAULT now()
);
