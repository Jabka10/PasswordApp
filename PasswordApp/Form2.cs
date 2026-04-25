using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace PasswordApp
{
    public partial class LoginForm : Form
    {
        // Используем общую базу данных пользователей из UserDatabase
        private Dictionary<string, string> users => UserDatabase.UserLogins;
        private Dictionary<string, string> userRoles => UserDatabase.UserRoles;
        private Image _mainImage = null;
        private Image _errorImage = null;

        public string LoggedInUser { get; private set; }
        public string UserRole { get; private set; }

        public LoginForm()
        {
            InitializeComponent();

            // Загружаем картинки
            LoadImages();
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
                    _mainImage = Image.FromFile(mainImagePath);
                    pictureBoxMain.Image = _mainImage;
                    pictureBoxMain.Visible = true;
                    pictureBoxError.Visible = false;
                }
                else
                {
                    // Если картинки нет, создаем заглушку
                    _mainImage = new Bitmap(150, 150);
                    using (Graphics g = Graphics.FromImage(_mainImage))
                    {
                        g.Clear(Color.LightBlue);
                        g.DrawString("Login", new Font("Arial", 16), Brushes.DarkBlue, new PointF(40, 60));
                    }
                    pictureBoxMain.Image = _mainImage;
                    pictureBoxMain.Visible = true;
                    pictureBoxError.Visible = false;
                }

                // Загружаем картинку ошибки
                string errorImagePath = Path.Combine(imagePath, "error.png");
                if (File.Exists(errorImagePath))
                {
                    _errorImage = Image.FromFile(errorImagePath);
                }
                else
                {
                    // Если картинки нет, создаем заглушку
                    _errorImage = new Bitmap(150, 150);
                    using (Graphics g = Graphics.FromImage(_errorImage))
                    {
                        g.Clear(Color.LightCoral);
                        g.DrawString("Error!", new Font("Arial", 16), Brushes.DarkRed, new PointF(35, 60));
                    }
                }

                // Показываем основную картинку, ошибку скрываем
                pictureBoxMain.Visible = true;
                pictureBoxError.Visible = false;
            }
            catch (Exception ex)
            {
                // Если картинки не загрузились, создаем заглушки
                _mainImage = new Bitmap(150, 150);
                _errorImage = new Bitmap(150, 150);
                
                using (Graphics g = Graphics.FromImage(_mainImage))
                {
                    g.Clear(Color.LightBlue);
                    g.DrawString("Login", new Font("Arial", 16), Brushes.DarkBlue, new PointF(40, 60));
                }
                
                using (Graphics g = Graphics.FromImage(_errorImage))
                {
                    g.Clear(Color.LightCoral);
                    g.DrawString("Error!", new Font("Arial", 16), Brushes.DarkRed, new PointF(35, 60));
                }
                
                pictureBoxMain.Image = _mainImage;
                pictureBoxMain.Visible = true;
                pictureBoxError.Visible = false;
                
                Console.WriteLine("Ошибка загрузки картинок: " + ex.Message);
            }
        }

        // Обработчик кнопки входа
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Сбрасываем картинки
            pictureBoxMain.Visible = true;
            pictureBoxError.Visible = false;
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
            pictureBoxMain.Visible = false;
            pictureBoxError.Image = _errorImage;
            pictureBoxError.Visible = true;
        }

        // При изменении текста в поле логина
        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            pictureBoxMain.Visible = true;
            pictureBoxError.Visible = false;
            lblError.Text = "";
        }

        // При изменении текста в поле пароля
        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            pictureBoxMain.Visible = true;
            pictureBoxError.Visible = false;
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
            // Пустой обработчик для pictureBoxError
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _mainImage?.Dispose();
                _errorImage?.Dispose();
                components?.Dispose();
            }
            base.Dispose(disposing);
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