using IMDB.Client;
using IMDB.Client.Abstractions.Repositories;
using IMDB.Client.Persistent;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(
    sp => new HttpClient 
    { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddTransient<IMovieRepository, DummyMovieRepository>();
//builder.Services.AddTransient<IMovieRepository, MovieRepository>();

await builder.Build().RunAsync();
