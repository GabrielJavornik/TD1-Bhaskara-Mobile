namespace BhaskaraApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new MainPage()) { Title = "Calculadora de Bhaskara" };
#if WINDOWS
        window.Width = 520;
        window.Height = 900;
        window.MinimumWidth = 360;
        window.MinimumHeight = 600;
#endif
        return window;
    }
}