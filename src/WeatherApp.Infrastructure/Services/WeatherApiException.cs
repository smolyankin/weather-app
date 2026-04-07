using System.Net;

namespace WeatherApp.Infrastructure.Services;

public class WeatherApiException : Exception
{
    public HttpStatusCode? StatusCode { get; }
    public string UserMessage { get; }

    public WeatherApiException(string message, HttpStatusCode statusCode)
        : base(message)
    {
        StatusCode = statusCode;
        UserMessage = GetUserFriendlyMessage(statusCode);
    }

    private static string GetUserFriendlyMessage(HttpStatusCode statusCode) => statusCode switch
    {
        HttpStatusCode.BadRequest => "Неверный запрос к API погоды.",
        HttpStatusCode.Unauthorized => "Неверный ключ API. Проверьте конфигурацию.",
        HttpStatusCode.Forbidden => "Доступ запрещен. Проверьте ключ API.",
        (HttpStatusCode)429 => "Слишком много запросов. Попробуйте через минуту.",
        HttpStatusCode.InternalServerError => "Сервер погоды временно недоступен.",
        HttpStatusCode.ServiceUnavailable => "Сервис погоды временно недоступен.",
        HttpStatusCode.GatewayTimeout => "Превышено время ожидания ответа.",
        _ => "Не удалось загрузить погоду. Попробуйте снова."
    };
}
