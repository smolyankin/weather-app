using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;
using WeatherApp.Application.Interfaces;
using WeatherApp.Infrastructure.Services;

namespace WeatherApp.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWeatherApiClient(this IServiceCollection services, IConfiguration configuration)
    {
        var retryPolicy = HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryAttempt, context) =>
                {
                    Console.WriteLine($"Retry {retryAttempt} after {timespan.TotalSeconds}s due to: {outcome.Exception?.Message}");
                });

        var circuitBreakerPolicy = Policy
            .Handle<HttpRequestException>()
            .OrResult<HttpResponseMessage>(msg => msg.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            .AdvancedCircuitBreakerAsync(
                failureThreshold: 0.5,
                samplingDuration: TimeSpan.FromSeconds(30),
                minimumThroughput: 4,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (exception, breakDelay) =>
                {
                    Console.WriteLine($"Circuit broken for {breakDelay.TotalSeconds}s due to: {exception?.Exception?.Message}");
                },
                onReset: () =>
                {
                    Console.WriteLine("Circuit reset");
                });

        services.AddHttpClient<IWeatherService, WeatherApiService>(client =>
        {
            client.BaseAddress = new Uri(configuration["WeatherApi:BaseUrl"] ?? "https://api.weatherapi.com/v1/");
            client.Timeout = TimeSpan.FromSeconds(configuration.GetValue<int>("WeatherApi:TimeoutSeconds", 30));
        })
        .AddPolicyHandler(retryPolicy)
        .AddPolicyHandler(circuitBreakerPolicy);

        return services;
    }
}
