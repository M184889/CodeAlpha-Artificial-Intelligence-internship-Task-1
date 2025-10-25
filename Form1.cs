using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;

namespace TranslatorApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Add available language codes to both ComboBoxes
            comboBox1.Items.AddRange(new string[] { "en", "ur", "fr", "ar", "hi", "es" });
            comboBox2.Items.AddRange(new string[] { "ur", "en", "fr", "ar", "hi", "es" });

            // Set default values
            comboBox1.Text = "en"; // English as default source
            comboBox2.Text = "ur";   // Urdu as default target
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter text to translate.");
                return;
            }

            string fromLang = comboBox1.Text;
            string toLang = comboBox2.Text;

            if (string.IsNullOrEmpty(fromLang) || string.IsNullOrEmpty(toLang))
            {
                MessageBox.Show("Please select both source and target languages.");
                return;
            }

            string inputText = textBox1.Text;
            string translatedText = await TranslateText(inputText, fromLang, toLang);
            textBox2.Text = translatedText;
        }

        private async Task<string> TranslateText(string input, string from, string to)
        {
            // API endpoint (MyMemory free API)
            string url = $"https://api.mymemory.translated.net/get?q={input}&langpair={from}|{to}";

            // Create an HTTP client for sending requests
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // Send request and get response as string
                    string response = await client.GetStringAsync(url);

                    // Convert (parse) JSON response into an object
                    JObject json = JObject.Parse(response);

                    // Extract translated text from the JSON response
                    string translatedText = json["responseData"]["translatedText"].ToString();

                    // Return the translated result
                    return translatedText;
                }
                catch (Exception ex)
                {
                    // Handle any errors and show message
                    MessageBox.Show("Error: " + ex.Message);
                    return "";
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox2.Text))
            {
                Clipboard.SetText(textBox2.Text);
                MessageBox.Show("Copied to clipboard!");
            }
        }
    }
}
