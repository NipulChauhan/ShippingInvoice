# ShippingInvoice

## Database and Data
SQL file has been added in folder "Data/Script", it contains all the tables with relation and also sample data.

## Authentication and company access

The API uses JWT bearer authentication. Configure these values through environment variables or .NET user secrets; do not commit a signing key:

- `Jwt__Issuer`
- `Jwt__Audience`
- `Jwt__SigningKey` — at least 32 UTF-8 bytes

`POST /api/auth/login` accepts an email and password and returns a bearer token. All other API controllers require a valid token. Supply it as `Authorization: Bearer <token>`.

A token for a user with `CompanyId` is scoped to clients in that company. A user with no company receives cross-company access, including clients without a company. Invoices, purchase orders, and order items are scoped through their associated client/order. Products remain shared across companies because the schema has no company relationship for products. You can use "tonikross@rmfc.com" with password 'Admin@123'

There are 2 company and each has its own individual Admin user in Users table. You can use 'robertocarlos@rmfc.com' & 'kevinbruyne@mcfc.com' with Password 'Admin@123'. Hashing has been added recently as it widely used.

Feel free to suggest or any improvement. Happy to shape it more 
Thank you 


