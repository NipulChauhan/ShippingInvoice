# ShippingInvoice

## Database and Data
SQL file has been added in folder "Data/Script", it contains all the tables with relation and also sample data.

## Authentication and company access

The API uses JWT bearer authentication. Configure these values through environment variables or .NET user secrets; do not commit a signing key:

- `Jwt__Issuer`
- `Jwt__Audience`
- `Jwt__SigningKey` — at least 32 UTF-8 bytes

`POST /api/auth/login` accepts an email and password and returns a bearer token. All other API controllers require a valid token. Supply it as `Authorization: Bearer <token>`.

A token for a user with `CompanyId` is scoped to clients in that company. A user with no company receives cross-company access, including clients without a company. Invoices, purchase orders, and order items are scoped through their associated client/order. Products remain shared across companies because the schema has no company relationship for products.

The `Users.Password` column is mapped as the password hash and must be at least `nvarchar(100)`. Login verifies ASP.NET Core password hashes. For existing accounts, a successful login also supports upgrading a legacy plaintext password to a hash; migrate legacy values and remove that compatibility path once migration is complete.
