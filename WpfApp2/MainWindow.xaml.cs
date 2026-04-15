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

namespace WpfApp2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private DBAvEntities db = new DBAvEntities();

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (txtLogin.Text == "" || txtPassword.Password == "")
            {
                MessageBox.Show("Введите логин и пароль");
            }
            else
            {
                var user = db.User.FirstOrDefault(
                    item => item.login == txtLogin.Text);
                if (user != null)
                {
                    if (txtPassword.Password == user.password)
                    {
                        if (user.isBlocked == false)
                        {
                            MessageBox.Show("Вы авторизировались");
                        }
                        else
                        {
                            MessageBox.Show("Вы заблокированы");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Введите верный пароль");
                        user.count++;
                        db.SaveChanges();
                        if (user.count >= 2)
                        {
                            user.isBlocked = true;
                            db.SaveChanges();
                            MessageBox.Show("Вы заблокированы");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Введите верный логин");
                }
            }
        }
    }
}
