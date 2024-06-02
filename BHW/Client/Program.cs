using BHW.Client;
using BHW.Client.AuthProviders;
using BHW.Client.Extensions;
using BHW.Client.Services;
using BHW.Client.Services.Interface;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Radzen;
using Radzen.Blazor;
using Sitko.Blazor.CKEditor;
using StyleCop;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
var config = builder.Configuration;

builder.Services.AddScoped<IQuizCategoryService, QuizCategoryService>();
builder.Services.AddScoped<IQuizQuestionTypeService, QuizQuestionTypeService>();
builder.Services.AddScoped<IQuizServices, QuizServices>();
builder.Services.AddScoped<IQuizQuestionServices, QuizQuestionServices>();
builder.Services.AddScoped<IQuizAnswerService, QuizAnswerService>();
builder.Services.AddScoped<IHttpService, HttpService>();
builder.Services.AddScoped<ILocalStorageServices, LocalStorageService>();
builder.Services.AddScoped<IAuthServices, AuthServices>();
builder.Services.AddScoped<AuthenticationStateProvider, AuthProvider>();
builder.Services.AddScoped<IAdminQuiz, AdminQuizServices>();
builder.Services.AddScoped<ITrainingVideoService, TrainingVideoService>();
builder.Services.AddScoped<IPhishingServices, PhishingServices>();
builder.Services.AddScoped<IUserServices, UserServices>();
builder.Services.AddScoped<IDashboardServices, DashboardServices>();
builder.Services.AddScoped<ITrainingServices, TrainingServices>();
//builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddTransient(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddAuthorizationCore();
builder.Services.AddBlazoredLocalStorage();

// Add Ranzen Services

builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<TooltipService>();
builder.Services.AddScoped<ContextMenuService>();
builder.Services.AddScoped<Radzen.NotificationService>();
//builder.Services.AddScoped<RadzenCard>();




await builder.Build().RunAsync();
