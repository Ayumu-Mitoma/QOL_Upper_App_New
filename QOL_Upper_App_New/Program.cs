using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using QOL_Upper_App_New;
using QOL_Upper_App_New.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// 1. HTMLの #app と #head にルートコンポーネントを描画する（これが抜けてた！）
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddScoped<MemoClientService>();

// 2. API通信用 HttpClient
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://qol-upper-app.minitomato-dev.workers.dev")
});

// 3. 各機能サービス（メモ用サービスなど他にもあればここに追加）
builder.Services.AddScoped<AccountbookClientService>();
builder.Services.AddScoped<SettingsClientService>();

await builder.Build().RunAsync();