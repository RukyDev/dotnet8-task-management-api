using Microsoft.AspNetCore.Http.HttpResults;
using SeamLessTodoAPI.Model;

namespace SeamLessTodoAPI.DTOs
{
    public class TodoCMResponse
    {
        public ResponseCode code {  get; set; }
        public string message { get; set; }
        public TodoItemToReturn data { get; set; }
    }
    public class TodoItemToReturn
    {
        public string Id { get; set; }
        public CurrentWeather weather { get; set; }
    }
    public enum ResponseCode
    {
        Ok = 200,
        BadRequest = 400,
        NotFound = 404,
        ServerError = 500
    }

    public class CMResponse
    {
        public int ID { get; set; }
        public int Code { get; set; }
        public string Message { get; set; }
    }
    public class queryResponse
    {

    }
    public class WeatherApiResponse
    {
        public CurrentWeather Current { get; set; }
    }

    public class CurrentWeather
    {
        public double TempC { get; set; } 
        public Condition Condition { get; set; }
    }

    public class Condition
    {
        public string Text { get; set; }
    }
}
