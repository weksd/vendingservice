using System.Windows;
using VendingFranchiser.Data;

namespace VendingFranchiser
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            AppDbContext.Initialize();
        }
    }
}