using Microsoft.Extensions.DependencyInjection;

namespace Calculadora_2013583
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new Calculadora();
        }

        
    }
}