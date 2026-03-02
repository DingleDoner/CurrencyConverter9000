using Newtonsoft.Json.Linq;
using System.Net;
using System.Runtime.InteropServices.JavaScript;
using System.Security.Policy;




namespace CurrencyConverter2ndTry
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private double GetExchangeRate(string fromCurrency, string toCurrency)
        {
            string url = "https://v6.exchangerate-api.com/v6/f1e2557d18a24fcfccf1e0d8/latest/USD";
            string json;
            using (WebClient webClient = new WebClient())
            {
                json = webClient.DownloadString(url);
            }

            var data = JObject.Parse(json);

            double fromCurrencyRate = (double)data["conversion_rates"][fromCurrency];
            double toCurrencyRate = (double)data["conversion_rates"][toCurrency];

            double rate = toCurrencyRate / fromCurrencyRate;

            return rate;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void OnConvertButtonClick(object sender, EventArgs e)
        {
            string fromCurrency = FromCurrencyBox.Text.ToString();
            string toCurrency = ToCurrencyBox.Text.ToString();

            double amount;

            if (!double.TryParse(AmountToConvert.Text, out amount))
            {
                MessageBox.Show("Please enter the correct info or else your house will be obliterated!!!", "AHTUNG!!!", MessageBoxButtons.OK);
                return;
            }

            double exchangeRate = GetExchangeRate(fromCurrency, toCurrency);
            double conversionResult = exchangeRate * amount;

            ToCurrencyRateLabel.Text = $"1 {fromCurrency} = {exchangeRate.ToString("F2")} {toCurrency}";
            ResultLabel.Text = conversionResult.ToString("F2");



        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
