using FirstApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapPost("/hello",(UserRequest request) =>
{
   return Results.Ok(new
   {
       message = $"Hello {request.Name}"
   });   
});

app.MapPost("/arithmatic",(AdditionRequest request) =>
{
    int sum = request.A + request.B;
    int sub = request.A - request.B;
    int mul = request.A * request.B;
    int div = request.A / request.B;
    return Results.Ok(new
    {
        sum = $"Summation : {sum}",
        sub = $"Summation : {sub}",
        mul = $"Summation : {mul}",
        div = $"Summation : {div}",
    });
});

app.MapPost("/nested",(UserRequest request) =>
{
    string name = request.Name;
    int a = request.Addition.A;
    int b = request.Addition.B;
    int sum = a+b;
    int sub = a -b;
    int mul = a*b;
    if (b == 0)
    {
        return Results.BadRequest("Can't Division by Zero");
    }
    int div = a/b;
    
    return Results.Ok(new
    {
       name= $"Name {name}",
       arith = new {sum,sub,mul,div},
    });
    
});



app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
