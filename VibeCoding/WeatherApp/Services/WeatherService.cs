
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using WeatherApp.Models;

namespace WeatherApp.Services {
    public class WeatherService {
        private static readonly HttpClient client = new HttpClient();

        // 現在の天気と7日間予報を取得
        public async Task<WeatherData> GetCurrentWeatherAsync() {
            string url =
                "https://api.open-meteo.com/v1/forecast" +
                "?latitude=35.6762" +
                "&longitude=139.6503" +
                "&current=temperature_2m,relative_humidity_2m,weather_code,wind_speed_10m" +
                "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max" +
                "&timezone=Asia%2FTokyo" +
                "&forecast_days=7";

            string json = await client.GetStringAsync(url);

            using JsonDocument document = JsonDocument.Parse(json);

            JsonElement root = document.RootElement;

            // 現在の天気
            JsonElement current = root.GetProperty("current");

            WeatherData weather = new WeatherData {
                Temperature = current.GetProperty("temperature_2m").GetDouble(),
                Humidity = current.GetProperty("relative_humidity_2m").GetInt32(),
                WindSpeed = current.GetProperty("wind_speed_10m").GetDouble(),
                WeatherCode = current.GetProperty("weather_code").GetInt32()
            };

            weather.WeatherDescription =
                GetWeatherDescription(weather.WeatherCode);

            // 7日間の天気予報
            JsonElement daily = root.GetProperty("daily");

            JsonElement dates = daily.GetProperty("time");
            JsonElement codes = daily.GetProperty("weather_code");
            JsonElement maxTemps = daily.GetProperty("temperature_2m_max");
            JsonElement minTemps = daily.GetProperty("temperature_2m_min");
            JsonElement rainProbs = daily.GetProperty("precipitation_probability_max");

            // 7日分のデータを登録
            for (int i = 0; i < dates.GetArrayLength(); i++) {
                int code = codes[i].GetInt32();

                WeatherForecastData forecast = new WeatherForecastData {
                    Date = dates[i].GetString() ?? "",
                    WeatherCode = code,
                    WeatherDescription = GetWeatherDescription(code),
                    MaxTemperature = maxTemps[i].GetDouble(),
                    MinTemperature = minTemps[i].GetDouble(),
                    PrecipitationProbability = rainProbs[i].ValueKind == JsonValueKind.Null
                        ? 0
                        : rainProbs[i].GetInt32()
                };

                weather.Forecasts.Add(forecast);
            }

            return weather;
        }

        // 天気コードを日本語に変換
        private string GetWeatherDescription(int code) {
            return code switch {
                0 => "快晴",
                1 => "晴れ",
                2 => "一部くもり",
                3 => "くもり",
                45 or 48 => "霧",
                51 or 53 or 55 => "霧雨",
                56 or 57 => "着氷性の霧雨",
                61 or 63 or 65 => "雨",
                66 or 67 => "着氷性の雨",
                71 or 73 or 75 => "雪",
                77 => "雪あられ",
                80 or 81 or 82 => "にわか雨",
                85 or 86 => "にわか雪",
                95 => "雷雨",
                96 or 99 => "ひょうを伴う雷雨",
                _ => "不明"
            };
        }
    }
}
