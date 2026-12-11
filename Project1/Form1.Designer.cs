namespace Project1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            GuessButton = new Button();
            ActionsLabel = new Label();
            PreviousGuessesListBox = new ListBox();
            LowerBoundComboBox = new ComboBox();
            PreviousGuessesLabel = new Label();
            SaveButton = new Button();
            GuessTextBox = new TextBox();
            UpperBoundComboBox = new ComboBox();
            SaveExitButton = new Button();
            NewGameButton = new Button();
            LowerBoundLabel = new Label();
            UpperBoundLabel = new Label();
            StartGameButton = new Button();
            LoadGameButton = new Button();
            ExitButton = new Button();
            TotalGuessesLabel = new Label();
            TotalGuessCountLabel = new Label();
            SuspendLayout();
            // 
            // GuessButton
            // 
            GuessButton.Enabled = false;
            GuessButton.Location = new Point(74, 167);
            GuessButton.Name = "GuessButton";
            GuessButton.Size = new Size(47, 23);
            GuessButton.TabIndex = 0;
            GuessButton.Text = "Guess";
            GuessButton.UseVisualStyleBackColor = true;
            GuessButton.Click += GuessButton_Click;
            // 
            // ActionsLabel
            // 
            ActionsLabel.AutoSize = true;
            ActionsLabel.Location = new Point(22, 139);
            ActionsLabel.Name = "ActionsLabel";
            ActionsLabel.Size = new Size(47, 15);
            ActionsLabel.TabIndex = 1;
            ActionsLabel.Text = "Actions";
            // 
            // PreviousGuessesListBox
            // 
            PreviousGuessesListBox.FormattingEnabled = true;
            PreviousGuessesListBox.Location = new Point(152, 167);
            PreviousGuessesListBox.Name = "PreviousGuessesListBox";
            PreviousGuessesListBox.Size = new Size(120, 94);
            PreviousGuessesListBox.TabIndex = 3;
            // 
            // LowerBoundComboBox
            // 
            LowerBoundComboBox.Enabled = false;
            LowerBoundComboBox.FormattingEnabled = true;
            LowerBoundComboBox.Location = new Point(160, 52);
            LowerBoundComboBox.Name = "LowerBoundComboBox";
            LowerBoundComboBox.Size = new Size(48, 23);
            LowerBoundComboBox.TabIndex = 4;
            // 
            // PreviousGuessesLabel
            // 
            PreviousGuessesLabel.AutoSize = true;
            PreviousGuessesLabel.Location = new Point(152, 139);
            PreviousGuessesLabel.Name = "PreviousGuessesLabel";
            PreviousGuessesLabel.Size = new Size(78, 15);
            PreviousGuessesLabel.TabIndex = 5;
            PreviousGuessesLabel.Text = "Prev. Guesses";
            // 
            // SaveButton
            // 
            SaveButton.Enabled = false;
            SaveButton.Location = new Point(21, 196);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(75, 23);
            SaveButton.TabIndex = 6;
            SaveButton.Text = "Save";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            // 
            // GuessTextBox
            // 
            GuessTextBox.Enabled = false;
            GuessTextBox.Location = new Point(21, 167);
            GuessTextBox.Name = "GuessTextBox";
            GuessTextBox.Size = new Size(47, 23);
            GuessTextBox.TabIndex = 7;
            // 
            // UpperBoundComboBox
            // 
            UpperBoundComboBox.Enabled = false;
            UpperBoundComboBox.FormattingEnabled = true;
            UpperBoundComboBox.Location = new Point(158, 88);
            UpperBoundComboBox.Name = "UpperBoundComboBox";
            UpperBoundComboBox.Size = new Size(50, 23);
            UpperBoundComboBox.TabIndex = 8;
            // 
            // SaveExitButton
            // 
            SaveExitButton.Enabled = false;
            SaveExitButton.Location = new Point(21, 225);
            SaveExitButton.Name = "SaveExitButton";
            SaveExitButton.Size = new Size(75, 23);
            SaveExitButton.TabIndex = 9;
            SaveExitButton.Text = "Save Exit";
            SaveExitButton.UseVisualStyleBackColor = true;
            SaveExitButton.Click += SaveExitButton_Click;
            // 
            // NewGameButton
            // 
            NewGameButton.Location = new Point(22, 12);
            NewGameButton.Name = "NewGameButton";
            NewGameButton.Size = new Size(75, 23);
            NewGameButton.TabIndex = 10;
            NewGameButton.Text = "New Game";
            NewGameButton.UseVisualStyleBackColor = true;
            NewGameButton.Click += NewGameButton_Click;
            // 
            // LowerBoundLabel
            // 
            LowerBoundLabel.AutoSize = true;
            LowerBoundLabel.Location = new Point(74, 52);
            LowerBoundLabel.Name = "LowerBoundLabel";
            LowerBoundLabel.Size = new Size(80, 15);
            LowerBoundLabel.TabIndex = 11;
            LowerBoundLabel.Text = "Lower Bound:";
            // 
            // UpperBoundLabel
            // 
            UpperBoundLabel.AutoSize = true;
            UpperBoundLabel.Location = new Point(75, 88);
            UpperBoundLabel.Name = "UpperBoundLabel";
            UpperBoundLabel.Size = new Size(80, 15);
            UpperBoundLabel.TabIndex = 12;
            UpperBoundLabel.Text = "Upper Bound:";
            // 
            // StartGameButton
            // 
            StartGameButton.Enabled = false;
            StartGameButton.Location = new Point(103, 12);
            StartGameButton.Name = "StartGameButton";
            StartGameButton.Size = new Size(75, 23);
            StartGameButton.TabIndex = 13;
            StartGameButton.Text = "Start Game";
            StartGameButton.UseVisualStyleBackColor = true;
            StartGameButton.Click += StartGameButton_Click;
            // 
            // LoadGameButton
            // 
            LoadGameButton.Location = new Point(184, 12);
            LoadGameButton.Name = "LoadGameButton";
            LoadGameButton.Size = new Size(75, 23);
            LoadGameButton.TabIndex = 14;
            LoadGameButton.Text = "Load Game";
            LoadGameButton.UseVisualStyleBackColor = true;
            LoadGameButton.Click += LoadGameButton_Click;
            // 
            // ExitButton
            // 
            ExitButton.Location = new Point(21, 254);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(75, 23);
            ExitButton.TabIndex = 15;
            ExitButton.Text = "Exit";
            ExitButton.UseVisualStyleBackColor = true;
            ExitButton.Click += ExitButton_Click;
            // 
            // TotalGuessesLabel
            // 
            TotalGuessesLabel.AutoSize = true;
            TotalGuessesLabel.Location = new Point(152, 267);
            TotalGuessesLabel.Name = "TotalGuessesLabel";
            TotalGuessesLabel.Size = new Size(80, 15);
            TotalGuessesLabel.TabIndex = 17;
            TotalGuessesLabel.Text = "Total Guesses:";
            // 
            // TotalGuessCountLabel
            // 
            TotalGuessCountLabel.AutoSize = true;
            TotalGuessCountLabel.Location = new Point(234, 267);
            TotalGuessCountLabel.Name = "TotalGuessCountLabel";
            TotalGuessCountLabel.Size = new Size(13, 15);
            TotalGuessCountLabel.TabIndex = 18;
            TotalGuessCountLabel.Text = "0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(284, 361);
            Controls.Add(TotalGuessCountLabel);
            Controls.Add(TotalGuessesLabel);
            Controls.Add(ExitButton);
            Controls.Add(LoadGameButton);
            Controls.Add(StartGameButton);
            Controls.Add(UpperBoundLabel);
            Controls.Add(LowerBoundLabel);
            Controls.Add(NewGameButton);
            Controls.Add(SaveExitButton);
            Controls.Add(UpperBoundComboBox);
            Controls.Add(GuessTextBox);
            Controls.Add(SaveButton);
            Controls.Add(PreviousGuessesLabel);
            Controls.Add(LowerBoundComboBox);
            Controls.Add(PreviousGuessesListBox);
            Controls.Add(ActionsLabel);
            Controls.Add(GuessButton);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button GuessButton;
        private Label ActionsLabel;
        private ListBox PreviousGuessesListBox;
        private ComboBox LowerBoundComboBox;
        private Label PreviousGuessesLabel;
        private Button SaveButton;
        private TextBox GuessTextBox;
        private ComboBox UpperBoundComboBox;
        private Button SaveExitButton;
        private Button NewGameButton;
        private Label LowerBoundLabel;
        private Label UpperBoundLabel;
        private Button StartGameButton;
        private Button LoadGameButton;
        private Button ExitButton;
        private Label TotalGuessesLabel;
        private Label TotalGuessCountLabel;
    }
}
