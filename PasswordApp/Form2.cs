using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace PasswordApp
{
    public partial class LoginForm : Form
    {
        // База пользователей (админ создается автоматически)
        private Dictionary<string, string> users = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private Dictionary<string, string> userRoles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public string LoggedInUser { get; private set; }
        public string UserRole { get; private set; }

        public LoginForm()
        {
            InitializeComponent();

            // Создаем админа при запуске
            CreateAdminUser();

            // Загружаем картинки
            LoadImages();
        }

        // Создание администратора
        private void CreateAdminUser()
        {
            // Добавляем админа в базу
            if (!users.ContainsKey("admin"))
            {
                users.Add("admin", "admin123");
                userRoles.Add("admin", "Admin");
            }

            // Можно добавить и обычного пользователя для теста
            if (!users.ContainsKey("user"))
            {
                users.Add("user", "user123");
                userRoles.Add("user", "User");
            }
        }

        // Загрузка картинок
        private void LoadImages()
        {
            try
            {
                string imagePath = Path.Combine(Application.StartupPath, "Images");

                // Загружаем основную картинку
                string mainImagePath = Path.Combine(imagePath, "login.png");
                if (File.Exists(mainImagePath))
                {
                    
                }

                // Загружаем картинку ошибки
                string errorImagePath = Path.Combine(imagePath, "error.png");
                if (File.Exists(errorImagePath))
                {
                    
                }

                // Показываем основную картинку, ошибку скрываем
               
            }
            catch (Exception ex)
            {
                // Если картинки не загрузились, просто скрываем их
               
                Console.WriteLine("Ошибка загрузки картинок: " + ex.Message);
            }
        }

        // Обработчик кнопки входа
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Сбрасываем картинки
           
            lblError.Text = "";

            // Проверка на пустые поля
            if (string.IsNullOrEmpty(username))
            {
                lblError.Text = "Введите логин";
                ShowErrorImage();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                lblError.Text = "Введите пароль";
                ShowErrorImage();
                return;
            }

            // Проверка существования пользователя
            if (!users.ContainsKey(username))
            {
                lblError.Text = "Пользователь не найден";
                ShowErrorImage();
                return;
            }

            // Проверка пароля
            if (users[username] != password)
            {
                lblError.Text = "Неверный пароль";
                ShowErrorImage();
                return;
            }

            // Успешный вход
            LoggedInUser = username;
            UserRole = userRoles[username];

            // Показываем сообщение о успешном входе
            MessageBox.Show($"Добро пожаловать, {username}!\nВаша роль: {UserRole}",
                "Успешный вход",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Закрываем форму с успешным результатом
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Показ картинки ошибки
        private void ShowErrorImage()
        {
            
        }

        // При изменении текста в поле логина
        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            
            lblError.Text = "";
        }

        // При изменении текста в поле пароля
        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
           
            lblError.Text = "";
        }

        // При нажатии Enter в поле пароля
        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin.PerformClick();
            }
        }
        private void btnForgotPassword_Click(object sender, EventArgs e)
        {
            // Создаем и показываем форму восстановления пароля
            Form3 forgotForm = new Form3();
            forgotForm.ShowDialog();
        }

        // При нажатии Enter в поле логина
        private void txtUsername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtPassword.Focus();
            }
        }

        private void pictureBoxError_Click(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click_Click(object sender, EventArgs e)
        {
            using (var registerForm = new Form4())
            {
                registerForm.ShowDialog();
            }
        }
    }
}