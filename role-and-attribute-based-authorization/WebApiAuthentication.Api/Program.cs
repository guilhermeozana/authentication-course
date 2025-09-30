using Microsoft.AspNetCore.Authorization;
using WebApiAuthentication.Api;
using WebApiAuthentication.Api.Authorization;
using WebApiAuthentication.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer();

builder.Services.AddScoped<IWeatherForecastRepository, WeatherForecastRepository>();
builder.Services.AddScoped<IAuthorizationHandler, MustHaveCreatedWeatherForecastHandler>();

builder.Services.AddAuthorization(authorizationOptions =>
{
    authorizationOptions.AddPolicy(
        AuthorizationPolicies.MustBeGoldSubscriptionAndBeOver21,
        AuthorizationPolicies.MustBeGoldAndOlderThen21());
    authorizationOptions.AddPolicy(PolicyMetadata.MustHaveCreatedWeatherForecast,
        policyBuilder =>
        {
            policyBuilder.RequireAuthenticatedUser();
            policyBuilder.AddRequirements(new MustHaveCreatedWeatherForecastRequirement());
        }); lock.+
});

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();