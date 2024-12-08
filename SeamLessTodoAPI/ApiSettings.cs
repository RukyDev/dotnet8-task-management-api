namespace SeamLessTodoAPI
{
    public class ApiSettings
    {
        public string TodoApiUrl { get; set; }
        public WeatherApiSettings WeatherApi { get; set; }
    }

    public class WeatherApiSettings
    {
        public string BaseUrl { get; set; }
        public string ApiKey { get; set; }
    }

}
