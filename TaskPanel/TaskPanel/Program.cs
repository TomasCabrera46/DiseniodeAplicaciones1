using BusinessLogic;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using TaskPanel.Data;
using Domain;
using Dtos;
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

builder.Services.AddScoped<IRepository<User, string>, UserRepositoryMemory>();
builder.Services.AddScoped<IRepository<Bin, string>, BinRepositoryMemory>();
builder.Services.AddScoped<IRepository<Team, string>, TeamsRepositoryMemory>();
builder.Services.AddScoped<IRepository<Panel, string>, PanelRepositoryMemory>();
builder.Services.AddScoped<IRepository<PanelTask, string>, PanelTasksRepositoryMemory>();
builder.Services.AddScoped<IRepository<Comment, string>, CommentRepositoryMemory>();
builder.Services.AddScoped<IRepository<Notification, string>, NotificationRepositoryMemory>();
builder.Services.AddScoped<IRepository<Epic, int>, EpicRepositoryMemory>();
builder.Services.AddSingleton<SessionRepository>();
    
builder.Services.AddScoped<SessionBusinessLogic>();
builder.Services.AddScoped<BinBusinessLogic>();
builder.Services.AddScoped<UsersBusinessLogic>();
builder.Services.AddScoped<TeamsBusinessLogic>();
builder.Services.AddScoped<PanelBusinessLogic>();
builder.Services.AddScoped<PanelTasksBusinessLogic>();
builder.Services.AddScoped<CommentBusinessLogic>();
builder.Services.AddScoped<ImportBusinessLogic>();
builder.Services.AddScoped<EpicBusinessLogic>();
builder.Services.AddScoped<NotificationBusinessLogic>();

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

/*using (var scope = app.Services.CreateScope())
{
    /*var sessionlogic = scope.ServiceProvider.GetRequiredService<SessionBusinessLogic>();
    UserDto dto = new UserDto();
    dto.Email = "prueba@gmail.com";
    dto.Password = "aaaaSSSS2222----";
    sessionlogic.Login(dto);#1#
    var sessionlogic = scope.ServiceProvider.GetRequiredService<SessionRepository>();
    //_sessionRepository.LoggedUser = _usersRepository.GetList().FirstOrDefault();
    var user = scope.ServiceProvider.GetRequiredService<IRepository<User, string>>().GetList().FirstOrDefault();
    sessionlogic.LoggedUser = user;

    
    
}*/

using (var scope = app.Services.CreateScope())
{
    var sessionlogic = scope.ServiceProvider.GetRequiredService<SessionRepository>();
    var user = scope.ServiceProvider.GetRequiredService<IRepository<User, string>>()
                                      .GetList()
                                      .FirstOrDefault();
    sessionlogic.LoggedUser = user; // Solo asigna el usuario existente sin modificar `Id`
    var sessionBusinessLogic = scope.ServiceProvider.GetRequiredService<SessionBusinessLogic>();
    sessionBusinessLogic.RefreshSessionUser();
}

app.Run();