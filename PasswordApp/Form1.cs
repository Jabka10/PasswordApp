using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PasswordApp
{
    public partial class Form1 : Form
    {
        private bool _isGenerating = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Берём пароль из TextBox
            string password = textBox2.Text;

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль для проверки!",
                               "Предупреждение",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Warning);
                return;
            }

            // Проверяем соответствие выбранным критериям (без изменения чекбоксов)
            CheckPasswordAgainstCriteria(password);

            // Оценка защищенности пароля (без изменения чекбоксов)
            EvaluatePasswordStrength(password);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                _isGenerating = true; // Включаем режим генерации

                // Берём длину пароля из numericUpDown1
                int length = (int)numericUpDown1.Value;

                // Генерируем пароль с учетом выбранных критериев
                string password = GeneratePasswordWithCriteria(length);

                // Вставляем пароль в TextBox
                textBox2.Text = password;

                // Сразу вызываем проверку
                CheckPassword(password);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка генерации пароля: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isGenerating = false; // Выключаем режим генерации
            }
        }

        private string GeneratePasswordWithCriteria(int length)
        {
            // Собираем доступные символы на основе выбранных критериев
            string availableChars = "";

            // Проверяем, выбран ли хотя бы один критерий
            bool anyCriteriaSelected = checkBoxLatin.Checked || checkBoxRussian.Checked ||
                                       checkBoxDigits.Checked || checkBoxSpecial.Checked;

            if (!anyCriteriaSelected)
            {
                throw new Exception("Выберите хотя бы один критерий для генерации пароля!");
            }

            // Подсчитываем количество выбранных категорий (без учета регистра)
            int selectedCategories = 0;
            if (checkBoxLatin.Checked) selectedCategories++;
            if (checkBoxRussian.Checked) selectedCategories++;
            if (checkBoxDigits.Checked) selectedCategories++;
            if (checkBoxSpecial.Checked) selectedCategories++;

            // ПРОВЕРКА: длина пароля не может быть меньше количества выбранных категорий
            if (length < selectedCategories)
            {
                throw new Exception($"Превышено количество параметров для такой длины пароля. Установите другую длину пароля от {selectedCategories} и более");
            }

            // Добавляем символы в зависимости от выбранных критериев
            if (checkBoxLatin.Checked)
            {
                if (checkBoxLowercase.Checked)
                    availableChars += "abcdefghijklmnopqrstuvwxyz";
                if (checkBoxUppercase.Checked)
                    availableChars += "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                if (!checkBoxLowercase.Checked && !checkBoxUppercase.Checked)
                    availableChars += "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
            }

            if (checkBoxRussian.Checked)
            {
                if (checkBoxLowercase.Checked)
                    availableChars += "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
                if (checkBoxUppercase.Checked)
                    availableChars += "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
                if (!checkBoxLowercase.Checked && !checkBoxUppercase.Checked)
                    availableChars += "абвгдеёжзийклмнопрстуфхцчшщъыьэюяАБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
            }

            if (checkBoxDigits.Checked)
                availableChars += "0123456789";

            if (checkBoxSpecial.Checked)
                availableChars += "!@#$%^&*()_+-=[]{};:,.<>?";

            // Удаляем возможные дубликаты символов
            availableChars = new string(availableChars.Distinct().ToArray());

            if (string.IsNullOrEmpty(availableChars))
            {
                throw new Exception("Не удалось сформировать набор символов для генерации!");
            }

            // ПРОВЕРКА: если требуется уникальность, длина пароля не может превышать количество доступных символов
            bool uniqueRequired = checkBoxUnique.Checked;
            if (uniqueRequired && length > availableChars.Length)
            {
                throw new Exception($"При выбранной уникальности символов максимальная длина пароля = {availableChars.Length} (количество доступных уникальных символов)");
            }

            Random rand = new Random();
            StringBuilder password = new StringBuilder();
            int maxAttempts = 1000; // Защита от бесконечного цикла
            int attempts = 0;

            // Генерируем пароль
            while (password.Length < length && attempts < maxAttempts)
            {
                char nextChar = availableChars[rand.Next(availableChars.Length)];

                // Если требуется уникальность, проверяем, нет ли уже такого символа
                if (uniqueRequired)
                {
                    if (!password.ToString().Contains(nextChar))
                    {
                        password.Append(nextChar);
                    }
                }
                else
                {
                    password.Append(nextChar);
                }

                attempts++;
            }

            // Если не удалось собрать пароль нужной длины из-за требования уникальности
            if (password.Length < length && uniqueRequired)
            {
                // Пробуем без уникальности
                password.Clear();
                for (int i = 0; i < length; i++)
                {
                    password.Append(availableChars[rand.Next(availableChars.Length)]);
                }
            }

            return password.ToString();
        }

        private void CheckPassword(string password)
        {
            int requiredLength;
            if (!int.TryParse(numericUpDown1.Text, out requiredLength))
            {
                requiredLength = password.Length;
            }

            // Проверяем все критерии
            bool hasLatin = Regex.IsMatch(password, "[A-Za-z]"); // Латинские буквы
            bool hasRussian = Regex.IsMatch(password, "[А-Яа-я]"); // Русские буквы
            bool hasLowercase = Regex.IsMatch(password, "[a-zа-я]"); // Строчные буквы
            bool hasUppercase = Regex.IsMatch(password, "[A-ZА-Я]"); // Заглавные буквы
            bool hasDigits = Regex.IsMatch(password, "[0-9]"); // Цифры
            bool hasSpecial = Regex.IsMatch(password, "[!@#$%^&*(),.?\":{}|<>]"); // Спецсимволы
            bool hasUnique = password.Distinct().Count() == password.Length; // Уникальность символов
            bool hasCorrectLength = password.Length == requiredLength; // Длина

            // В режиме проверки (не генерации) - обновляем чекбоксы
            if (!_isGenerating)
            {
                // Обновляем чекбоксы в соответствии с тем, что есть в пароле
                checkBoxLatin.Checked = hasLatin;
                checkBoxRussian.Checked = hasRussian;
                checkBoxLowercase.Checked = hasLowercase;
                checkBoxUppercase.Checked = hasUppercase;
                checkBoxDigits.Checked = hasDigits;
                checkBoxSpecial.Checked = hasSpecial;
                checkBoxUnique.Checked = hasUnique;
            }
            // В режиме генерации - НЕ меняем чекбоксы (они остаются такими, как выбрал пользователь)

            // Подсчитываем количество выполненных критериев (для оценки защищенности)
            int criteriaCount = 0;
            if (hasLatin) criteriaCount++;
            if (hasRussian) criteriaCount++;
            if (hasLowercase) criteriaCount++;
            if (hasUppercase) criteriaCount++;
            if (hasDigits) criteriaCount++;
            if (hasSpecial) criteriaCount++;
            if (hasUnique) criteriaCount++;
            if (hasCorrectLength) criteriaCount++;

            try
            {
                // Очищаем предыдущее изображение, если есть
                if (pictureBox1.Image != null)
                {
                    pictureBox1.Image.Dispose();
                    pictureBox1.Image = null;
                }

                string goodImagePath = @"C:\Users\anohina_sa\Pictures\good_password.png";
                string badImagePath = @"C:\Users\anohina_sa\Pictures\bad_password.png";

                // Проверяем существование файлов
                bool goodExists = System.IO.File.Exists(goodImagePath);
                bool badExists = System.IO.File.Exists(badImagePath);

                if (criteriaCount > 4)
                {
                    // Пароль хорошо защищен
                    if (goodExists)
                    {
                        pictureBox1.Image = Image.FromFile(goodImagePath);
                        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    }

                    textBox3.Text = "Пароль хорошо защищенный :)";
                    textBox3.ForeColor = System.Drawing.Color.Black;
                    textBox3.BackColor = System.Drawing.Color.DarkSeaGreen;
                }
                else
                {
                    // Пароль плохо защищен
                    if (badExists)
                    {
                        pictureBox1.Image = Image.FromFile(badImagePath);
                        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    }

                    textBox3.Text = "Пароль плохо защищенный :(";
                    textBox3.ForeColor = System.Drawing.Color.Black;
                    textBox3.BackColor = System.Drawing.Color.IndianRed;
                }

                textBox3.TextAlign = HorizontalAlignment.Center;
                textBox3.Font = new Font(textBox3.Font, FontStyle.Regular);
                textBox3.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки картинки: {ex.Message}");
            }
        }
        // Метод для создания простой картинки, если файл не найден
        private void EvaluatePasswordStrength(string password)
        {
            int requiredLength;
            if (!int.TryParse(numericUpDown1.Text, out requiredLength))
            {
                requiredLength = password.Length;
            }

            // Проверяем все критерии
            bool hasLatin = Regex.IsMatch(password, "[A-Za-z]");
            bool hasRussian = Regex.IsMatch(password, "[А-Яа-я]");
            bool hasLowercase = Regex.IsMatch(password, "[a-zа-я]");
            bool hasUppercase = Regex.IsMatch(password, "[A-ZА-Я]");
            bool hasDigits = Regex.IsMatch(password, "[0-9]");
            bool hasSpecial = Regex.IsMatch(password, "[!@#$%^&*(),.?\":{}|<>]");
            bool hasUnique = password.Distinct().Count() == password.Length;
            bool hasCorrectLength = password.Length == requiredLength;

            // Подсчитываем количество выполненных критериев
            int criteriaCount = 0;
            if (hasLatin) criteriaCount++;
            if (hasRussian) criteriaCount++;
            if (hasLowercase) criteriaCount++;
            if (hasUppercase) criteriaCount++;
            if (hasDigits) criteriaCount++;
            if (hasSpecial) criteriaCount++;
            if (hasUnique) criteriaCount++;
            if (hasCorrectLength) criteriaCount++;

            try
            {
                // Очищаем предыдущее изображение, если есть
                if (pictureBox1.Image != null)
                {
                    pictureBox1.Image.Dispose();
                    pictureBox1.Image = null;
                }

                string goodImagePath = @"C:\Users\anohina_sa\Pictures\good_password.png";
                string badImagePath = @"C:\Users\anohina_sa\Pictures\bad_password.png";

                // Проверяем существование файлов
                bool goodExists = System.IO.File.Exists(goodImagePath);
                bool badExists = System.IO.File.Exists(badImagePath);

                if (criteriaCount > 4)
                {
                    // Пароль хорошо защищен
                    if (goodExists)
                    {
                        pictureBox1.Image = Image.FromFile(goodImagePath);
                        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    }

                    textBox3.Text = "Пароль хорошо защищенный :)";
                    textBox3.ForeColor = System.Drawing.Color.Black;
                    textBox3.BackColor = System.Drawing.Color.DarkSeaGreen;
                }
                else
                {
                    // Пароль плохо защищен
                    if (badExists)
                    {
                        pictureBox1.Image = Image.FromFile(badImagePath);
                        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    }

                    textBox3.Text = "Пароль плохо защищенный :(";
                    textBox3.ForeColor = System.Drawing.Color.Black;
                    textBox3.BackColor = System.Drawing.Color.IndianRed;
                }

                textBox3.TextAlign = HorizontalAlignment.Center;
                textBox3.Font = new Font(textBox3.Font, FontStyle.Regular);
                textBox3.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки картинки: {ex.Message}");
            }
        }
        // Метод для проверки соответствия пароля выбранным критериям
        private bool CheckPasswordAgainstCriteria(string password)
        {
            // Проверяем каждый выбранный критерий
            bool allCriteriaMet = true;
            string missingCriteria = "";

            // Проверка латинских букв
            if (checkBoxLatin.Checked && !Regex.IsMatch(password, "[A-Za-z]"))
            {
                allCriteriaMet = false;
                missingCriteria += "• Латинские буквы\n";
            }

            // Проверка русских букв
            if (checkBoxRussian.Checked && !Regex.IsMatch(password, "[А-Яа-я]"))
            {
                allCriteriaMet = false;
                missingCriteria += "• Русские буквы\n";
            }

            // Проверка строчных букв
            if (checkBoxLowercase.Checked && !Regex.IsMatch(password, "[a-zа-я]"))
            {
                allCriteriaMet = false;
                missingCriteria += "• Строчные буквы\n";
            }

            // Проверка заглавных букв
            if (checkBoxUppercase.Checked && !Regex.IsMatch(password, "[A-ZА-Я]"))
            {
                allCriteriaMet = false;
                missingCriteria += "• Заглавные буквы\n";
            }

            // Проверка цифр
            if (checkBoxDigits.Checked && !Regex.IsMatch(password, "[0-9]"))
            {
                allCriteriaMet = false;
                missingCriteria += "• Цифры\n";
            }

            // Проверка спецсимволов
            if (checkBoxSpecial.Checked && !Regex.IsMatch(password, "[!@#$%^&*(),.?\":{}|<>]"))
            {
                allCriteriaMet = false;
                missingCriteria += "• Спецсимволы\n";
            }

            // Проверка уникальности
            if (checkBoxUnique.Checked && password.Distinct().Count() != password.Length)
            {
                allCriteriaMet = false;
                missingCriteria += "• Уникальные символы (без повторов)\n";
            }

            // Проверка длины
            int requiredLength;
            if (int.TryParse(numericUpDown1.Text, out requiredLength))
            {
                if (password.Length != requiredLength)
                {
                    allCriteriaMet = false;
                    missingCriteria += $"• Длина пароля {requiredLength} символов (текущая длина: {password.Length})\n";
                }
            }

            // Показываем сообщение
            if (allCriteriaMet)
            {
                MessageBox.Show("✓ Пароль соответствует всем выбранным критериям!",
                               "Успех",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"✗ Пароль НЕ соответствует следующим критериям:\n\n{missingCriteria}",
                               "Несоответствие критериям",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Warning);
            }

            return allCriteriaMet;
        }

        // Добавленный обработчик для клика по pictureBox1
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Можно добавить информационное сообщение
            if (textBox3.Text.Contains("хорошо"))
            {
                MessageBox.Show("Пароль надежный! Так держать!", "Информация");
            }
            else
            {
                MessageBox.Show("Пароль ненадежный. Используйте больше критериев!", "Информация");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Устанавливаем начальные значения
            numericUpDown1.Value = 8; // Длина пароля по умолчанию (не 0!)
            textBox3.ReadOnly = true; // Текстбокс только для чтения

            // Устанавливаем начальные значения чекбоксов - ВСЕ ПУСТЫЕ!
            checkBoxLatin.Checked = false;
            checkBoxRussian.Checked = false;
            checkBoxLowercase.Checked = false;
            checkBoxUppercase.Checked = false;
            checkBoxDigits.Checked = false;
            checkBoxSpecial.Checked = false;
            checkBoxUnique.Checked = false;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}