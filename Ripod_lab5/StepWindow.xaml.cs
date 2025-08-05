using System;
using System.Windows;

namespace lab5
{
    public partial class StepWindow : Window
    {
        private MainWindow mainWindow;
        private int currentStep;

        public StepWindow(MainWindow owner, int currentStep)
        {
            InitializeComponent();
            mainWindow = owner;
            this.currentStep = currentStep;

            ConfigureUIForStep();
        }

        private void ConfigureUIForStep()
        {
            // Hide all images by default
            StepImage0.Visibility = Visibility.Collapsed;
            StepImage1.Visibility = Visibility.Collapsed;
            StepImage2.Visibility = Visibility.Collapsed;
            StepImage3.Visibility = Visibility.Collapsed;
            StepImage4.Visibility = Visibility.Collapsed;
            StepImage5.Visibility = Visibility.Collapsed;

            // Configure UI based on the current step
            switch (currentStep)
            {
                case 0: // Step 1: Base Extrusion
                    Label1.Content = "Ширина основания (мм):";
                    Label2.Content = "Длина основания (мм):";
                    Label3.Content = "Высота основания (мм):";
                    TextBox1.IsEnabled = true;
                    TextBox2.IsEnabled = true;
                    TextBox3.IsEnabled = true;
                    TextBox1.Text = (mainWindow.x1 * 1000).ToString("F3");
                    TextBox2.Text = (mainWindow.y1 * 1000).ToString("F3");
                    TextBox3.Text = (mainWindow.z1 * 1000).ToString("F3");
                    StepImage0.Visibility = Visibility.Visible;
                    break;
                case 1: // Step 2: Top Extrusion
                    Label1.Content = "Ширина верха (мм):";
                    Label2.Content = "Длина верха (мм):";
                    Label3.Content = "Высота верха (мм):";
                    TextBox1.IsEnabled = true;
                    TextBox2.IsEnabled = true;
                    TextBox3.IsEnabled = true;
                    TextBox1.Text = (mainWindow.x2 * 1000).ToString("F3");
                    TextBox2.Text = (mainWindow.y2 * 1000).ToString("F3");
                    TextBox3.Text = (mainWindow.z2 * 1000).ToString("F3");
                    StepImage1.Visibility = Visibility.Visible;
                    break;
                case 2: // Step 3: Rectangle Sketch and Cut
                    Label1.Content = "Длина выреза (мм):";
                    Label2.Content = "Ширина выреза (мм):";
                    Label3.Content = "Вырез сквозной";
                    TextBox1.IsEnabled = true;
                    TextBox2.IsEnabled = true;
                    TextBox3.IsEnabled = false;
                    TextBox1.Text = (mainWindow.x3 * 1000).ToString("F3");
                    TextBox2.Text = (mainWindow.y3 * 1000).ToString("F3");
                    TextBox3.Text = "";
                    StepImage2.Visibility = Visibility.Visible;
                    break;
                case 3: // Step 4: Side Rectangular Cut
                    Label1.Content = "Ширина бокового выреза (мм):";
                    Label2.Content = "Высота бокового выреза (мм):";
                    Label3.Content = "";
                    TextBox1.IsEnabled = true;
                    TextBox2.IsEnabled = true;
                    TextBox3.IsEnabled = false;
                    TextBox1.Text = (mainWindow.width5 * 1000).ToString("F3");
                    TextBox2.Text = (mainWindow.height5 * 1000).ToString("F3");
                    TextBox3.Text = "";
                    StepImage4.Visibility = Visibility.Visible;
                    break;
                case 4: // Step 5: Semi-Circle Cut
                    Label1.Content = "Радиус полукруглого выреза (мм):";
                    Label2.Content = "";
                    Label3.Content = "";
                    TextBox1.IsEnabled = true;
                    TextBox2.IsEnabled = false;
                    TextBox3.IsEnabled = false;
                    TextBox1.Text = (mainWindow.radius6 * 1000).ToString("F3");
                    TextBox2.Text = "";
                    TextBox3.Text = "";
                    StepImage5.Visibility = Visibility.Visible;
                    break;
                default:
                    Label1.Content = "Недопустимый шаг";
                    Label2.Content = "";
                    Label3.Content = "";
                    TextBox1.IsEnabled = false;
                    TextBox2.IsEnabled = false;
                    TextBox3.IsEnabled = false;
                    TextBox1.Text = "";
                    TextBox2.Text = "";
                    TextBox3.Text = "";
                    StepImage0.Visibility = Visibility.Visible; // Fallback image
                    break;
            }
        }

