using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Media.Animation;

namespace WeatherApp {
    public class WeatherAnimation {
        private readonly Canvas canvas;
        private readonly Random random = new Random();

        public WeatherAnimation(Canvas targetCanvas) {
            canvas = targetCanvas;
        }

        // 天気コードによって背景を切り替える
        public void Start(int weatherCode) {
            canvas.Children.Clear();

            if (weatherCode == 0 || weatherCode == 1) {
                StartSun();
            } else if (weatherCode == 2 || weatherCode == 3 ||
                       weatherCode == 45 || weatherCode == 48) {
                StartCloud();
            } else if (weatherCode >= 71 && weatherCode <= 86) {
                StartSnow();
            } else if (weatherCode >= 95) {
                StartThunder();
            } else {
                StartRain();
            }
        }

        // 太陽のアニメーション
        private void StartSun() {
            canvas.Background = new SolidColorBrush(
                Color.FromRgb(30, 80, 130));

            Ellipse sun = new Ellipse {
                Width = 180,
                Height = 180,
                Fill = new RadialGradientBrush(
                    Color.FromArgb(100, 255, 230, 120),
                    Color.FromArgb(0, 255, 200, 50))
            };

            Canvas.SetLeft(sun, 400);
            Canvas.SetTop(sun, 50);
            canvas.Children.Add(sun);

            DoubleAnimation pulse = new DoubleAnimation {
                From = 0.5,
                To = 1.0,
                Duration = TimeSpan.FromSeconds(3),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            sun.BeginAnimation(UIElement.OpacityProperty, pulse);
        }

        // 雲のアニメーション
        private void StartCloud() {
            canvas.Background = new SolidColorBrush(
                Color.FromRgb(75, 100, 130));

            for (int i = 0; i < 5; i++) {
                Ellipse cloud = new Ellipse {
                    Width = random.Next(100, 190),
                    Height = random.Next(35, 65),
                    Fill = new SolidColorBrush(
                        Color.FromArgb(65, 255, 255, 255))
                };

                double startX = random.Next(-150, 700);
                double startY = random.Next(30, 650);

                Canvas.SetLeft(cloud, startX);
                Canvas.SetTop(cloud, startY);

                canvas.Children.Add(cloud);

                DoubleAnimation move = new DoubleAnimation {
                    From = startX,
                    To = startX + 250,
                    Duration = TimeSpan.FromSeconds(
                        random.Next(15, 30)),
                    RepeatBehavior = RepeatBehavior.Forever
                };

                cloud.BeginAnimation(Canvas.LeftProperty, move);
            }
        }

        // 雨のアニメーション
        private void StartRain() {
            canvas.Background = new SolidColorBrush(
                Color.FromRgb(25, 45, 75));

            for (int i = 0; i < 45; i++) {
                Line rain = new Line {
                    X1 = 0,
                    Y1 = 0,
                    X2 = -5,
                    Y2 = random.Next(12, 25),
                    Stroke = new SolidColorBrush(
                        Color.FromArgb(110, 150, 205, 255)),
                    StrokeThickness = 2
                };

                double x = random.Next(0, 800);
                double y = random.Next(0, 700);

                Canvas.SetLeft(rain, x);
                Canvas.SetTop(rain, y);

                canvas.Children.Add(rain);

                DoubleAnimation fall = new DoubleAnimation {
                    From = y,
                    To = y + 800,
                    Duration = TimeSpan.FromSeconds(
                        random.Next(2, 5)),
                    RepeatBehavior = RepeatBehavior.Forever
                };

                rain.BeginAnimation(Canvas.TopProperty, fall);
            }
        }

        // 雪のアニメーション
        private void StartSnow() {
            canvas.Background = new SolidColorBrush(
                Color.FromRgb(45, 65, 95));

            for (int i = 0; i < 35; i++) {
                Ellipse snow = new Ellipse {
                    Width = random.Next(4, 9),
                    Height = random.Next(4, 9),
                    Fill = Brushes.White,
                    Opacity = 0.7
                };

                double x = random.Next(0, 800);
                double y = random.Next(0, 700);

                Canvas.SetLeft(snow, x);
                Canvas.SetTop(snow, y);

                canvas.Children.Add(snow);

                DoubleAnimation fall = new DoubleAnimation {
                    From = y,
                    To = y + 800,
                    Duration = TimeSpan.FromSeconds(
                        random.Next(7, 14)),
                    RepeatBehavior = RepeatBehavior.Forever
                };

                snow.BeginAnimation(Canvas.TopProperty, fall);

                DoubleAnimation drift = new DoubleAnimation {
                    From = x,
                    To = x + 50,
                    Duration = TimeSpan.FromSeconds(4),
                    AutoReverse = true,
                    RepeatBehavior = RepeatBehavior.Forever
                };

                snow.BeginAnimation(Canvas.LeftProperty, drift);
            }
        }

        // 雷のアニメーション
        private void StartThunder() {
            canvas.Background = new SolidColorBrush(
                Color.FromRgb(20, 25, 45));

            for (int i = 0; i < 35; i++) {
                Line rain = new Line {
                    X1 = 0,
                    Y1 = 0,
                    X2 = -5,
                    Y2 = 20,
                    Stroke = Brushes.LightBlue,
                    StrokeThickness = 2,
                    Opacity = 0.5
                };

                double x = random.Next(0, 800);
                double y = random.Next(0, 700);

                Canvas.SetLeft(rain, x);
                Canvas.SetTop(rain, y);

                canvas.Children.Add(rain);

                rain.BeginAnimation(
                    Canvas.TopProperty,
                    new DoubleAnimation {
                        From = y,
                        To = y + 800,
                        Duration = TimeSpan.FromSeconds(3),
                        RepeatBehavior = RepeatBehavior.Forever
                    });
            }

            // 雷の光
            DoubleAnimation flash = new DoubleAnimation {
                From = 0.0,
                To = 0.35,
                Duration = TimeSpan.FromMilliseconds(150),
                AutoReverse = true,
                RepeatBehavior = new RepeatBehavior(3),
                BeginTime = TimeSpan.FromSeconds(2)
            };

            canvas.BeginAnimation(UIElement.OpacityProperty, flash);
        }
    }
}