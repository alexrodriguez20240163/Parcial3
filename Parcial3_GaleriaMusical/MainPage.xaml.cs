namespace Parcial3_GaleriaMusical
{
    public partial class MainPage : ContentPage
    {
     

        public MainPage()
        {
            InitializeComponent();

            // Conectar MediaElement con ViewModel
            ViewModel.SetMediaElement(MediaPlayer);
        }

    
    }
}
