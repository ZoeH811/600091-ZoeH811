using FitnessPlanner.App.Data;
using FitnessPlanner.App.Data.Cloud;
using FitnessPlanner.App.Views;
using System.Diagnostics;

namespace FitnessPlanner.App
{
    /// <summary>
    /// Represents the application entry point and manages initial application window creation.
    /// </summary>
    public partial class App : Application
    {
        private readonly IServiceProvider serviceProvider;

        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();

            this.serviceProvider = serviceProvider;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(serviceProvider.GetRequiredService<StartupPage>());
        }
    }
}