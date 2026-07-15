using Microsoft.Extensions.DependencyInjection;

namespace StackLayoutEjemplo20135783
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            
            MainPage = new stacklayoutpage();
        }

       
    }
}