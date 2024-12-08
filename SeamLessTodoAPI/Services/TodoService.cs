using SeamLessTodoAPI.DTOs;
using SeamLessTodoAPI.Model;

namespace SeamLessTodoAPI.Services
{
    public class todoService
    {
    }
    public class TodoService : ITodoService
    {
        private readonly IRepository<ToDo> _todoRepository;
        private readonly IExternalService _externalService;
        private readonly ILogger<TodoService> _logger;

        public TodoService(IRepository<ToDo> todoRepository, IExternalService externalService, ILogger<TodoService> logger)
        {
            _todoRepository = todoRepository;
            _externalService = externalService;
            _logger = logger;
        }

       
        public async Task<TodoCMResponse> AddTodoAsync(TodoDto todoDto)
        {
            try
            {
                var response = new TodoCMResponse();

                if (todoDto == null)
                {
                    _logger.LogWarning("TodoDto is null. Unable to add a new To-Do item.");
                    throw new ArgumentNullException(nameof(todoDto), "To-Do item cannot be null.");
                }
                //Map Category and Location to there respective Dtos and Entity
                var CategoryEntity = new Category
                {
                    Title = todoDto.Category.Title,
                    ParentCategory = todoDto.Category.ParentCategory
                };
                var LocationEntity = new Location
                {
                    Latitude = todoDto.Location.Latitude,
                    Longitude = todoDto.Location.Longitude
                };
                if (todoDto.Location != null)
                {
                    _logger.LogInformation("Fetching weather data for location: {Latitude}, {Longitude}",
                                            todoDto.Location.Latitude, todoDto.Location.Longitude);

                    var weather = await _externalService.FetchWeatherAsync(todoDto.Location.Latitude, todoDto.Location.Longitude);

                    _logger.LogInformation("Weather data fetched successfully: {Condition}, {Temperature}°C",
                                            weather.Condition, weather.Temperature);

                    // Map WeatherDto to Weather Entity
                    var weatherEntity = new Weather
                    {
                        Condition = weather.Condition, 
                        Temperature = weather.Temperature,
                    };
                   
                    var todoEntityWithWeather = new ToDo
                    {
                        Todo = todoDto.Todo,
                        TransID = Guid.NewGuid().ToString(),
                        Completed = todoDto.Completed,
                        UserID = todoDto.UserID,
                        Category = CategoryEntity,
                        Priority = todoDto.Priority,
                        Location = LocationEntity,
                        DueDate = todoDto.DueDate,
                        Weather = weatherEntity,
                    };

                    await _todoRepository.AddAsync(todoEntityWithWeather);

                    response.code = ResponseCode.Ok;
                    response.message = "Saved Successfully with weather data";
                    response.data = new TodoItemToReturn
                    {
                        Id = todoEntityWithWeather.TransID,
                        weather = new CurrentWeather
                        {
                            TempC = weather.Temperature,
                            Condition = new Condition
                            {
                                Text = weather.Condition,
                            }
                        }
                    };

                    return response;
                }

                var todoEntity = new ToDo
                {
                    Todo = todoDto.Todo,
                    TransID = Guid.NewGuid().ToString(),
                    Completed = todoDto.Completed,
                    UserID = todoDto.UserID,
                    Category = CategoryEntity,
                    Priority = todoDto.Priority,
                    Location = LocationEntity,
                    DueDate = todoDto.DueDate
                };

                await _todoRepository.AddAsync(todoEntity);

                response.code = ResponseCode.Ok;
                response.message = "Saved Successfully";
                response.data = new TodoItemToReturn
                {
                    Id = Guid.NewGuid().ToString(),
                };

                return response;
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Error fetching weather data for To-Do item.");
                return new TodoCMResponse
                {
                    code = ResponseCode.BadRequest,
                    message = "Failed to fetch weather data.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while adding a new To-Do item.");
                return new TodoCMResponse
                {
                    code = ResponseCode.ServerError,
                    message = "An unexpected error occurred while saving the To-Do item.",
                };
            }
        }



        public async Task UpdateTodoAsync(int id, TodoDto todoDto)
        {
            try
            {
                _logger.LogInformation("Updating To-Do item with ID: {Id}", id);
                var existingTodo = await _todoRepository.GetByIdAsync(id);

                if (existingTodo == null)
                {
                    _logger.LogWarning("To-Do item with ID: {Id} not found.", id);
                    return;
                }
                //Map Category and Location to there respective Dtos and Entity
                var CategoryEntity = new Category
                {
                    Title = todoDto.Category.Title,
                    ParentCategory = todoDto.Category.ParentCategory
                };
                var LocationEntity = new Location
                {
                    Latitude = todoDto.Location.Latitude,
                    Longitude = todoDto.Location.Longitude
                };
                existingTodo.Todo = todoDto.Todo;
                existingTodo.Completed = todoDto.Completed;
                existingTodo.UserID = todoDto.UserID;
                existingTodo.Category = CategoryEntity;
                existingTodo.Priority = todoDto.Priority;
                existingTodo.Location = LocationEntity;
                existingTodo.DueDate = todoDto.DueDate;

                await _todoRepository.UpdateAsync(existingTodo);
                _logger.LogInformation("Successfully updated To-Do item with ID: {Id}", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating To-Do item with ID: {Id}", id);
            }
        }

        public async Task DeleteTodoAsync(int id)
        {
            try
            {
                _logger.LogInformation("Deleting To-Do item with ID: {Id}", id);
                var existingTodo = await _todoRepository.GetByIdAsync(id);

                if (existingTodo == null)
                {
                    _logger.LogWarning("To-Do item with ID: {Id} not found.", id);
                    return;
                }

                await _todoRepository.DeleteAsync(existingTodo.Id);
                _logger.LogInformation("Successfully deleted To-Do item with ID: {Id}", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting To-Do item with ID: {Id}", id);
            }
        }

        public async Task<List<TodoQueryDto>> SearchTodoAsync(string? title, Priority? priority, DateTime? dueDate)
        {
            try
            {
                _logger.LogInformation("Searching To-Do items with filters - Title: {Title}, Priority: {Priority}, DueDate: {DueDate}", title, priority, dueDate);
                
                var todosQuery = _todoRepository.GetAllIncluding(t => t.Weather, t => t.Category);
                var todos = todosQuery.Where(x => x.Todo == title || x.Priority == priority || x.DueDate == dueDate).ToList();
                return todos.Select(todo => new TodoQueryDto
                {
                    Todo = todo.Todo,
                    Completed = todo.Completed,
                    UserID = todo.UserID,
                    Category = new CategoryDto 
                    {
                        Title = todo.Category?.Title,
                        ParentCategory = todo.Category?.ParentCategory
                    },
                    Priority = todo.Priority,
                    Weather = new WeatherDto
                    {
                        Condition = todo.Weather.Condition,
                        Temperature = todo.Weather.Temperature
                    },                  
                    DueDate = todo.DueDate
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while searching To-Do items.");
                return new List<TodoQueryDto>();
            }
        }
    }


}
