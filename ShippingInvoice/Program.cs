using Microsoft.EntityFrameworkCore;
using ShippingInvoice.Data;
using ShippingInvoice.Repositories;
using ShippingInvoice.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
builder.Services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
builder.Services.AddScoped<IOrderItemService, OrderItemService>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "Shipping Invoice API v1"));
}

// Map root endpoint to show API documentation
app.MapGet("/", () => 
    Results.Content(
        """
        <html>
        <head>
            <title>Shipping Invoice API</title>
            <style>
                body { font-family: Arial, sans-serif; margin: 40px; background-color: #f5f5f5; }
                h1 { color: #333; }
                .info-box { background-color: white; padding: 20px; border-radius: 5px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }
                a { color: #0066cc; text-decoration: none; }
                a:hover { text-decoration: underline; }
                .endpoint { background-color: #f0f0f0; padding: 10px; margin: 10px 0; border-left: 4px solid #0066cc; }
            </style>
        </head>
        <body>
            <h1>🚀 Shipping Invoice API</h1>
            <div class="info-box">
                <h2>Welcome!</h2>
                <p>Your API is running successfully!</p>

                <h3>Available Endpoints:</h3>
                <div class="endpoint">
                    <strong>GET /weatherforecast</strong><br/>
                    Returns sample weather forecast data
                </div>

                <h3>API Documentation:</h3>
                <p><a href="/openapi/v1.json" target="_blank">📋 OpenAPI Schema (v1.json)</a></p>

                <h3>System Information:</h3>
                <p>Environment: Development<br/>
                .NET Version: 10.0<br/>
                Server: ASP.NET Core</p>
            </div>
        </body>
        </html>
        """,
        "text/html"
    )
).WithName("Root").WithOpenApi();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
