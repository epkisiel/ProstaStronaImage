namespace ProstaStronaImage
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            Image imageLocal = new Image { 
                Source = ImageSource.FromFile("dotnet_bot.png") ,
                HeightRequest=200,
                Aspect=Aspect.AspectFit,
                HorizontalOptions=LayoutOptions.Center
            };

            Image imageUri = new Image { 
                Source = ImageSource.FromUri(new Uri("https://aka.ms/campus.jpg")),
            };
            imageUri.Loaded += Image_Loaded;
            
        }

        private void ImageButton_Clicked(object sender, EventArgs e)
        {
            /**************************************
            nazwa funkcji: ImageButton_Clicked
            opis funkcji: zmienia tryb skalowania obrazu i wyświetla jego wartość w Label
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            **************************************/

            if (imageButton.Aspect ==Aspect.AspectFit)
            {
                imageButton.Aspect = Aspect.AspectFill;
                aspectLabel.Text = "Aktualny tryb skalowania: AspectFill";
            }
            else if (imageButton.Aspect == Aspect.AspectFill)
            {
                imageButton.Aspect = Aspect.Fill;
                aspectLabel.Text = "Aktualny tryb skalowania: Fill";
            }
            else if (imageButton.Aspect ==Aspect.Fill)
            {
                imageButton.Aspect = Aspect.AspectFit;
                aspectLabel.Text = "Aktualny tryb skalowania: AspectFit";
            }
        }

        private void Image_Loaded(object sender, EventArgs e)
        {
            /**************************************
            nazwa funkcji: Image_Loaded
            opis funkcji: zmienai napis kontrolki LoadingLabel
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            **************************************/

            LoadingLabel.Text = "Stan ładowania obrazu zdalnego: załadowany";
        }
    }
}
