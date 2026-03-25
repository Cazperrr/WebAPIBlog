using Microsoft.EntityFrameworkCore;
using WebAPIBlog.Core.Services;
using WebAPIBlog.Core.Services.Interfaces;
using WebAPIBlog.Data;
using WebAPIBlog.Data.Interfaces;
using WebAPIBlog.Data.Repos;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IBlogPostRepo, BlogPostRepo>();
builder.Services.AddScoped<IUserRepo, UserRepo>();
builder.Services.AddScoped<IBlogCommentRepo, BlogCommentRepo>();
builder.Services.AddScoped<ICategoryRepo, CategoryRepo>();

builder.Services.AddScoped<IBlogCommentService, BlogCommentService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IBlogPostService, BlogPostService>();
builder.Services.AddScoped<IUserService, UserService>();

var connString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<BlogDb>(options =>
    options.UseSqlServer(connString));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseRouting();
app.UseEndpoints(endpoints => endpoints.MapControllers());

app.Run();








//Lägg till ASync på allt?
//Kolla på JWT?