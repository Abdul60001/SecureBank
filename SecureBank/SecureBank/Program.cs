using System.Security.Principal;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
if (args.Contains("--seed"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<BankDbContext>();

    // Ensure DB is created/migrated (optional if you run migrations first)
    db.Database.EnsureCreated();

    // Only seed if empty (idempotent)
    if (!db.Accounts.Any())
    {
        var a1 = new Account { Id = Guid.NewGuid(), AccountNumber = "1001", OwnerName = "Alice" };
        var a2 = new Account { Id = Guid.NewGuid(), AccountNumber = "1002", OwnerName = "Bob" };
        a1.Deposit(1000m, "Initial");
        a2.Deposit(500m, "Initial");
        db.Accounts.AddRange(a1, a2);
        db.SaveChanges();
    }

    Console.WriteLine("Seeding complete.");
    return; // exit so the web server doesn’t start
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