        private bool ValidateInputs(out double? x, out double? y, out double? z, out string errorMessage)
        {
            x = null;
            y = null;
            z = null;
            errorMessage = "";

            switch (currentStep)
            {
                case 0: // Step 1: Base Extrusion
                    if (!double.TryParse(TextBox1.Text, out double x1) ||
                        !double.TryParse(TextBox2.Text, out double y1) ||
                        !double.TryParse(TextBox3.Text, out double z1))
                    {
                        errorMessage = "Введите действительные числовые значения для всех размеров.";
                        return false;
                    }
                    if (x1 <= 0 || y1 <= 0 || z1 <= 0)
                    {
                        errorMessage = "Размеры должны быть положительными.";
                        return false;
                    }
                    if (x1 < 70 || y1 < 100 || z1 < 10)
                    {
                        errorMessage = "Минимальные размеры: ширина 70 мм, длина 100 мм, высота 10 мм.";
                        return false;
                    }
                    if (x1 > 200 || y1 > 300 || z1 > 50)
                    {
                        errorMessage = "Максимальные размеры: ширина 200 мм, длина 300 мм, высота 50 мм.";
                        return false;
                    }
                    x = x1 / 1000; // Convert mm to meters
                    y = y1 / 1000;
                    z = z1 / 1000;
                    return true;

                case 1: // Step 2: Top Extrusion
                    if (!double.TryParse(TextBox1.Text, out double x2) ||
                        !double.TryParse(TextBox2.Text, out double y2) ||
                        !double.TryParse(TextBox3.Text, out double z2))
                    {
                        errorMessage = "Введите действительные числовые значения для всех размеров.";
                        return false;
                    }
                    if (x2 <= 0 || y2 <= 0 || z2 <= 0)
                    {
                        errorMessage = "Размеры должны быть положительными.";
                        return false;
                    }
                    if (x2 > mainWindow.x1 * 1000 || y2 > mainWindow.y1 * 1000)
                    {
                        errorMessage = $"Размеры верха не могут превышать основание ({mainWindow.x1 * 1000:F3} мм x {mainWindow.y1 * 1000:F3} мм).";
                        return false;
                    }
                    if (x2 < 50 || y2 < 100 || z2 < 50)
                    {
                        errorMessage = "Минимальные размеры: ширина 50 мм, длина 100 мм, высота 50 мм.";
                        return false;
                    }
                    if (z2 > 100)
                    {
                        errorMessage = "Максимальная высота верха: 100 мм.";
                        return false;
                    }
                    x = x2 / 1000;
                    y = y2 / 1000;
                    z = z2 / 1000;
                    return true;

                case 2: // Step 3: Rectangle Sketch and Cut
                    if (!double.TryParse(TextBox1.Text, out double x3) ||
                        !double.TryParse(TextBox2.Text, out double y3))
                    {
                        errorMessage = "Введите действительные числовые значения для длины и ширины.";
                        return false;
                    }
                    if (x3 <= 0 || y3 <= 0)
                    {
                        errorMessage = "Размеры должны быть положительными.";
                        return false;
                    }
                    if (x3 > mainWindow.x2 * 1000 * 0.5 || y3 > mainWindow.y2 * 1000 * 0.2)
                    {
                        errorMessage = $"Вырез не должен превышать ширину {mainWindow.x2 * 1000 * 0.5:F3} мм или длину {mainWindow.y2 * 1000 * 0.2:F3} мм верха.";
                        return false;
                    }
                    if (x3 < 10 || y3 < 10)
                    {
                        errorMessage = "Минимальные размеры выреза: длина 10 мм, ширина 10 мм.";
                        return false;
                    }
                    x = x3 / 1000;
                    y = y3 / 1000;
                    return true;

                case 3: // Step 4: Side Rectangular Cut
                    if (!double.TryParse(TextBox1.Text, out double width5) ||
                        !double.TryParse(TextBox2.Text, out double height5))
                    {
                        errorMessage = "Введите действительные числовые значения для ширины и высоты.";
                        return false;
                    }
                    if (width5 <= 0 || height5 <= 0)
                    {
                        errorMessage = "Размеры должны быть положительными.";
                        return false;
                    }
                    if (width5 > mainWindow.x1 * 1000 * 0.8)
                    {
                        errorMessage = $"Ширина выреза не должна превышать {mainWindow.x1 * 1000 * 0.8:F3} мм.";
                        return false;
                    }
                    if (height5 > mainWindow.z1 * 1000 * 0.95)
                    {
                        errorMessage = $"Высота выреза не должна превышать {mainWindow.z1 * 1000 * 0.95:F3} мм.";
                        return false;
                    }
                    if (width5 < 20 || height5 < 5)
                    {
                        errorMessage = "Минимальные размеры выреза: ширина 20 мм, высота 5 мм.";
                        return false;
                    }
                    x = width5 / 1000;
                    y = height5 / 1000;
                    return true;

                case 4: // Step 5: Semi-Circle Cut
                    if (!double.TryParse(TextBox1.Text, out double radius6))
                    {
                        errorMessage = "Введите действительное числовое значение для радиуса.";
                        return false;
                    }
                    if (radius6 <= 0)
                    {
                        errorMessage = "Радиус должен быть положительным.";
                        return false;
                    }
                    if (radius6 > mainWindow.y2 * 1000 * 0.45)
                    {
                        errorMessage = $"Радиус не должен превышать {mainWindow.y2 * 1000 * 0.45:F3} мм.";
                        return false;
                    }
                    if (radius6 < 10)
                    {
                        errorMessage = "Минимальный радиус: 10 мм.";
                        return false;
                    }
                    x = radius6 / 1000;
                    return true;

                default:
                    errorMessage = "Выбран недопустимый шаг.";
                    return false;
            }
        }

        private void ExecuteStepButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInputs(out double? x, out double? y, out double? z, out string errorMessage))
                {
                    MessageBox.Show(errorMessage);
                    return;
                }

                mainWindow.StepExec(x, y, z);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}");
            }
        }
    }
}