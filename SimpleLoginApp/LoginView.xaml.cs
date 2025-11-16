using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SimpleLoginApp
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }
        private void OnLoginBtnClicked(object sender, RoutedEventArgs e)
        {
            var passwordEntered = PasswordBox.Password;
            string? envPw = Environment.GetEnvironmentVariable("SimpleLoginApp");
            string login = TextBoxLogin.Text;
            switch (envPw)
            {
                case var pw when pw == passwordEntered && login == "student":
                    TextBoxLogin.Clear();
                    PasswordBox.Clear();
                    MessageBox.Show($"Добро пожаловать, {login}!");
                    break;
                default:
                    MessageBox.Show("Неверные данные");
                    break;
            }
        }
    }
}
