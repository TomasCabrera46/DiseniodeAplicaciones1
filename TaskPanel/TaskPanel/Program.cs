using BusinessLogic;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using TaskPanel.Data;
using Domain;
using Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

builder.Services.AddScoped<IRepository<User, string>, UserRepositoryMemory>();
builder.Services.AddScoped<IRepository<Team, string>, TeamsRepositoryMemory>();
builder.Services.AddScoped<IRepository<Panel, string>, PanelRepositoryMemory>();
builder.Services.AddScoped<IRepository<PanelTask, string>, PanelTasksRepositoryMemory>();

builder.Services.AddScoped<SessionBusinessLogic>();
builder.Services.AddScoped<UsersBusinessLogic>();
builder.Services.AddScoped<TeamsBusinessLogic>();
builder.Services.AddScoped<PanelBusinessLogic>();
builder.Services.AddScoped<PanelTasksBusinessLogic>();
/*
builder.Services.AddSingleton<TeamsBusinessLogic>();
*/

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