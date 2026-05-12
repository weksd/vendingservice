using System;
using System.Windows.Input;
using VendingFranchiser.Services;

namespace VendingFranchiser.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService = new();
        private string _email;
        private string _password;
        private string _errorMessage;

        public event Action<Models.User> LoginSuccessful;

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(Login);
        }

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand LoginCommand { get; }

        private void Login()
        {
            ErrorMessage = "";
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Введите email и пароль";
                return;
            }

            var user = _authService.Login(Email, Password);
            if (user == null)
            {
                ErrorMessage = "Неверный email или пароль";
                return;
            }

            LoginSuccessful?.Invoke(user);
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter) => _canExecute?.Invoke() ?? true;
        public void Execute(object parameter) => _execute();
    }
}