using Microsoft.EntityFrameworkCore;
using WatchListApi.Models;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Key Vault
var keyVaultUrl = builder.Configuration.GetSection("KeyVault:Vault").Value;

if (string.IsNullOrEmpty(keyVaultUrl))
{
    throw new InvalidOperationException("Key Vault URL is not configured.");
}

var clientId = builder.Configuration.GetSection("KeyVault:ClientId").Value;
var clientSecret = builder.Configuration.GetSection("KeyVault:ClientSecret").Value;
var tenantId = builder.Configuration.GetSection("KeyVault:TenantId").Value;

var clientSecretCredential = new ClientSecretCredential(
    tenantId,
    clientId,
    clientSecret
);

var secretClient = new SecretClient(new Uri(keyVaultUrl), clientSecretCredential);
var connectionString = secretClient.GetSecret("watchlistdb-connectionstring").Value.Value;

// Configure Entity Framework Core with SQL Server
builder.Services.AddDbContext<WatchListContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();