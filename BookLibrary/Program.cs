using BookLibrary.Features.Books;
using BookLibrary.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDbContext<BookManagementContext>(options =>
        options.UseSqlite("Data Source=booklibrary.db"));
builder.Services.AddScoped<CreateBookHandler>();
builder.Services.AddScoped<GetAllBooksHandler>();
builder.Services.AddScoped<DeleteBookHandler>();
builder.Services.AddScoped<GetBookByIdHandler>();
builder.Services.AddScoped<UpdateBookHandler>();

var app = builder.Build();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BookManagementContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapPost("/books", async (CreateBookCommand req, CreateBookHandler handler) =>
    await handler.Handle(req));
app.MapGet("/books", async (int? page, int? pageSize, GetAllBooksHandler handler) =>
    await handler.Handle(new GetAllBooksQuery(page ?? 0, pageSize ?? 0)));
app.MapDelete("/books/{id:guid}", async (Guid id, DeleteBookHandler handler) =>
{
    await handler.Handle(new DeleteBookCommand(id));
});
app.MapGet("/books/{id:guid}", async (Guid id, GetBookByIdHandler handler) =>
{
    await handler.Handle(new GetBookByIdQuery(id));
});

app.MapPut("/books/{id:guid}", async (Guid id, UpdateBookCommand req, UpdateBookHandler handler) =>
{
    await handler.Handle(req);
});


app.Run();

