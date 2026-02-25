var builder = WebApplication.CreateBuilder(args);

// 1. Add services to the container (The "Setup" phase)
builder.Services.AddControllers(); 

var app = builder.Build();

// 2. Configure the HTTP request pipeline (The "Middle" phase)
app.UseHttpsRedirection();

app.UseDefaultFiles(); // 1. Look for index.html first
app.UseStaticFiles();  // 2. Then serve the files

// 3. Map the routes (The "Execution" phase)
app.MapControllers(); 

app.Run();
