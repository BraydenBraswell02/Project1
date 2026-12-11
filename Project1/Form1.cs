namespace Project1
{
    public partial class Form1 : Form
    {

        public Random random = new();

        public int randomNum;

        public Form1()
        {
            InitializeComponent();

            for (int i = 0; i >= -100; i --) { LowerBoundComboBox.Items.Add(i); }

            LowerBoundComboBox.SelectedItem = 0;

            for (int i = 1; i < 101; i ++) { UpperBoundComboBox.Items.Add(i); }

            UpperBoundComboBox.SelectedItem = 100;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                StreamWriter sw = new(AppDomain.CurrentDomain.BaseDirectory + "..\\..\\..\\SavedGame.txt");

                sw.WriteLine(LowerBoundComboBox.SelectedIndex);
                sw.WriteLine(UpperBoundComboBox.SelectedIndex);

                sw.WriteLine(TotalGuessCountLabel.Text);

                sw.WriteLine(randomNum);

                for (int i = 0; i < PreviousGuessesListBox.Items.Count; i ++)
                {
                    sw.WriteLine(PreviousGuessesListBox.Items[i]);
                }

                sw.Close();
            }
            catch
            {

            }
        }

        private void GuessButton_Click(object sender, EventArgs e)
        {
            if (GuessTextBox.Text == "") { return; }

            try
            {
                int gNum = int.Parse(GuessTextBox.Text.ToString());

                int guessCount = int.Parse(TotalGuessCountLabel.Text.ToString());

                guessCount ++;

                TotalGuessCountLabel.Text = guessCount + "";

                if (gNum < randomNum) { PreviousGuessesListBox.Items.Insert(0, GuessTextBox.Text + " : Higher"); }
                else if (gNum > randomNum) { PreviousGuessesListBox.Items.Insert(0, GuessTextBox.Text + " : Lower"); }
                else
                {
                    PreviousGuessesListBox.Items.Insert(0, GuessTextBox.Text + " : Correct");

                    GuessButton.Enabled = false;
                    GuessTextBox.Enabled = false;
                    SaveButton.Enabled = false;
                    SaveExitButton.Enabled = false;
                    LoadGameButton.Enabled = true;
                }
            }
            catch
            {

            }

            GuessTextBox.Text = "";
        }

        private void StartGameButton_Click(object sender, EventArgs e)
        {
            StartGameButton.Enabled = false;
            SaveButton.Enabled = true;
            SaveExitButton.Enabled = true;
            GuessButton.Enabled = true;
            GuessTextBox.Enabled = true;
            NewGameButton.Enabled = true;

            LowerBoundComboBox.Enabled = false;
            UpperBoundComboBox.Enabled = false;

            randomNum = random.Next(UpperBoundComboBox.SelectedIndex + LowerBoundComboBox.SelectedIndex + 1) - LowerBoundComboBox.SelectedIndex;
        }

        private void LoadGameButton_Click(object sender, EventArgs e)
        {

            StartGameButton.Enabled = false;
            SaveButton.Enabled = true;
            SaveExitButton.Enabled = true;
            GuessButton.Enabled = true;
            GuessTextBox.Enabled = true;

            LowerBoundComboBox.Enabled = false;
            UpperBoundComboBox.Enabled = false;

            PreviousGuessesListBox.Items.Clear();

            try
            {

                StreamReader sr = new(AppDomain.CurrentDomain.BaseDirectory + "..\\..\\..\\SavedGame.txt");

                String line = sr.ReadLine();

                LowerBoundComboBox.SelectedIndex = int.Parse(line);

                line = sr.ReadLine();

                UpperBoundComboBox.SelectedIndex = int.Parse(line);

                line = sr.ReadLine();

                TotalGuessCountLabel.Text = line;

                line = sr.ReadLine();

                randomNum = int.Parse(line);

                line = sr.ReadLine();

                while (line != null)
                {

                    PreviousGuessesListBox.Items.Add(line);

                    line = sr.ReadLine();
                }

                sr.Close();

            }
            catch
            {
            }
        }

        private void SaveExitButton_Click(object sender, EventArgs e)
        {
            try
            {
                StreamWriter sw = new(AppDomain.CurrentDomain.BaseDirectory + "..\\..\\..\\SavedGame.txt");

                sw.WriteLine(LowerBoundComboBox.SelectedIndex);
                sw.WriteLine(UpperBoundComboBox.SelectedIndex);

                sw.WriteLine(TotalGuessCountLabel.Text);

                sw.WriteLine(randomNum);

                for (int i = 0; i < PreviousGuessesListBox.Items.Count; i++)
                {
                    sw.WriteLine(PreviousGuessesListBox.Items[i]);
                }

                sw.Close();
            }
            catch
            {

            }

            System.Environment.Exit(0);
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {

            System.Environment.Exit(0);
        }

        private void NewGameButton_Click(object sender, EventArgs e)
        {
            PreviousGuessesListBox.Items.Clear();

            LoadGameButton.Enabled = false;
            NewGameButton.Enabled = false;
            StartGameButton.Enabled = true;

            LowerBoundComboBox.Enabled = true;
            UpperBoundComboBox.Enabled = true;

            TotalGuessCountLabel.Text = "0";
        }
    }
}