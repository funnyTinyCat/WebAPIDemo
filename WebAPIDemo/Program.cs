var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.MapControllers();



//app.MapGet("/shirts", () =>
//{
//    return "all of shirts";
//});

//app.MapGet("/shirts/{id}", (int id) =>
//{
//    return $"This is id: {id}";
//});

//app.MapPost("/shirts", () =>
//{
//    return "Creating a new shirt";
//});

//app.MapPut("/shirts/{id}", (int id) =>
//{
//    return $"Updating the shirt: {id}";
//});

//app.MapDelete("/shirts/{id}", (int id) =>
//{
//    return $"Deleting shirt with ID: {id}";
//});


app.Run();

