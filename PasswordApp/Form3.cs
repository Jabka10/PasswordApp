using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace PasswordApp
{
    public partial class Form3 : Form
    {
        // База данных пользователей (телефон -> пароль)
        private Dictionary<string, string> userPhones = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "+7 (999) 123-45-67", "admin123" },
            { "+7 (999) 765-43-21", "user123" }
        };

        private string _enteredPhone = "";
        private string _generatedCode = "";

        public Form3()
        {
            InitializeComponent();
        }

        // Загрузка GIF-анимации
        


        // Генерация случайного кода
        private string GenerateCode()
        {
            Random rand = new Random();
            return rand.Next(100000, 999999).ToString();
        }

        // КНОПКА 1: Отправить код подтверждения
        private void btnSendCode_Click(object sender, EventArgs e)
        {
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Введите номер телефона", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!userPhones.ContainsKey(phone))
            {
                MessageBox.Show("Номер телефона не найден в системе", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _enteredPhone = phone;
            _generatedCode = GenerateCode();

            MessageBox.Show($"Код подтверждения: {_generatedCode}\n\nВведите его в поле ниже.",
                "Код отправлен", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtCode.Enabled = true;
            btnVerifyCode.Enabled = true;

            lblStatus.Text = "Код отправлен! Проверьте сообщение.";
            lblStatus.ForeColor = Color.Green;
        }

        // КНОПКА 2: Проверить код
        private void btnVerifyCode_Click(object sender, EventArgs e)
        {
            string enteredCode = txtCode.Text.Trim();

            if (string.IsNullOrEmpty(enteredCode))
            {
                MessageBox.Show("Введите код подтверждения", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (enteredCode != _generatedCode)
            {
                MessageBox.Show("Неверный код подтверждения!\nПопробуйте еще раз или запросите новый код.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                lblStatus.Text = "Неверный код! Попробуйте снова.";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            MessageBox.Show("Код подтвержден!\nТеперь введите новый пароль.",
                "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtNewPassword.Enabled = true;
            txtConfirmPassword.Enabled = true;
            btnSavePassword.Enabled = true;

            lblStatus.Text = "Код верный! Введите новый пароль.";
            lblStatus.ForeColor = Color.Green;
        }

        // КНОПКА 3: Сохранить новый пароль
        private void btnSavePassword_Click(object sender, EventArgs e)
        {
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("Введите новый пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Подтвердите пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают!\nПопробуйте еще раз.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                lblStatus.Text = "Пароли не совпадают!";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            // Сохраняем новый пароль
            userPhones[_enteredPhone] = newPassword;

            MessageBox.Show("Пароль успешно изменен!\nТеперь вы можете войти с новым паролем.",
                "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Сброс при изменении телефона
        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
            txtCode.Text = "";
            txtNewPassword.Text = "";
            txtConfirmPassword.Text = "";

            txtCode.Enabled = false;
            txtNewPassword.Enabled = false;
            txtConfirmPassword.Enabled = false;

            btnVerifyCode.Enabled = false;
            btnSavePassword.Enabled = false;

            lblStatus.Text = "";
        }

    }
}