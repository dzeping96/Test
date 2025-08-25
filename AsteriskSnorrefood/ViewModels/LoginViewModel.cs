using System;
using DevExpress.Mvvm;
using System.Windows.Input;
using DevExpress.Xpf.Core;
using netoaster;
using System.Windows.Navigation;
using AsteriskSnorrefood.Service;
using System.Windows;

namespace AsteriskSnorreFood.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        public MainWindowViewModel ParentModel { get; set; }

        public  User User { get; set; }
        private ICommand _LoginCommand;

      

        public LoginViewModel()
        {
            User = new User();
            User.UserID = Global.NavUserID;
            User.Password = Global.NavUserPassword;
        }

        public ICommand LoginCommand
        {
            get
            {
                return _LoginCommand ?? (_LoginCommand = new CommandHandler(() => Login(), true));
            }
        }

      
        private   ISplashScreenService Wait;
        public virtual bool IsLoading { get; set; } 
        protected void OnIsLoadingChanged()
        {
            if (IsLoading)
                Wait.ShowSplashScreen();
            else
                Wait.HideSplashScreen();
        }
        public void Login()
        {  
            try
            {
                Wait = ServiceContainer.GetService<ISplashScreenService>("WaitIndicatorService");
                IsLoading = true;
                if (string.IsNullOrEmpty(User.UserID))  throw new Exception("Username is required.");
                Common.LoggedInUserName = User.UserID;
                Common.LoggedInUserPassword = User.Password;
                SystemCompanyBiz ObjSystem = new SystemCompanyBiz(Common.LoggedInUserName,Common.LoggedInUserPassword);
                var companies = ObjSystem.GetAllCompanies();
                Global.LoggedInEmployee = this.User.UserID;
                Global.LoggedInPassword = this.User.Password;
                Global.LoggedInTime = DateTime.Now;
                IsLoading = false;
                ParentModel.RefreshWindow(); 
            }
            catch (Exception ex) {
                IsLoading = false;
                DXMessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                //ErrorToaster.Toast(this.ParentModel.View, "Error", ex.Message, position:  ToasterPosition.PrimaryScreenBottomRight, animation: ToasterAnimation.FadeIn, margin: 20.0); 
            } 
        }
    }

    public class CommandHandler : ICommand
    {
        private Action _action;
        private bool _canExecute;
        public CommandHandler(Action action, bool canExecute)
        {
            _action = action;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute;
        }

        public event EventHandler CanExecuteChanged;

        public void Execute(object parameter)
        {
            _action();
        }
    }
}