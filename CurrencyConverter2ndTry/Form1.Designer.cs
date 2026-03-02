namespace CurrencyConverter2ndTry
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
            ConvertButton_N = new Button();
            ConvertButton_F = new Button();
            AmountToConvert = new TextBox();
            AmountLabel = new Label();
            FromCurrencyBox = new ComboBox();
            ToCurrencyBox = new ComboBox();
            FromLabel = new Label();
            ToLabel = new Label();
            TitleLabel = new Label();
            CurrentRateLabel = new Label();
            ToCurrencyRateLabel = new Label();
            ConvertedAmountLabel = new Label();
            ResultLabel = new Label();
            SuspendLayout();
            // 
            // ConvertButton_N
            // 
            ConvertButton_N.Font = new Font("Unispace", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ConvertButton_N.Location = new Point(82, 374);
            ConvertButton_N.Name = "ConvertButton_N";
            ConvertButton_N.Size = new Size(203, 67);
            ConvertButton_N.TabIndex = 0;
            ConvertButton_N.Text = "Convert\r\n(Normal Speed)";
            ConvertButton_N.UseVisualStyleBackColor = true;
            ConvertButton_N.Click += OnConvertButtonClick;
            // 
            // ConvertButton_F
            // 
            ConvertButton_F.Font = new Font("Unispace", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ConvertButton_F.Location = new Point(362, 374);
            ConvertButton_F.Name = "ConvertButton_F";
            ConvertButton_F.Size = new Size(203, 67);
            ConvertButton_F.TabIndex = 1;
            ConvertButton_F.Text = "Convert\r\n(x999 Speed)";
            ConvertButton_F.UseVisualStyleBackColor = true;
            ConvertButton_F.Click += OnConvertButtonClick;
            // 
            // AmountToConvert
            // 
            AmountToConvert.BorderStyle = BorderStyle.FixedSingle;
            AmountToConvert.Location = new Point(193, 315);
            AmountToConvert.Name = "AmountToConvert";
            AmountToConvert.Size = new Size(231, 23);
            AmountToConvert.TabIndex = 2;
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.BackColor = SystemColors.ActiveCaption;
            AmountLabel.Font = new Font("Unispace", 15.7499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AmountLabel.Location = new Point(263, 287);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(103, 25);
            AmountLabel.TabIndex = 3;
            AmountLabel.Text = "Amount:";
            AmountLabel.Click += label1_Click;
            // 
            // FromCurrencyBox
            // 
            FromCurrencyBox.FormattingEnabled = true;
            FromCurrencyBox.Items.AddRange(new object[] { "USD", "KZT", "RUB", "EUR" });
            FromCurrencyBox.Location = new Point(172, 237);
            FromCurrencyBox.Name = "FromCurrencyBox";
            FromCurrencyBox.Size = new Size(75, 23);
            FromCurrencyBox.TabIndex = 4;
            // 
            // ToCurrencyBox
            // 
            ToCurrencyBox.FormattingEnabled = true;
            ToCurrencyBox.Items.AddRange(new object[] { "USD", "KZT", "RUB", "EUR" });
            ToCurrencyBox.Location = new Point(376, 237);
            ToCurrencyBox.Name = "ToCurrencyBox";
            ToCurrencyBox.Size = new Size(75, 23);
            ToCurrencyBox.TabIndex = 5;
            // 
            // FromLabel
            // 
            FromLabel.AutoSize = true;
            FromLabel.Font = new Font("Unispace", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FromLabel.Location = new Point(172, 200);
            FromLabel.Name = "FromLabel";
            FromLabel.Size = new Size(70, 23);
            FromLabel.TabIndex = 6;
            FromLabel.Text = "From:";
            FromLabel.Click += label1_Click_1;
            // 
            // ToLabel
            // 
            ToLabel.AutoSize = true;
            ToLabel.Font = new Font("Unispace", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ToLabel.Location = new Point(376, 200);
            ToLabel.Name = "ToLabel";
            ToLabel.Size = new Size(46, 23);
            ToLabel.TabIndex = 7;
            ToLabel.Text = "To:";
            // 
            // TitleLabel
            // 
            TitleLabel.Anchor = AnchorStyles.None;
            TitleLabel.AutoSize = true;
            TitleLabel.BackColor = SystemColors.ActiveCaption;
            TitleLabel.Font = new Font("Unispace", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TitleLabel.Location = new Point(111, 36);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(459, 42);
            TitleLabel.TabIndex = 8;
            TitleLabel.Text = "CurrencyConverter9000";
            TitleLabel.Click += label1_Click_2;
            // 
            // CurrentRateLabel
            // 
            CurrentRateLabel.Anchor = AnchorStyles.None;
            CurrentRateLabel.AutoSize = true;
            CurrentRateLabel.BackColor = SystemColors.ActiveCaption;
            CurrentRateLabel.Font = new Font("Unispace", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CurrentRateLabel.Location = new Point(179, 101);
            CurrentRateLabel.Name = "CurrentRateLabel";
            CurrentRateLabel.Size = new Size(223, 29);
            CurrentRateLabel.TabIndex = 8;
            CurrentRateLabel.Text = "Current rate: ";
            CurrentRateLabel.Click += label1_Click_2;
            // 
            // ToCurrencyRateLabel
            // 
            ToCurrencyRateLabel.Anchor = AnchorStyles.None;
            ToCurrencyRateLabel.AutoSize = true;
            ToCurrencyRateLabel.BackColor = SystemColors.ActiveCaption;
            ToCurrencyRateLabel.Font = new Font("Unispace", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ToCurrencyRateLabel.ForeColor = Color.Gold;
            ToCurrencyRateLabel.Location = new Point(393, 101);
            ToCurrencyRateLabel.Name = "ToCurrencyRateLabel";
            ToCurrencyRateLabel.Size = new Size(0, 29);
            ToCurrencyRateLabel.TabIndex = 8;
            ToCurrencyRateLabel.Click += label1_Click_2;
            // 
            // ConvertedAmountLabel
            // 
            ConvertedAmountLabel.Anchor = AnchorStyles.None;
            ConvertedAmountLabel.AutoSize = true;
            ConvertedAmountLabel.BackColor = SystemColors.ActiveCaption;
            ConvertedAmountLabel.Font = new Font("Unispace", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ConvertedAmountLabel.Location = new Point(179, 140);
            ConvertedAmountLabel.Name = "ConvertedAmountLabel";
            ConvertedAmountLabel.Size = new Size(283, 29);
            ConvertedAmountLabel.TabIndex = 8;
            ConvertedAmountLabel.Text = "Converted Amount: ";
            ConvertedAmountLabel.Click += label1_Click_2;
            // 
            // ResultLabel
            // 
            ResultLabel.Anchor = AnchorStyles.None;
            ResultLabel.AutoSize = true;
            ResultLabel.BackColor = SystemColors.ActiveCaption;
            ResultLabel.Font = new Font("Unispace", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ResultLabel.ForeColor = Color.Gold;
            ResultLabel.Location = new Point(453, 140);
            ResultLabel.Name = "ResultLabel";
            ResultLabel.Size = new Size(58, 29);
            ResultLabel.TabIndex = 8;
            ResultLabel.Text = "???";
            ResultLabel.Click += label1_Click_2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(639, 484);
            Controls.Add(ResultLabel);
            Controls.Add(ToCurrencyRateLabel);
            Controls.Add(ConvertedAmountLabel);
            Controls.Add(CurrentRateLabel);
            Controls.Add(TitleLabel);
            Controls.Add(ToLabel);
            Controls.Add(FromLabel);
            Controls.Add(ToCurrencyBox);
            Controls.Add(FromCurrencyBox);
            Controls.Add(AmountLabel);
            Controls.Add(AmountToConvert);
            Controls.Add(ConvertButton_F);
            Controls.Add(ConvertButton_N);
            Name = "Form1";
            Text = "CurrencyConverter9000";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ConvertButton_N;
        private Button ConvertButton_F;
        private TextBox AmountToConvert;
        private Label AmountLabel;
        private ComboBox FromCurrencyBox;
        private ComboBox ToCurrencyBox;
        private Label FromLabel;
        private Label ToLabel;
        private Label TitleLabel;
        private Label CurrentRateLabel;
        private Label ToCurrencyRateLabel;
        private Label ConvertedAmountLabel;
        private Label ResultLabel;
    }
}
