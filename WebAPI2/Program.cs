var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// 加入 CORS 服務
builder.Services.AddCors(options =>
{
    //options.AddPolicy("AllowLocalhost", policy =>
    //{
    //    policy.WithOrigins("http://127.0.0.1:5500") // 前端網址
    //          .AllowAnyMethod()
    //          .AllowAnyHeader();

    //});
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 使用 CORS
//app.UseCors("AllowLocalhost");
app.UseCors("AllowAll");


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
