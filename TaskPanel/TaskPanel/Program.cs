using BusinessLogic;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using TaskPanel.Data;
using Domain;
using Microsoft.EntityFrameworkCore;
using Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddDbContextFactory<SqlContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        providerOptions => providerOptions.EnableRetryOnFailure())
    );

builder.Services.AddSingleton<IRepository<User, string>, UserRepositoryMemory>();
builder.Services.AddSingleton<IRepository<Bin, string>, BinRepositoryMemory>();
builder.Services.AddSingleton<IRepository<Team, string>, TeamsRepositoryMemory>();
builder.Services.AddSingleton<IRepository<Panel, string>, PanelRepositoryMemory>();
builder.Services.AddSingleton<IRepository<PanelTask, string>, PanelTasksRepositoryMemory>();
builder.Services.AddSingleton<IRepository<Comment, string>, CommentRepositoryMemory>();
    
builder.Services.AddSingleton<SessionBusinessLogic>();
builder.Services.AddSingleton<BinBusinessLogic>();
builder.Services.AddSingleton<UsersBusinessLogic>();
builder.Services.AddSingleton<TeamsBusinessLogic>();
builder.Services.AddSingleton<PanelBusinessLogic>();
builder.Services.AddSingleton<PanelTasksBusinessLogic>();
builder.Services.AddSingleton<CommentBusinessLogic>();
builder.Services.AddSingleton<ImportBusinessLogic>();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Debug);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();