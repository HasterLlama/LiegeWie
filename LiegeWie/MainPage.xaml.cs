namespace LiegeWie
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        private void Oblicz(object senders, EventArgs e)
        {
            bool kmok = double.TryParse(kmentry.Text, out double km);
            bool paliwook = double.TryParse(lentry.Text, out double l);
            bool koztok = double.TryParse(koztentry.Text, out double kozt);
            bool ileok = double.TryParse(ileentry.Text, out double ile);

            if (!kmok || !paliwook || !koztok) 
            {
                DisplayAlertAsync("Błąd", "wproadź poprawno wartości", "OK");
                return;
            }

            double spalanie = (ile * 100) / km;
            double podruz = (km * spalanie) / 100 * kozt;

            spalanielabel.Text = $"Spalanie na 100km: {spalanie:F2} l/100km";
            podruzlabel.Text = $"Koszt podrurzy: {podruz:F2} PLN";
        }
    }
}
