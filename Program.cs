using Microsoft.EntityFrameworkCore;
using PaisaPal.Components;
using PaisaPal.Data;
using PaisaPal.Models;
using PaisaPal.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IBudgetService, BudgetService>();
builder.Services.AddScoped<ISavingsService, SavingsService>();
builder.Services.AddScoped<IReportService, ReportService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Minimal API endpoints for backend demonstration.
app.MapGet("/api/transactions", async (IDbContextFactory<ApplicationDbContext> factory) =>
{
    await using var db = await factory.CreateDbContextAsync();
    return Results.Ok(await db.Transactions.OrderByDescending(t => t.Date).ToListAsync());
});

app.MapPost("/api/transactions", async (Transaction transaction, IDbContextFactory<ApplicationDbContext> factory) =>
{
    if (string.IsNullOrWhiteSpace(transaction.Title) || transaction.Amount <= 0 ||
        (transaction.Type != "Income" && transaction.Type != "Expense"))
        return Results.BadRequest("Enter a title, a positive amount, and a valid transaction type.");

    await using var db = await factory.CreateDbContextAsync();
    db.Transactions.Add(transaction);
    await db.SaveChangesAsync();
    return Results.Created($"/api/transactions/{transaction.Id}", transaction);
});

app.MapDelete("/api/transactions/{id:int}", async (int id, IDbContextFactory<ApplicationDbContext> factory) =>
{
    await using var db = await factory.CreateDbContextAsync();
    var transaction = await db.Transactions.FindAsync(id);
    if (transaction is null) return Results.NotFound();
    db.Transactions.Remove(transaction);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapGet("/api/reports/summary", async (IDbContextFactory<ApplicationDbContext> factory) =>
{
    await using var db = await factory.CreateDbContextAsync();
    var today = DateTime.Today;
    var start = new DateTime(today.Year, today.Month, 1);
    var end = start.AddMonths(1);
    var rows = await db.Transactions.Where(t => t.Date >= start && t.Date < end).ToListAsync();
    return Results.Ok(new
    {
        Month = start.ToString("MMMM yyyy"),
        TotalIncome = rows.Where(t => t.Type == "Income").Sum(t => t.Amount),
        TotalExpenses = rows.Where(t => t.Type == "Expense").Sum(t => t.Amount),
        TransactionCount = rows.Count
    });
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
