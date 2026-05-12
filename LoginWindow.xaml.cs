using System.Windows;
using VendingFranchiser.ViewModels;

namespace VendingFranchiser.Views
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _viewModel;

        public LoginWindow()
        {
            InitializeComponent();
            _viewModel = new LoginViewModel();
            DataContext = _viewModel;

            _viewModel.LoginSuccessful += (user) =>
            {
                var mainWindow = new MainWindow(user);
                mainWindow.Show();
                this.Close();
            };

            PasswordBox.PasswordChanged += (s, e) =>
            {
                _viewModel.Password = PasswordBox.Password;
            };
        }
    }
}