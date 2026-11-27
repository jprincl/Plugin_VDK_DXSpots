namespace SDRSharp.DXSpots
{
    partial class StatusPanel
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
            stateCaptionLabel = new System.Windows.Forms.Label();
            stateLabel = new System.Windows.Forms.Label();
            lastUpdateCaptionLabel = new System.Windows.Forms.Label();
            lastUpdateLabel = new System.Windows.Forms.Label();
            stationsCaptionLabel = new System.Windows.Forms.Label();
            stationsLabel = new System.Windows.Forms.Label();
            digitalCaptionLabel = new System.Windows.Forms.Label();
            digitalLabel = new System.Windows.Forms.Label();
            cachedCaptionLabel = new System.Windows.Forms.Label();
            cachedLabel = new System.Windows.Forms.Label();
            skippedCaptionLabel = new System.Windows.Forms.Label();
            skippedLabel = new System.Windows.Forms.Label();
            sourceCaptionLabel = new System.Windows.Forms.Label();
            sourceLabel = new System.Windows.Forms.Label();
            refreshTimer = new System.Windows.Forms.Timer(components);
            mainTableLayoutPanel.SuspendLayout();
            SuspendLayout();
            //
            // stateCaptionLabel
            //
            stateCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            stateCaptionLabel.AutoSize = true;
            stateCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            stateCaptionLabel.Name = "stateCaptionLabel";
            stateCaptionLabel.Text = "Status";
            stateCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // stateLabel
            //
            stateLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            stateLabel.AutoSize = true;
            stateLabel.Margin = new System.Windows.Forms.Padding(3);
            stateLabel.Name = "stateLabel";
            stateLabel.Text = "Disabled";
            stateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lastUpdateCaptionLabel
            //
            lastUpdateCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lastUpdateCaptionLabel.AutoSize = true;
            lastUpdateCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            lastUpdateCaptionLabel.Name = "lastUpdateCaptionLabel";
            lastUpdateCaptionLabel.Text = "Last Update";
            lastUpdateCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lastUpdateLabel
            //
            lastUpdateLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            lastUpdateLabel.AutoSize = true;
            lastUpdateLabel.Margin = new System.Windows.Forms.Padding(3);
            lastUpdateLabel.Name = "lastUpdateLabel";
            lastUpdateLabel.Text = "none";
            lastUpdateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // stationsCaptionLabel
            //
            stationsCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            stationsCaptionLabel.AutoSize = true;
            stationsCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            stationsCaptionLabel.Name = "stationsCaptionLabel";
            stationsCaptionLabel.Text = "Stations";
            stationsCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // stationsLabel
            //
            stationsLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            stationsLabel.AutoSize = true;
            stationsLabel.Margin = new System.Windows.Forms.Padding(3);
            stationsLabel.Name = "stationsLabel";
            stationsLabel.Text = "0";
            stationsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // digitalCaptionLabel
            //
            digitalCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            digitalCaptionLabel.AutoSize = true;
            digitalCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            digitalCaptionLabel.Name = "digitalCaptionLabel";
            digitalCaptionLabel.Text = "FT8 / FT4 Stations";
            digitalCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // digitalLabel
            //
            digitalLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            digitalLabel.AutoSize = true;
            digitalLabel.Margin = new System.Windows.Forms.Padding(3);
            digitalLabel.Name = "digitalLabel";
            digitalLabel.Text = "0";
            digitalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // cachedCaptionLabel
            //
            cachedCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            cachedCaptionLabel.AutoSize = true;
            cachedCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            cachedCaptionLabel.Name = "cachedCaptionLabel";
            cachedCaptionLabel.Text = "Spots Cached";
            cachedCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cachedLabel
            //
            cachedLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            cachedLabel.AutoSize = true;
            cachedLabel.Margin = new System.Windows.Forms.Padding(3);
            cachedLabel.Name = "cachedLabel";
            cachedLabel.Text = "0";
            cachedLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // skippedCaptionLabel
            //
            skippedCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            skippedCaptionLabel.AutoSize = true;
            skippedCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            skippedCaptionLabel.Name = "skippedCaptionLabel";
            skippedCaptionLabel.Text = "Skipped Records";
            skippedCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // skippedLabel
            //
            skippedLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            skippedLabel.AutoSize = true;
            skippedLabel.Margin = new System.Windows.Forms.Padding(3);
            skippedLabel.Name = "skippedLabel";
            skippedLabel.Text = "0";
            skippedLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // sourceCaptionLabel
            //
            sourceCaptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            sourceCaptionLabel.AutoSize = true;
            sourceCaptionLabel.Margin = new System.Windows.Forms.Padding(3);
            sourceCaptionLabel.Name = "sourceCaptionLabel";
            sourceCaptionLabel.Text = "Source";
            sourceCaptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // sourceLabel
            //
            sourceLabel.Anchor = System.Windows.Forms.AnchorStyles.Right;
            sourceLabel.AutoSize = true;
            sourceLabel.Margin = new System.Windows.Forms.Padding(3);
            sourceLabel.Name = "sourceLabel";
            sourceLabel.Text = "";
            sourceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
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
            mainTableLayoutPanel.Controls.Add(stateCaptionLabel, 0, 0);
            mainTableLayoutPanel.Controls.Add(stateLabel, 1, 0);
            mainTableLayoutPanel.Controls.Add(lastUpdateCaptionLabel, 0, 1);
            mainTableLayoutPanel.Controls.Add(lastUpdateLabel, 1, 1);
            mainTableLayoutPanel.Controls.Add(stationsCaptionLabel, 0, 2);
            mainTableLayoutPanel.Controls.Add(stationsLabel, 1, 2);
            mainTableLayoutPanel.Controls.Add(digitalCaptionLabel, 0, 3);
            mainTableLayoutPanel.Controls.Add(digitalLabel, 1, 3);
            mainTableLayoutPanel.Controls.Add(cachedCaptionLabel, 0, 4);
            mainTableLayoutPanel.Controls.Add(cachedLabel, 1, 4);
            mainTableLayoutPanel.Controls.Add(skippedCaptionLabel, 0, 5);
            mainTableLayoutPanel.Controls.Add(skippedLabel, 1, 5);
            mainTableLayoutPanel.Controls.Add(sourceCaptionLabel, 0, 6);
            mainTableLayoutPanel.Controls.Add(sourceLabel, 1, 6);
            mainTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Top;
            mainTableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            mainTableLayoutPanel.Name = "mainTableLayoutPanel";
            mainTableLayoutPanel.RowCount = 7;
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            mainTableLayoutPanel.TabIndex = 0;
            //
            // StatusPanel
            //
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            Controls.Add(mainTableLayoutPanel);
            Name = "StatusPanel";
            Size = new System.Drawing.Size(300, 160);
            mainTableLayoutPanel.ResumeLayout(false);
            mainTableLayoutPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private SDRSharp.PanView.DoubleBufferedTableLayoutPanel mainTableLayoutPanel;
        private System.Windows.Forms.Label stateCaptionLabel;
        private System.Windows.Forms.Label stateLabel;
        private System.Windows.Forms.Label lastUpdateCaptionLabel;
        private System.Windows.Forms.Label lastUpdateLabel;
        private System.Windows.Forms.Label stationsCaptionLabel;
        private System.Windows.Forms.Label stationsLabel;
        private System.Windows.Forms.Label digitalCaptionLabel;
        private System.Windows.Forms.Label digitalLabel;
        private System.Windows.Forms.Label cachedCaptionLabel;
        private System.Windows.Forms.Label cachedLabel;
        private System.Windows.Forms.Label skippedCaptionLabel;
        private System.Windows.Forms.Label skippedLabel;
        private System.Windows.Forms.Label sourceCaptionLabel;
        private System.Windows.Forms.Label sourceLabel;
        private System.Windows.Forms.Timer refreshTimer;
    }
}
