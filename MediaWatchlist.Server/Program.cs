using System.Reflection;
using FluentValidation;
using MediaWatchlist.Data;
using MediaWatchlist.Data.Users;
using MediaWatchlist.Server.Common.Authentication;
using MediaWatchlist.Server.Common.Caching;
using MediaWatchlist.Server.Common.Email;
using MediaWatchlist.Server.Common.Infrastructure;
using MediaWatchlist.Server.Common.MediaProviders;
using MediaWatchlist.Server.Common.Messaging;
using MediaWatchlist.Server.Common.RateLimiting;
using MediaWatchlist.Server.Features;

var assembly = Assembly.GetExecutingAssembly();
var serviceVersion = assembly.GetSemVerShortSha();

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults(serviceVersion);

builder.AddNpgsqlDbContext<MediaWatchlistDbContext>(connectionName: "Database");
builder.AddEmailServices(connectionName: "Mail", templatesAssembly: assembly);
builder.AddMessaging(assembly);

builder.Services.AddValidatorsFromAssembly(assembly);
builder.Services.AddProblemDetails();

builder.ConfigureJsonOptions();
builder.AddForwardedHeaders();
builder.AddDataProtection<MediaWatchlistDbContext>();
builder.AddAuthentication<User, MediaWatchlistDbContext>();
builder.AddCaching();
builder.AddMediaProvider();
builder
    .AddRateLimiting()
    .AddRateLimitPolicy(RateLimitPolicies.Default, context => context.UserOrIpAddress())
    .AddRateLimitPolicy(RateLimitPolicies.Auth, context => context.UserOrIpAddress())
    .AddRateLimitPolicy(RateLimitPolicies.Search, context => context.UserOrIpAddress());

builder.AddOpenApi(serviceVersion);

var app = builder.Build();

app.UseForwardedHeaders();
app.UseExceptionHandler();
app.UseClientStaticFiles();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapOpenApiWithUI();
app.MapEndpoints(assembly).RequireRateLimiting(RateLimitPolicies.Default);
app.MapClientConfig();
app.MapDefaultEndpoints();
app.MapClientFallback();

app.Run();
