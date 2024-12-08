using SeamLessTodoAPI.DTOs;
using SeamLessTodoAPI.Model;
using Weather = SeamLessTodoAPI.Model.Weather;

namespace SeamLessTodoAPI.Services
{
    public interface IExternalService
    {
        Task<List<ExternalTodo>> FetchToDoListAsync();
        Task<WeatherDto> FetchWeatherAsync(double latitude, double longitude);
        Task<ExternalTodo> GetAll();
    }
}
