var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddCarter();

// Register validators first
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Register ValidationBehavior as open generic - MUST be before AddMediator
builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// Then register mediator
builder.Services.AddMediator();

builder.Services.AddProblemDetails();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (connectionString != null)
    builder.Services.AddDbContextFactory<ApplicationDbContext>(options => options.UseMySQL(connectionString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapCarter();

app.Run();
