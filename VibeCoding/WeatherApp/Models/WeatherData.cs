
using System;
using System.Collections.Generic;
using System.Globalization;

namespace WeatherApp.Models {
    // 現在の天気
    public class WeatherData {
        public double Temperature { get; set; }

        public int Humidity { get; set; }

        public double WindSpeed { get; set; }

        public int WeatherCode { get; set; }

        public string WeatherDescription { get; set; } = "";

        public List<WeatherForecastData> Forecasts { get; set; } = new();

        // 現在の天気アイコン
        public string WeatherIcon => GetWeatherIcon(WeatherCode);

        public static string GetWeatherIcon(int code) {
            return code switch {
                0 => "☀️",
                1 => "🌤️",
                2 => "⛅",
                3 => "☁️",
                45 or 48 => "🌫️",
                51 or 53 or 55 => "🌦️",
                56 or 57 => "🌧️",
                61 or 63 or 65 => "🌧️",
                66 or 67 => "🌧️",
                71 or 73 or 75 => "❄️",
                77 => "🌨️",
                80 or 81 or 82 => "🌦️",
                85 or 86 => "🌨️",
                95 or 96 or 99 => "⛈️",
                _ => "🌡️"
            };
        }
    }

    // 1日分の天気予報
    public class WeatherForecastData {
        public string Date { get; set; } = "";

        public int WeatherCode { get; set; }

        public string WeatherDescription { get; set; } = "";

        public double MaxTemperature { get; set; }

        public double MinTemperature { get; set; }

        public int PrecipitationProbability { get; set; }

        // 日本語の日付表示
        public string DisplayDate {
            get {
                if (DateTime.TryParse(Date, out DateTime date)) {
                    return date.ToString(
                        "M月d日（ddd）",
                        CultureInfo.GetCultureInfo("ja-JP"));
                }

                return Date;
            }
        }

        // 天気アイコン
        public string WeatherIcon =>
            WeatherData.GetWeatherIcon(WeatherCode);
    }
}
