using System;
using System.Windows.Input;
using VendingFranchiser.Models;

namespace VendingFranchiser.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private User _currentUser;
        private object _currentView;
        private string _pageTitle;
        private string _dateTime;

        public MainViewModel(User user)
        {
            CurrentUser = user;
            PageTitle = "Главная";
            UpdateDateTime();
        }

        public User CurrentUser
        {
            get => _currentUser;
            set => SetProperty(ref _currentUser, value);
        }

        public object CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public string PageTitle
        {
            get => _pageTitle;
            set => SetProperty(ref _pageTitle, value);
        }

        public string DateTime
        {
            get => _dateTime;
            set => SetProperty(ref _dateTime, value);
        }

        public void UpdateDateTime()
        {
            DateTime = System.DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }
    }
}