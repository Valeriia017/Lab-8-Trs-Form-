using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_8__Trs_Form_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            // Очищуємо список, як ми очищували екран консолі
            listBox1.Items.Clear();
            button1.Enabled = false;

            listBox1.Items.Add("Запуск задач на швидкість...");

            // Створюємо задачі (ідентично консольному коду)
            Task<string> t1 = DoWorkAsync(1, 3000, "Сервер А");
            Task<string> t2 = DoWorkAsync(2, 1000, "Сервер Б");
            Task<string> t3 = DoWorkAsync(3, 2000, "Сервер В");

            var allTasks = new List<Task<string>> { t1, t2, t3 };

            // Виводимо інформацію про запуск кожної задачі (як у консолі)
            listBox1.Items.Add($"Задача 1 (Сервер А) запущена. Час очікування: 3000мс");
            listBox1.Items.Add($"Задача 2 (Сервер Б) запущена. Час очікування: 1000мс");
            listBox1.Items.Add($"Задача 3 (Сервер В) запущена. Час очікування: 2000мс");
            listBox1.Items.Add("Очікуємо завершення будь-якої задачі з групи...");

            try
            {
                // Чекаємо лише на першу задачу (Варіант 8)
                Task<string> finishedTask = await Task.WhenAny(allTasks);
                string result = await finishedTask;

                // Виводимо результат
                listBox1.Items.Add("");
                listBox1.Items.Add($"РЕАКЦІЯ: {result} була виконана першою!");
            }
            catch (Exception ex)
            {
                listBox1.Items.Add($"Виникла помилка: {ex.Message}");
            }
            finally
            {
                button1.Enabled = true;
                listBox1.Items.Add("");
                listBox1.Items.Add("Робота завершена.");
            }
        }

        // Асинхронний метод імітації роботи
        static async Task<string> DoWorkAsync(int id, int delay, string name)
        {
            await Task.Delay(delay);
            return $"Задача {id} ({name})";
        }
    }
}
