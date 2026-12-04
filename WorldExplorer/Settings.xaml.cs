namespace WorldExplorer;

public partial class Settings : ContentPage
{
	public Settings()
	{
		InitializeComponent();
	}

    private void DarkMode_Toggled(object sender, ToggledEventArgs e)
    {
        if(DarkModeSwitch.IsToggled == true)
            Application.Current.UserAppTheme = AppTheme.Dark;
        else
            Application.Current.UserAppTheme = AppTheme.Light;
    }
}