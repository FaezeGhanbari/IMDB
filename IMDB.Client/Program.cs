using IMDB.Client;
using IMDB.Client.Abstractions.Repositories;
using IMDB.Client.Contexts;
using IMDB.Client.Persistent;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(
    sp => new HttpClient 
    { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<IMovieRepository, DummyMovieRepository>();

//builder.Services.AddScoped<MovieContext>();
builder.Services.AddCascadingValue(sp 
    => new MovieContext(new DummyMovieRepository()));

await builder.Build().RunAsync();
