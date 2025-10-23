using System;
using System.Windows.Forms;
// Разрешаем использовать имя Button, чтобы не было конфликта имён
using Button = System.Windows.Forms.Button;

namespace calculatoooor
{
    public partial class Form1 : Form
    {
        // Переменные для хранения первого числа и выбранной операции
        double firstNumber = 0;
        string operation = "";

        public Form1()
        {
            InitializeComponent(); // Инициализация всех элементов формы (создание кнопок, текстбоксов и т.д.)
        }
        // === КНОПКИ ЦИФР ===
        // Этот метод срабатывает, когда пользователь нажимает кнопку с цифрой
        private void NumberButton_Click(object sender, EventArgs e)
        {
            // Получаем кнопку, на которую нажали
            Button button = (Button)sender;
            // Добавляем её текст (цифру) в поле ввода
            textBoxResult.Text += button.Text;
        }
        // === КНОПКИ ОПЕРАЦИЙ (+, -, *, /) ===
        private void OperationButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверяем, чтобы пользователь сначала ввёл число
                if (textBoxResult.Text == "")
                {
                    MessageBox.Show("Введите число перед выбором операции!");
                    return;
                }
                // Преобразуем текст в число и сохраняем как первое число
                firstNumber = double.Parse(textBoxResult.Text);
                // Сохраняем выбранную операцию (+, -, *, /)
                operation = ((Button)sender).Text;
                // Отображаем в "истории" выбранное число и операцию
                textBoxHistory.Text = firstNumber + " " + operation;
                // Очищаем основное поле, чтобы пользователь ввёл второе число
                textBoxResult.Clear();
            }
            catch
            {
                MessageBox.Show("Ошибка ввода числа!");
            }
        }     
        //КНОПКА =
        private void buttonEquals_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверяем, чтобы пользователь ввёл второе число
                if (textBoxResult.Text == "")
                {
                    MessageBox.Show("Введите второе число!");
                    return;
                }
                // Считываем второе число
                double secondNumber = double.Parse(textBoxResult.Text);
                double result = 0;
                //ПРОВЕРКА НА ДЕЛЕНИЕ НА НОЛЬ
                // Если операция деление и одно из чисел равно нулю — ошибка
                if (operation == "/" && (firstNumber == 0 || secondNumber == 0))
                {
                    MessageBox.Show("Ошибка: деление на ноль!");
                    return;
                }
                //ВЫПОЛНЕНИЕ ВЫБРАННОЙ ОПЕРАЦИИ
                switch (operation)
                {
                    case "+": result = firstNumber + secondNumber; break;
                    case "-": result = firstNumber - secondNumber; break;
                    case "*": result = firstNumber * secondNumber; break;
                    case "/": result = firstNumber / secondNumber; break;
                    default:
                        MessageBox.Show("Выберите операцию!");
                        return;
                }

                // Выводим выражение в историю (например: 5 + 2 =)
                textBoxHistory.Text = $"{firstNumber} {operation} {secondNumber} =";

                // Отображаем результат вычисления
                textBoxResult.Text = result.ToString();
            }
            catch
            {
                MessageBox.Show("Ошибка при вычислении!");
            }
        }
        // === КНОПКА "C" (Очистка) ===
        private void buttonClear_Click(object sender, EventArgs e)
        {
            // Очищаем оба текстовых поля
            textBoxResult.Clear();
            textBoxHistory.Clear();

            // Сбрасываем переменные
            firstNumber = 0;
            operation = "";
        }
    }
}
