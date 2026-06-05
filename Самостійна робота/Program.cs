using LibrarySystem;

var builder = WebApplication.CreateBuilder(args);

// Singleton бібліотеки — один екземпляр для всього застосунку (in-memory стан)
builder.Services.AddSingleton<Library>(_ => new Library(maxCapacity: 1000));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Library REST API", Version = "v1" });
});

// CORS — дозволяємо всі origins для демо
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Library REST API v1");
    c.RoutePrefix = "swagger";
});

app.MapControllers();

// Redirect кореня "/" до /swagger для зручності
app.MapGet("/", () => Results.Redirect("/swagger"));

// Seed — додаємо кілька книг одразу при старті
using (var scope = app.Services.CreateScope())
{
    var library = scope.ServiceProvider.GetRequiredService<Library>();
    var seedBooks = new[]
    {
        new Book("Кобзар",               "Тарас Шевченко",  1840),
        new Book("Лісова пісня",         "Леся Українка",   1911),
        new Book("Тіні забутих предків", "Коцюбинський",    1912),
        new Book("1984",                 "Джордж Орвелл",   1949),
        new Book("Майстер і Маргарита", "Михайло Булгаков", 1966),
        new Book("Дюна",                 "Френк Герберт",   1965),
    };
    foreach (var book in seedBooks)
        library.AddBook(book);
}

app.Run();
