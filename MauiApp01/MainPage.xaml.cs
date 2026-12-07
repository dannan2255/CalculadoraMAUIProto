namespace MauiApp01
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        { 
            count++;

            if (count == 1)
                cmdOk.Text = $"Clicked {count} time";
            else
                cmdOk.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(cmdOk.Text);
        }

        private void cmdImagen_Clicked(object sender, EventArgs e)
        {
        }

        private void swRecordarUauario_Toggled(object sender, ToggledEventArgs e)
        {
        }

        private void RadioButton_ChekedChanged(object sender, CheckedChangedEventArgs e)
        {
        }
    }
}
