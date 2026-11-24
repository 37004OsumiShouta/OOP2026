
using System;
using System.Threading.Tasks;
using System.Windows;
using WeatherApp.Services;
using WeatherApp.Models;

namespace WeatherApp;

public partial class MainWindow : Window {
    private readonly WeatherService weatherService = new WeatherService();

    private WeatherAnimation? weatherAnimation;

    public MainWindow() {
        InitializeComponent();

        weatherAnimation = new WeatherAnimation(BackgroundCanvas);

        Loaded += MainWindow_Loaded;
    }

    // アプリ起動時
    private async void MainWindow_Loaded(object sender, RoutedEventArgs e) {
        await GetWeatherAsync();
    }

    // 更新ボタン
    private async void RefreshButton_Click(object sender, RoutedEventArgs e) {
        await GetWeatherAsync();
    }

    // 天気取得処理
    private async Task GetWeatherAsync() {
        try {
            RefreshButton.IsEnabled = false;
            StatusText.Text = "天気情報を取得しています...";

            WeatherData weather =
                await weatherService.GetCurrentWeatherAsync();

            // 現在の気温
            TemperatureText.Text =
                $"{weather.Temperature:F1} ℃";

            // 現在の天気
            WeatherDescriptionText.Text =
                weather.WeatherDescription;

            // 湿度
            HumidityText.Text =
                $"{weather.Humidity} %";

            // 風速
            WindSpeedText.Text =
                $"{weather.WindSpeed:F1} km/h";

            // 現在の3D天気アイコン
            var icon = new WeatherIconControl();
            icon.ShowWeather(weather.WeatherCode);

            WeatherIconDisplay.Content = icon;

            // 7日間予報
            ForecastList.ItemsSource = weather.Forecasts;

            // 背景アニメーション
            weatherAnimation?.Start(weather.WeatherCode);

            // 更新日時
            LastUpdatedText.Text =
                $"最終更新：{DateTime.Now:yyyy年MM月dd日 HH:mm:ss}";

            StatusText.Text =
                $"天気情報を更新しました（{weather.Forecasts.Count}日分）";
        }
        catch (Exception ex) {
            StatusText.Text = "天気情報を取得できませんでした";

            MessageBox.Show(
                "天気情報の取得に失敗しました。\n\n" + ex.Message,
                "通信エラー",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }
        finally {
            RefreshButton.IsEnabled = true;
        }
    }
}
