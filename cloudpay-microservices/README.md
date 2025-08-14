
# CloudPay – Microservices & Messaging (~4 years level)

Dev-PC containerized microservices demonstrating boundaries and messaging.

## Services
- `payments-api` (PostgreSQL) – create payments, publish message (simulated)
- `ledger-api` (SQL Server) – consume message (simulated), store read model
- `gateway-api` – JWT validation, simple rate-limit (placeholder)

## Run (compose)
```bash
docker compose up --build
```
