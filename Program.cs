using Microsoft.EntityFrameworkCore;
using _365InternDemoArchitectureNLayer.EF;
using _365InternDemoArchitectureNLayer.Infrastructure;
using _365InternDemoArchitectureNLayer.Interface.Repository;
using _365InternDemoArchitectureNLayer.Interface.Service;
using _365InternDemoArchitectureNLayer.Repository;
using _365InternDemoArchitectureNLayer.Service;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// 1. Đăng ký DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))); // Đổi tên connection string

// 2. AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// 3. Đăng ký Services và Repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>)); // Đăng ký generic repository
builder.Services.AddScoped<IMovieRepository, MovieRepository>(); // Đăng ký repository cụ thể
builder.Services.AddScoped<IMovieService, MovieService>(); // Đăng ký service
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ITagRepository, TagRepository>();
builder.Services.AddScoped<ITagService, TagService>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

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