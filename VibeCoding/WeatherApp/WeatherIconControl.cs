
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace WeatherApp {
    public class WeatherIconControl : Canvas {
        public static readonly DependencyProperty WeatherCodeProperty =
            DependencyProperty.Register(
                nameof(WeatherCode),
                typeof(int),
                typeof(WeatherIconControl),
                new PropertyMetadata(-1, OnWeatherCodeChanged));

        public int WeatherCode {
            get { return (int)GetValue(WeatherCodeProperty); }
            set { SetValue(WeatherCodeProperty, value); }
        }

        public WeatherIconControl() {
            Width = 130;
            Height = 130;
            ClipToBounds = false;
        }

        private static void OnWeatherCodeChanged(
            DependencyObject d,
            DependencyPropertyChangedEventArgs e) {
            if (d is WeatherIconControl control) {
                control.ShowWeather((int)e.NewValue);
            }
        }

        public void ShowWeather(int code) {
            Children.Clear();

            Width = 130;
            Height = 130;

            switch (code) {
                case 0:
                    DrawClearSky();
                    break;

                case 1:
                    DrawSun();
                    break;

                case 2:
                    DrawPartlyCloudy();
                    break;

                case 3:
                case 45:
                case 48:
                    DrawCloud();
                    break;

                case 51:
                case 53:
                case 55:
                case 56:
                case 57:
                case 61:
                case 63:
                case 65:
                case 66:
                case 67:
                case 80:
                case 81:
                case 82:
                    DrawRain();
                    break;

                case 71:
                case 73:
                case 75:
                case 77:
                case 85:
                case 86:
                    DrawSnow();
                    break;

                case 95:
                case 96:
                case 99:
                    DrawThunder();
                    break;

                default:
                    DrawCloud();
                    break;
            }
        }

        // 快晴
        private void DrawClearSky() {
            Ellipse glow = new Ellipse {
                Width = 130,
                Height = 130,
                Fill = new RadialGradientBrush(
                    Color.FromArgb(190, 255, 220, 50),
                    Color.FromArgb(0, 255, 150, 0))
            };

            SetLeft(glow, 0);
            SetTop(glow, 0);
            Children.Add(glow);

            Ellipse sun = new Ellipse {
                Width = 85,
                Height = 85,
                Fill = new RadialGradientBrush(
                    Colors.LightYellow,
                    Color.FromRgb(255, 145, 0))
            };

            SetLeft(sun, 22);
            SetTop(sun, 22);
            Children.Add(sun);

            Ellipse shine = new Ellipse {
                Width = 35,
                Height = 20,
                Fill = new SolidColorBrush(
                    Color.FromArgb(190, 255, 255, 255))
            };

            SetLeft(shine, 40);
            SetTop(shine, 35);
            Children.Add(shine);

            ScaleTransform scale = new ScaleTransform(1, 1);

            sun.RenderTransformOrigin = new Point(0.5, 0.5);
            sun.RenderTransform = scale;

            DoubleAnimation pulse = new DoubleAnimation {
                From = 1.0,
                To = 1.08,
                Duration = TimeSpan.FromSeconds(1.8),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            scale.BeginAnimation(
                ScaleTransform.ScaleXProperty, pulse);

            scale.BeginAnimation(
                ScaleTransform.ScaleYProperty, pulse);
        }

        // 晴れ
        private void DrawSun() {
            Ellipse glow = new Ellipse {
                Width = 120,
                Height = 120,
                Fill = new RadialGradientBrush(
                    Color.FromArgb(150, 255, 220, 80),
                    Color.FromArgb(0, 255, 180, 20))
            };

            SetLeft(glow, 5);
            SetTop(glow, 5);
            Children.Add(glow);

            Ellipse sun = new Ellipse {
                Width = 75,
                Height = 75,
                Fill = new RadialGradientBrush(
                    Colors.LightYellow,
                    Color.FromRgb(255, 145, 20))
            };

            SetLeft(sun, 27);
            SetTop(sun, 27);
            Children.Add(sun);

            Ellipse shine = new Ellipse {
                Width = 30,
                Height = 15,
                Fill = new SolidColorBrush(
                    Color.FromArgb(150, 255, 255, 255))
            };

            SetLeft(shine, 40);
            SetTop(shine, 37);
            Children.Add(shine);

            DoubleAnimation floating = new DoubleAnimation {
                From = 27,
                To = 20,
                Duration = TimeSpan.FromSeconds(2),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            sun.BeginAnimation(Canvas.TopProperty, floating);

            shine.BeginAnimation(
                Canvas.TopProperty,
                new DoubleAnimation {
                    From = 37,
                    To = 30,
                    Duration = TimeSpan.FromSeconds(2),
                    AutoReverse = true,
                    RepeatBehavior = RepeatBehavior.Forever
                });
        }

        // 晴れ時々曇り
        private void DrawPartlyCloudy() {
            Ellipse sun = new Ellipse {
                Width = 65,
                Height = 65,
                Fill = new RadialGradientBrush(
                    Colors.LightYellow,
                    Colors.Orange)
            };

            SetLeft(sun, 45);
            SetTop(sun, 10);
            Children.Add(sun);

            DrawCloudShape();
        }

        // 曇り
        private void DrawCloud() {
            DrawCloudShape();
        }

        private void DrawCloudShape() {
            AddCloudBall(35, 40, 55);
            AddCloudBall(55, 20, 65);
            AddCloudBall(80, 45, 45);
            AddCloudBall(25, 60, 65);
            AddCloudBall(65, 65, 60);
        }

        private void AddCloudBall(double x, double y, double size) {
            Ellipse ball = new Ellipse {
                Width = size,
                Height = size,
                Fill = new RadialGradientBrush(
                    Colors.White,
                    Color.FromRgb(125, 165, 205))
            };

            SetLeft(ball, x);
            SetTop(ball, y);
            Children.Add(ball);
        }

        // 雨
        private void DrawRain() {
            DrawCloudShape();

            for (int i = 0; i < 5; i++) {
                Ellipse drop = new Ellipse {
                    Width = 8,
                    Height = 17,
                    Fill = new LinearGradientBrush(
                        Colors.LightBlue,
                        Colors.DodgerBlue,
                        90)
                };

                double x = 30 + i * 18;

                SetLeft(drop, x);
                SetTop(drop, 100);
                Children.Add(drop);

                DoubleAnimation fall = new DoubleAnimation {
                    From = 90,
                    To = 125,
                    Duration = TimeSpan.FromSeconds(0.8),
                    RepeatBehavior = RepeatBehavior.Forever
                };

                drop.BeginAnimation(Canvas.TopProperty, fall);
            }
        }

        // 雪
        private void DrawSnow() {
            DrawCloudShape();

            for (int i = 0; i < 5; i++) {
                Ellipse snow = new Ellipse {
                    Width = 10,
                    Height = 10,
                    Fill = new RadialGradientBrush(
                        Colors.White,
                        Colors.LightSkyBlue)
                };

                double x = 25 + i * 20;

                SetLeft(snow, x);
                SetTop(snow, 100);
                Children.Add(snow);

                DoubleAnimation fall = new DoubleAnimation {
                    From = 95,
                    To = 125,
                    Duration = TimeSpan.FromSeconds(2 + i * 0.3),
                    AutoReverse = true,
                    RepeatBehavior = RepeatBehavior.Forever
                };

                snow.BeginAnimation(Canvas.TopProperty, fall);
            }
        }

        // 雷
        private void DrawThunder() {
            DrawCloudShape();

            Polygon lightning = new Polygon {
                Points = new PointCollection
                {
                    new Point(65, 80),
                    new Point(45, 108),
                    new Point(60, 108),
                    new Point(48, 130),
                    new Point(85, 96),
                    new Point(68, 96)
                },
                Fill = Brushes.Gold
            };

            Children.Add(lightning);

            DoubleAnimation flash = new DoubleAnimation {
                From = 0.4,
                To = 1,
                Duration = TimeSpan.FromSeconds(0.5),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            lightning.BeginAnimation(
                UIElement.OpacityProperty, flash);
        }
    }
}
