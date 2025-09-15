namespace Hotel0911
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();
        }
        private void onDateSelected1(object sender, EventArgs e)
        {
            DateTime data = dpDate1.Date;
            //lblData.Text = data.ToString("yyyy/MM/dd");
        }
        private void onDateSelected2(object sender, EventArgs e)
        {
            DateTime data = dpDate2.Date;
            //lblData.Text = data.ToString("yyyy/MM/dd");
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            string miejwyl = mw.Text;           
            string miejprzy = mp.Text;
            string pas = num.Text;
            wynik.Text = "Miejsce wylotu: " + miejwyl + " data wylotu: " + dpDate1.Date + " miejsce przylotu: " + miejprzy + " data odlotu: " + dpDate2.Date+ " liczba pasarzerow: "+pas ;

        }
    }
}
