This document describes the planned REST API contract for future implementation; it is not a description of currently available endpoints.

> **Status: Planned.** The API host currently has no inventory controllers or endpoints.

# REST API (planned)

## Planned endpoints

| Method | Endpoint | Purpose |
| --- | --- | --- |
| GET, POST | `/api/products` | List products with search, category filter, and paging; create a product. |
| GET, PUT, DELETE | `/api/products/{id}` | Read, update, or archive a product; return 409 if it has stock on hand. |
| GET, POST | `/api/categories`, `/api/suppliers` | List or create categories and suppliers. |
| PUT, DELETE | `/api/categories/{id}`, `/api/suppliers/{id}` | Update or archive a category or supplier. |
| GET, POST | `/api/batches` | List batches with product/status/days filters, or receive stock. |
| GET, PUT | `/api/batches/{id}` | Read or correct a batch. |
| GET, POST | `/api/batches/{id}/movements` | Read movement history or record a movement. |
| GET | `/api/dashboard` | Return summary counts and Rand totals. |
| GET | `/api/reports/expiry` | Return the expiry report. |
| GET | `/api/reports/loss` | Return at-risk, expired-in-stock, and written-off values. |
| GET | `/api/exports/stock`, `/api/exports/expiry`, `/api/exports/loss` | Download CSV reports. |

## Conventions

- Use plural resource names.
- Successful creation returns `201 Created` with a `Location` header.
- Use `400` for validation errors, `404` for missing resources, and `409` for business-rule conflicts.
- Return errors using Problem Details.
- Page list endpoints.
- Controllers accept and return DTOs; do not expose EF entities.

## Example requests and responses

The examples below are proposed contract examples, not live API behavior.

Create a product:

```http
POST /api/products
Content-Type: application/json

{
  "name": "Long-life milk",
  "categoryId": 2
}
```

Planned response:

```http
HTTP/1.1 201 Created
Location: /api/products/42
Content-Type: application/json

{
  "id": 42,
  "name": "Long-life milk",
  "categoryId": 2,
  "isArchived": false
}
```

Record a sale against a batch:

```http
POST /api/batches/18/movements
Content-Type: application/json

{
  "movementType": "Sale",
  "quantityChange": -2,
  "note": null
}
```

Planned response:

```http
HTTP/1.1 201 Created
Location: /api/batches/18/movements/107
Content-Type: application/json

{
  "id": 107,
  "batchId": 18,
  "movementType": "Sale",
  "quantityChange": -2,
  "occurredAtUtc": "2026-11-26T12:00:00Z",
  "note": null
}
```

An invalid or conflicting request would return the corresponding planned Problem Details response and status code.
