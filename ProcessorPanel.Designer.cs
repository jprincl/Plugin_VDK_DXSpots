namespace SDRSharp.DXSpots
{
    partial class ProcessorPanel
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            mainTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            enableCheckBox = new System.Windows.Forms.CheckBox();
            statusLabel = new System.Windows.Forms.Label();
            intervalLabel = new System.Windows.Forms.Label();
            intervalNumericUpDown = new SDRSharp.PanView.DoubleBufferedNumericUpDown();
            maxAgeLabel = new System.Windows.Forms.Label();
            maxAgeNumericUpDown = new SDRSharp.PanView.DoubleBufferedNumericUpDown();
            continentLabel = new System.Windows.Forms.Label();
            continentComboBox = new SDRSharp.PanView.DoubleBufferedComboBox();
            bandsLabel = new System.Windows.Forms.Label();
            bandsTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            band160CheckBox = new System.Windows.Forms.CheckBox();
            band80CheckBox = new System.Windows.Forms.CheckBox();
            band60CheckBox = new System.Windows.Forms.CheckBox();
            band40CheckBox = new System.Windows.Forms.CheckBox();
            band30CheckBox = new System.Windows.Forms.CheckBox();
            band20CheckBox = new System.Windows.Forms.CheckBox();
            band17CheckBox = new System.Windows.Forms.CheckBox();
            band15CheckBox = new System.Windows.Forms.CheckBox();
            band12CheckBox = new System.Windows.Forms.CheckBox();
            band10CheckBox = new System.Windows.Forms.CheckBox();
            band6CheckBox = new System.Windows.Forms.CheckBox();
            modesLabel = new System.Windows.Forms.Label();
            modesTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            cwCheckBox = new System.Windows.Forms.CheckBox();
            ssbCheckBox = new System.Windows.Forms.CheckBox();
            digiCheckBox = new System.Windows.Forms.CheckBox();
            hideSelfSpotsCheckBox = new System.Windows.Forms.CheckBox();
            colorsLabel = new System.Windows.Forms.Label();
            resetColorsButton = new System.Windows.Forms.Button();
            cwColorLabel = new System.Windows.Forms.Label();
            cwColorButton = new System.Windows.Forms.Button();
            ssbColorLabel = new System.Windows.Forms.Label();
            ssbColorButton = new System.Windows.Forms.Button();
            digitalColorLabel = new System.Windows.Forms.Label();
            digitalColorButton = new System.Windows.Forms.Button();
            textColorLabel = new System.Windows.Forms.Label();
            textColorButton = new System.Windows.Forms.Button();
            backdropColorLabel = new System.Windows.Forms.Label();
            backdropColorButton = new System.Windows.Forms.Button();
            creditLabel = new System.Windows.Forms.Label();
            togglesTableLayoutPanel = new SDRSharp.PanView.DoubleBufferedTableLayoutPanel();
            statusCheckBox = new System.Windows.Forms.CheckBox();
            refreshTimer = new System.Windows.Forms.Timer(components);
            toolTip = new System.Windows.Forms.ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)intervalNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)maxAgeNumericUpDown).BeginInit();
            mainTableLayoutPanel.SuspendLayout();
            bandsTableLayoutPanel.SuspendLayout();
            modesTableLayoutPanel.SuspendLayout();
            togglesTableLayoutPanel.SuspendLayout();
            SuspendLayout();
            //
            // enableCheckBox
            //
            enableCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            enableCheckBox.AutoSize = true;
            enableCheckBox.Name = "enableCheckBox";
            enableCheckBox.TabIndex = 0;
            enableCheckBox.Text = "Enabled";
            enableCheckBox.CheckedChanged += enableCheckBox_ValueChanged;
            //
            // statusLabel
            //
            statusLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            statusLabel.AutoSize = true;
            statusLabel.Margin = new System.Windows.Forms.Padding(3);
            statusLabel.Name = "statusLabel";
            statusLabel.Text = "";
            statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // intervalLabel
            //
            intervalLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            intervalLabel.AutoSize = true;
            intervalLabel.Margin = new System.Windows.Forms.Padding(3);
            intervalLabel.Name = "intervalLabel";
            intervalLabel.Text = "Interval (s)";
            intervalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // intervalNumericUpDown
            //
            intervalNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            intervalNumericUpDown.Font = new System.Drawing.Font("Segoe UI", 11F);
            intervalNumericUpDown.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            intervalNumericUpDown.Minimum = new decimal(new int[] { 15, 0, 0, 0 });
            intervalNumericUpDown.MinimumSize = new System.Drawing.Size(30, 0);
            intervalNumericUpDown.Name = "intervalNumericUpDown";
            intervalNumericUpDown.TabIndex = 1;
            intervalNumericUpDown.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            intervalNumericUpDown.Value = new decimal(new int[] { 60, 0, 0, 0 });
            intervalNumericUpDown.ValueChanged += intervalNumericUpDown_ValueChanged;
            //
            // maxAgeLabel
            //
            maxAgeLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            maxAgeLabel.AutoSize = true;
            maxAgeLabel.Margin = new System.Windows.Forms.Padding(3);
            maxAgeLabel.Name = "maxAgeLabel";
            maxAgeLabel.Text = "Max Age (min)";
            maxAgeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // maxAgeNumericUpDown
            //
            maxAgeNumericUpDown.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            maxAgeNumericUpDown.Font = new System.Drawing.Font("Segoe UI", 11F);
            maxAgeNumericUpDown.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
            maxAgeNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            maxAgeNumericUpDown.MinimumSize = new System.Drawing.Size(30, 0);
            maxAgeNumericUpDown.Name = "maxAgeNumericUpDown";
            maxAgeNumericUpDown.TabIndex = 2;
            maxAgeNumericUpDown.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            maxAgeNumericUpDown.Value = new decimal(new int[] { 30, 0, 0, 0 });
            maxAgeNumericUpDown.ValueChanged += maxAgeNumericUpDown_ValueChanged;
            //
            // continentLabel
            //
            continentLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            continentLabel.AutoSize = true;
            continentLabel.Margin = new System.Windows.Forms.Padding(3);
            continentLabel.Name = "continentLabel";
            continentLabel.Text = "Spotter Continent";
            continentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // continentComboBox
            //
            continentComboBox.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            continentComboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            continentComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            continentComboBox.Font = new System.Drawing.Font("Segoe UI", 11F);
            continentComboBox.Items.AddRange(new object[] { "All", "EU", "NA", "SA", "AS", "AF", "OC", "AN" });
            continentComboBox.Name = "continentComboBox";
            continentComboBox.TabIndex = 3;
            continentComboBox.SelectedIndexChanged += continentComboBox_SelectedIndexChanged;
            //
            // bandsLabel
            //
            bandsLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            bandsLabel.AutoSize = true;
            mainTableLayoutPanel.SetColumnSpan(bandsLabel, 2);
            bandsLabel.Margin = new System.Windows.Forms.Padding(3);
            bandsLabel.Name = "bandsLabel";
            bandsLabel.Text = "Bands";
            bandsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // band160CheckBox
            //
            band160CheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            band160CheckBox.AutoSize = true;
            band160CheckBox.Name = "band160CheckBox";
            band160CheckBox.Tag = "160M";
            band160CheckBox.Text = "160 m";
            band160CheckBox.CheckedChanged += bandCheckBox_CheckedChanged;
            //
            // band80CheckBox
            //
            band80CheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            band80CheckBox.AutoSize = true;
            band80CheckBox.Name = "band80CheckBox";
            band80CheckBox.Tag = "80M";
            band80CheckBox.Text = "80 m";
            band80CheckBox.CheckedChanged += bandCheckBox_CheckedChanged;
            //
            // band60CheckBox
            //
            band60CheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            band60CheckBox.AutoSize = true;
            band60CheckBox.Name = "band60CheckBox";
            band60CheckBox.Tag = "60M";
            band60CheckBox.Text = "60 m";
            band60CheckBox.CheckedChanged += bandCheckBox_CheckedChanged;
            //
            // band40CheckBox
            //
            band40CheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            band40CheckBox.AutoSize = true;
            band40CheckBox.Name = "band40CheckBox";
            band40CheckBox.Tag = "40M";
            band40CheckBox.Text = "40 m";
            band40CheckBox.CheckedChanged += bandCheckBox_CheckedChanged;
            //
            // band30CheckBox
            //
            band30CheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            band30CheckBox.AutoSize = true;
            band30CheckBox.Name = "band30CheckBox";
            band30CheckBox.Tag = "30M";
            band30CheckBox.Text = "30 m";
            band30CheckBox.CheckedChanged += bandCheckBox_CheckedChanged;
            //
            // band20CheckBox
            //
            band20CheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            band20CheckBox.AutoSize = true;
            band20CheckBox.Name = "band20CheckBox";
            band20CheckBox.Tag = "20M";
            band20CheckBox.Text = "20 m";
            band20CheckBox.CheckedChanged += bandCheckBox_CheckedChanged;
            //
            // band17CheckBox
            //
            band17CheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            band17CheckBox.AutoSize = true;
            band17CheckBox.Name = "band17CheckBox";
            band17CheckBox.Tag = "17M";
            band17CheckBox.Text = "17 m";
            band17CheckBox.CheckedChanged += bandCheckBox_CheckedChanged;
            //
            // band15CheckBox
            //
            band15CheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            band15CheckBox.AutoSize = true;
            band15CheckBox.Name = "band15CheckBox";
            band15CheckBox.Tag = "15M";
            band15CheckBox.Text = "15 m";
            band15CheckBox.CheckedChanged += bandCheckBox_CheckedChanged;
            //
            // band12CheckBox
            //
            band12CheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            band12CheckBox.AutoSize = true;
            band12CheckBox.Name = "band12CheckBox";
            band12CheckBox.Tag = "12M";
            band12CheckBox.Text = "12 m";
            band12CheckBox.CheckedChanged += bandCheckBox_CheckedChanged;
            //
            // band10CheckBox
            //
            band10CheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            band10CheckBox.AutoSize = true;
            band10CheckBox.Name = "band10CheckBox";
            band10CheckBox.Tag = "10M";
            band10CheckBox.Text = "10 m";
            band10CheckBox.CheckedChanged += bandCheckBox_CheckedChanged;
            //
            // band6CheckBox
            //
            band6CheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            band6CheckBox.AutoSize = true;
            band6CheckBox.Name = "band6CheckBox";
            band6CheckBox.Tag = "6M";
            band6CheckBox.Text = "6 m";
            band6CheckBox.CheckedChanged += bandCheckBox_CheckedChanged;
            //
            // bandsTableLayoutPanel
            //
            bandsTableLayoutPanel.AutoSize = true;
            bandsTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            bandsTableLayoutPanel.ColumnCount = 4;
            bandsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            bandsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            bandsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            bandsTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            bandsTableLayoutPanel.Controls.Add(band160CheckBox, 0, 0);
            bandsTableLayoutPanel.Controls.Add(band80CheckBox, 1, 0);
            bandsTableLayoutPanel.Controls.Add(band60CheckBox, 2, 0);
            bandsTableLayoutPanel.Controls.Add(band40CheckBox, 3, 0);
            bandsTableLayoutPanel.Controls.Add(band30CheckBox, 0, 1);
            bandsTableLayoutPanel.Controls.Add(band20CheckBox, 1, 1);
            bandsTableLayoutPanel.Controls.Add(band17CheckBox, 2, 1);
            bandsTableLayoutPanel.Controls.Add(band15CheckBox, 3, 1);
            bandsTableLayoutPanel.Controls.Add(band12CheckBox, 0, 2);
            bandsTableLayoutPanel.Controls.Add(band10CheckBox, 1, 2);
            bandsTableLayoutPanel.Controls.Add(band6CheckBox, 2, 2);
            mainTableLayoutPanel.SetColumnSpan(bandsTableLayoutPanel, 2);
            bandsTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Top;
            bandsTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            bandsTableLayoutPanel.Name = "bandsTableLayoutPanel";
            bandsTableLayoutPanel.RowCount = 3;
            bandsTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            bandsTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            bandsTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            //
            // modesLabel
            //
            modesLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            modesLabel.AutoSize = true;
            mainTableLayoutPanel.SetColumnSpan(modesLabel, 2);
            modesLabel.Margin = new System.Windows.Forms.Padding(3);
            modesLabel.Name = "modesLabel";
            modesLabel.Text = "Modes";
            modesLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cwCheckBox
            //
            cwCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            cwCheckBox.AutoSize = true;
            cwCheckBox.Name = "cwCheckBox";
            cwCheckBox.Tag = "CW";
            cwCheckBox.Text = "CW";
            cwCheckBox.CheckedChanged += modeCheckBox_CheckedChanged;
            //
            // ssbCheckBox
            //
            ssbCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            ssbCheckBox.AutoSize = true;
            ssbCheckBox.Name = "ssbCheckBox";
            ssbCheckBox.Tag = "SSB";
            ssbCheckBox.Text = "SSB";
            ssbCheckBox.CheckedChanged += modeCheckBox_CheckedChanged;
            //
            // digiCheckBox
            //
            digiCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            digiCheckBox.AutoSize = true;
            digiCheckBox.Name = "digiCheckBox";
            digiCheckBox.Tag = "DIGI";
            digiCheckBox.Text = "DIGI";
            digiCheckBox.CheckedChanged += modeCheckBox_CheckedChanged;
            //
            // modesTableLayoutPanel
            //
            modesTableLayoutPanel.AutoSize = true;
            modesTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            modesTableLayoutPanel.ColumnCount = 3;
            modesTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            modesTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            modesTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            modesTableLayoutPanel.Controls.Add(cwCheckBox, 0, 0);
            modesTableLayoutPanel.Controls.Add(ssbCheckBox, 1, 0);
            modesTableLayoutPanel.Controls.Add(digiCheckBox, 2, 0);
            mainTableLayoutPanel.SetColumnSpan(modesTableLayoutPanel, 2);
            modesTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Top;
            modesTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            modesTableLayoutPanel.Name = "modesTableLayoutPanel";
            modesTableLayoutPanel.RowCount = 1;
            modesTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            //
            // hideSelfSpotsCheckBox
            //
            hideSelfSpotsCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Left;
            hideSelfSpotsCheckBox.AutoSize = true;
            mainTableLayoutPanel.SetColumnSpan(hideSelfSpotsCheckBox, 2);
            hideSelfSpotsCheckBox.Name = "hideSelfSpotsCheckBox";
            hideSelfSpotsCheckBox.Text = "Hide Self-Spots";
            hideSelfSpotsCheckBox.CheckedChanged += hideSelfSpotsCheckBox_CheckedChanged;
            //
            // colorsLabel
            //
            colorsLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            colorsLabel.AutoSize = true;
            colorsLabel.Margin = new System.Windows.Forms.Padding(3);
            colorsLabel.Name = "colorsLabel";
            colorsLabel.Text = "Label Colors";
            colorsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // resetColorsButton
            //
            resetColorsButton.Anchor = System.Windows.Forms.AnchorStyles.Right;
            resetColorsButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            resetColorsButton.FlatAppearance.BorderSize = 0;
            resetColorsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resetColorsButton.Margin = new System.Windows.Forms.Padding(3);
            resetColorsButton.Name = "resetColorsButton";
            resetColorsButton.Size = new System.Drawing.Size(30, 30);
            resetColorsButton.Text = "";
            resetColorsButton.Click += resetColorsButton_Click;
            //
            // cwColorLabel
            //
            cwColorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cwColorLabel.AutoSize = true;
            cwColorLabel.Margin = new System.Windows.Forms.Padding(3);
            cwColorLabel.Name = "cwColorLabel";
            cwColorLabel.Text = "CW";
            cwColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cwColorButton
            //
            cwColorButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cwColorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cwColorButton.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            cwColorButton.Margin = new System.Windows.Forms.Padding(3);
            cwColorButton.Name = "cwColorButton";
            cwColorButton.Size = new System.Drawing.Size(100, 26);
            cwColorButton.Text = "";
            cwColorButton.Click += colorButton_Click;
            //
            // ssbColorLabel
            //
            ssbColorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            ssbColorLabel.AutoSize = true;
            ssbColorLabel.Margin = new System.Windows.Forms.Padding(3);
            ssbColorLabel.Name = "ssbColorLabel";
            ssbColorLabel.Text = "SSB";
            ssbColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // ssbColorButton
            //
            ssbColorButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            ssbColorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            ssbColorButton.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            ssbColorButton.Margin = new System.Windows.Forms.Padding(3);
            ssbColorButton.Name = "ssbColorButton";
            ssbColorButton.Size = new System.Drawing.Size(100, 26);
            ssbColorButton.Text = "";
            ssbColorButton.Click += colorButton_Click;
            //
            // digitalColorLabel
            //
            digitalColorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            digitalColorLabel.AutoSize = true;
            digitalColorLabel.Margin = new System.Windows.Forms.Padding(3);
            digitalColorLabel.Name = "digitalColorLabel";
            digitalColorLabel.Text = "DIGI";
            digitalColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // digitalColorButton
            //
            digitalColorButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            digitalColorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            digitalColorButton.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            digitalColorButton.Margin = new System.Windows.Forms.Padding(3);
            digitalColorButton.Name = "digitalColorButton";
            digitalColorButton.Size = new System.Drawing.Size(100, 26);
            digitalColorButton.Text = "";
            digitalColorButton.Click += colorButton_Click;
            //
            // textColorLabel
            //
            textColorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textColorLabel.AutoSize = true;
            textColorLabel.Margin = new System.Windows.Forms.Padding(3);
            textColorLabel.Name = "textColorLabel";
            textColorLabel.Text = "Text";
            textColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // textColorButton
            //
            textColorButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textColorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            textColorButton.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            textColorButton.Margin = new System.Windows.Forms.Padding(3);
            textColorButton.Name = "textColorButton";
            textColorButton.Size = new System.Drawing.Size(100, 26);
            textColorButton.Text = "";
            textColorButton.Click += colorButton_Click;
            //
            // backdropColorLabel
            //
            backdropColorLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            backdropColorLabel.AutoSize = true;
            backdropColorLabel.Margin = new System.Windows.Forms.Padding(3);
            backdropColorLabel.Name = "backdropColorLabel";
            backdropColorLabel.Text = "Background";
            backdropColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // backdropColorButton
            //
            backdropColorButton.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            backdropColorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            backdropColorButton.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            backdropColorButton.Margin = new System.Windows.Forms.Padding(3);
            backdropColorButton.Name = "backdropColorButton";
            backdropColorButton.Size = new System.Drawing.Size(100, 26);
            backdropColorButton.Text = "";
            backdropColorButton.Click += colorButton_Click;
            //
            // creditLabel
            //
            creditLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            creditLabel.AutoSize = true;
            mainTableLayoutPanel.SetColumnSpan(creditLabel, 2);
            creditLabel.Margin = new System.Windows.Forms.Padding(3);
            creditLabel.Name = "creditLabel";
            creditLabel.Text = "";
            creditLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // statusCheckBox
            //
            statusCheckBox.Appearance = System.Windows.Forms.Appearance.Button;
            statusCheckBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            statusCheckBox.FlatAppearance.BorderSize = 0;
            statusCheckBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            statusCheckBox.Margin = new System.Windows.Forms.Padding(3);
            statusCheckBox.Name = "statusCheckBox";
            statusCheckBox.Size = new System.Drawing.Size(40, 40);
            statusCheckBox.Text = "";
            statusCheckBox.CheckedChanged += statusCheckBox_CheckedChanged;
            //
            // togglesTableLayoutPanel
            //
            togglesTableLayoutPanel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            togglesTableLayoutPanel.AutoSize = true;
            togglesTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            togglesTableLayoutPanel.ColumnCount = 1;
            togglesTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            togglesTableLayoutPanel.Controls.Add(statusCheckBox, 0, 0);
            mainTableLayoutPanel.SetColumnSpan(togglesTableLayoutPanel, 2);
            togglesTableLayoutPanel.Margin = new System.Windows.Forms.Padding(0);
            togglesTableLayoutPanel.Name = "togglesTableLayoutPanel";
            togglesTableLayoutPanel.RowCount = 1;
            togglesTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            //
            // refreshTimer
            //
            refreshTimer.Interval = 500;
            refreshTimer.Tick += refreshTimer_Tick;
            //
            // mainTableLayoutPanel
            //
            mainTableLayoutPanel.AutoSize = true;
            mainTableLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            mainTableLayoutPanel.ColumnCount = 2;
            mainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            mainTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            mainTableLayoutPanel.Controls.Add(enableCheckBox, 0, 0);
            mainTableLayoutPanel.Controls.Add(statusLabel, 1, 0);
            mainTableLayoutPanel.Controls.Add(intervalLabel, 0, 1);
            mainTableLayoutPanel.Controls.Add(intervalNumericUpDown, 1, 1);
            mainTableLayoutPanel.Controls.Add(maxAgeLabel, 0, 2);
            mainTableLayoutPanel.Controls.Add(maxAgeNumericUpDown, 1, 2);
            mainTableLayoutPanel.Controls.Add(continentLabel, 0, 3);
            mainTableLayoutPanel.Controls.Add(continentComboBox, 1, 3);
            mainTableLayoutPanel.Controls.Add(bandsLabel, 0, 4);
            mainTableLayoutPanel.Controls.Add(bandsTableLayoutPanel, 0, 5);
            mainTableLayoutPanel.Controls.Add(modesLabel, 0, 6);
            mainTableLayoutPanel.Controls.Add(modesTableLayoutPanel, 0, 7);
            mainTableLayoutPanel.Controls.Add(hideSelfSpotsCheckBox, 0, 8);
            mainTableLayoutPanel.Controls.Add(colorsLabel, 0, 9);
            mainTableLayoutPanel.Controls.Add(resetColorsButton, 1, 9);
            mainTableLayoutPanel.Controls.Add(cwColorLabel, 0, 10);
            mainTableLayoutPanel.Controls.Add(cwColorButton, 1, 10);
            mainTableLayoutPanel.Controls.Add(ssbColorLabel, 0, 11);
            mainTableLayoutPanel.Controls.Add(ssbColorButton, 1, 11);
            mainTableLayoutPanel.Controls.Add(digitalColorLabel, 0, 12);
            mainTableLayoutPanel.Controls.Add(digitalColorButton, 1, 12);
            mainTableLayoutPanel.Controls.Add(textColorLabel, 0, 13);
            mainTableLayoutPanel.Controls.Add(textColorButton, 1, 13);
            mainTableLayoutPanel.Controls.Add(backdropColorLabel, 0, 14);
            mainTableLayoutPanel.Controls.Add(backdropColorButton, 1, 14);
            mainTableLayoutPanel.Controls.Add(creditLabel, 0, 15);
            mainTableLayoutPanel.Controls.Add(togglesTableLayoutPanel, 0, 16);
            mainTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Top;
            mainTableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            mainTableLayoutPanel.Name = "mainTableLayoutPanel";
            mainTableLayoutPanel.RowCount = 17;
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.TabIndex = 0;
            //
            // ProcessorPanel
            //
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            Controls.Add(mainTableLayoutPanel);
            Name = "ProcessorPanel";
            Size = new System.Drawing.Size(260, 400);
            ((System.ComponentModel.ISupportInitialize)intervalNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)maxAgeNumericUpDown).EndInit();
            bandsTableLayoutPanel.ResumeLayout(false);
            bandsTableLayoutPanel.PerformLayout();
            modesTableLayoutPanel.ResumeLayout(false);
            modesTableLayoutPanel.PerformLayout();
            togglesTableLayoutPanel.ResumeLayout(false);
            mainTableLayoutPanel.ResumeLayout(false);
            mainTableLayoutPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel mainTableLayoutPanel;
        private System.Windows.Forms.CheckBox enableCheckBox;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label intervalLabel;
        private SDRSharp.PanView.DoubleBufferedNumericUpDown intervalNumericUpDown;
        private System.Windows.Forms.Label maxAgeLabel;
        private SDRSharp.PanView.DoubleBufferedNumericUpDown maxAgeNumericUpDown;
        private System.Windows.Forms.Label continentLabel;
        private SDRSharp.PanView.DoubleBufferedComboBox continentComboBox;
        private System.Windows.Forms.Label bandsLabel;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel bandsTableLayoutPanel;
        private System.Windows.Forms.CheckBox band160CheckBox;
        private System.Windows.Forms.CheckBox band80CheckBox;
        private System.Windows.Forms.CheckBox band60CheckBox;
        private System.Windows.Forms.CheckBox band40CheckBox;
        private System.Windows.Forms.CheckBox band30CheckBox;
        private System.Windows.Forms.CheckBox band20CheckBox;
        private System.Windows.Forms.CheckBox band17CheckBox;
        private System.Windows.Forms.CheckBox band15CheckBox;
        private System.Windows.Forms.CheckBox band12CheckBox;
        private System.Windows.Forms.CheckBox band10CheckBox;
        private System.Windows.Forms.CheckBox band6CheckBox;
        private System.Windows.Forms.Label modesLabel;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel modesTableLayoutPanel;
        private System.Windows.Forms.CheckBox cwCheckBox;
        private System.Windows.Forms.CheckBox ssbCheckBox;
        private System.Windows.Forms.CheckBox digiCheckBox;
        private System.Windows.Forms.CheckBox hideSelfSpotsCheckBox;
        private System.Windows.Forms.Label colorsLabel;
        private System.Windows.Forms.Button resetColorsButton;
        private System.Windows.Forms.Label cwColorLabel;
        private System.Windows.Forms.Button cwColorButton;
        private System.Windows.Forms.Label ssbColorLabel;
        private System.Windows.Forms.Button ssbColorButton;
        private System.Windows.Forms.Label digitalColorLabel;
        private System.Windows.Forms.Button digitalColorButton;
        private System.Windows.Forms.Label textColorLabel;
        private System.Windows.Forms.Button textColorButton;
        private System.Windows.Forms.Label backdropColorLabel;
        private System.Windows.Forms.Button backdropColorButton;
        private System.Windows.Forms.Label creditLabel;
        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel togglesTableLayoutPanel;
        private System.Windows.Forms.CheckBox statusCheckBox;
        private System.Windows.Forms.Timer refreshTimer;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
