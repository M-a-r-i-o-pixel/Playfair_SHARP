namespace Playfair_SHARP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void inputButton_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
        }

        private async void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string inputPath = openFileDialog1.FileName;
            try
            {
                string input = await FileManagement.readFileAsync(inputPath);
                PlayFair.Input = input;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            inputLabel.Text = inputPath;

        }

        private void keyButton_Click(object sender, EventArgs e)
        {
            openFileDialog2.ShowDialog();
        }

        private async void openFileDialog2_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string keyPath = openFileDialog2.FileName;
            try
            {
                string key = await FileManagement.readFileAsync(keyPath);
                PlayFair.Key = key;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            keyLabel.Text = keyPath;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void outputButton_Click(object sender, EventArgs e)
        {
            saveFileDialog1.ShowDialog();
        }

        private void saveFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string outputPath = saveFileDialog1.FileName;
            try
            {
                FileManagement.createFile(outputPath);
                FileManagement.outputIsSet = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            outputLabel.Text = outputPath;
        }

        private void encryptButton_Click(object sender, EventArgs e)
        {
            if(!FileManagement.outputIsSet)
            {
                MessageBox.Show("Output file not set.");
                return;
            }
            try { 
                string outputPath = saveFileDialog1.FileName;
                string output = PlayFair.Encrypt();
                FileManagement.writeFileAsync(outputPath, output);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message);return; }
        }

        private void decryptButton_Click(object sender, EventArgs e)
        {
            if (!FileManagement.outputIsSet) {
                MessageBox.Show("Output file not set.");
                return;
            }
            try
            {
                string outputPath = saveFileDialog1.FileName;
                string output = PlayFair.Decrypt();
                FileManagement.writeFileAsync(outputPath, output);
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
