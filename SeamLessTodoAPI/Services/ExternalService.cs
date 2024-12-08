using Abp.UI;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SeamLessTodoAPI.DTOs;
using SeamLessTodoAPI.Model;

namespace SeamLessTodoAPI.Services
{
    public class ExternalService : IExternalService
    {
        private readonly HttpClient _httpClient;
        private readonly ApiSettings _apiSettings;
        private readonly IRepository<ExternalTodo> _externalTodoRepository;
        private readonly ILogger<ExternalService> _logger;
        public ExternalService(HttpClient httpClient, IOptions<ApiSettings> apiSettings, ILogger<ExternalService> logger, IRepository<ExternalTodo> externalTodoRepository)
        {
            _httpClient = httpClient;
            _apiSettings = apiSettings.Value;
            _externalTodoRepository = externalTodoRepository;
            _logger = logger;
        }

        public async Task<List<ExternalTodo>> FetchToDoListAsync()
        {
            try
            {
                //check if todo items already exist in the database
                var todoItems = _externalTodoRepository.GetAll().ToList();
                if (!todoItems.Any())
                {
                    _logger.LogInformation("Items alsready exist.");
                }
                _logger.LogInformation("Fetching To-Do list from external API...");
                var response = await _httpClient.GetAsync(_apiSettings.TodoApiUrl);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to fetch To-Do list. Status code: {StatusCode}", response.StatusCode);
                }
                response.EnsureSuccessStatusCode();

                var jsonData = await response.Content.ReadAsStringAsync();
                var apiResponse = JsonConvert.DeserializeObject<todoResponse>(jsonData);

                _logger.LogInformation("Successfully fetched {Count} To-Do items.", apiResponse);
                // Map API response to DTOs
                var todoDtos = apiResponse.Todos.Select(todo => new ExternalTodo
                {
                    Todo = todo.Todo,
                    Completed = todo.Completed,
                    UserId = todo.UserId
                }).ToList();
                foreach (var item in todoDtos)
                {
                    var todoItem = new ExternalTodo
                    {
                        Id = item.Id,
                        Todo = item.Todo,
                        Completed = item.Completed,
                        UserId = item.UserId,
                    };
                    await _externalTodoRepository.AddAsync(todoItem);
                }
                return todoDtos;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<WeatherDto> FetchWeatherAsync(double latitude, double longitude)
        {
            try
            {
                _logger.LogInformation("Fetching weather data for latitude: {Latitude}, longitude: {Longitude}.", latitude, longitude);
                var url = $"{_apiSettings.WeatherApi.BaseUrl}?key={_apiSettings.WeatherApi.ApiKey}&q={latitude},{longitude}";
                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to fetch weather data. Status code: {StatusCode}", response.StatusCode);
                }
                response.EnsureSuccessStatusCode();
                var jsonData = await response.Content.ReadAsStringAsync();
                var weatherData = JsonConvert.DeserializeObject<WeatherApiResponse>(jsonData);
                _logger.LogInformation("Successfully fetched weather data.");
                return new WeatherDto
                {
                    Condition = weatherData.Current.Condition.Text,
                    Temperature = weatherData.Current.TempC
                };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<ExternalTodo> GetAll()
        {
            var item = _externalTodoRepository.GetAll();
            return (ExternalTodo)item;
        }
    }

}
