namespace ICS4U1_01_Connect4_ZeldaGame
{
    partial class BreathOfTheWild_Connect4_Intro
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Link_Green_Tunic = new System.Windows.Forms.PictureBox();
            this.StartGame_Button = new System.Windows.Forms.Button();
            this.HowToPlay_Button = new System.Windows.Forms.Button();
            this.Controls_Button = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Link_Green_Tunic)).BeginInit();
            this.SuspendLayout();
            // 
            // Link_Green_Tunic
            // 
            this.Link_Green_Tunic.BackColor = System.Drawing.Color.Transparent;
            this.Link_Green_Tunic.BackgroundImage = global::ICS4U1_01_Connect4_ZeldaGame.Properties.Resources.LinkBreathOfTheWild_Green_Tunic;
            this.Link_Green_Tunic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Link_Green_Tunic.Location = new System.Drawing.Point(423, 28);
            this.Link_Green_Tunic.Name = "Link_Green_Tunic";
            this.Link_Green_Tunic.Size = new System.Drawing.Size(471, 694);
            this.Link_Green_Tunic.TabIndex = 0;
            this.Link_Green_Tunic.TabStop = false;
            // 
            // StartGame_Button
            // 
            this.StartGame_Button.Location = new System.Drawing.Point(63, 418);
            this.StartGame_Button.Name = "StartGame_Button";
            this.StartGame_Button.Size = new System.Drawing.Size(275, 80);
            this.StartGame_Button.TabIndex = 1;
            this.StartGame_Button.Text = "Start The Game";
            this.StartGame_Button.UseVisualStyleBackColor = true;
            this.StartGame_Button.Click += new System.EventHandler(this.StartGame_Button_Click);
            // 
            // HowToPlay_Button
            // 
            this.HowToPlay_Button.Location = new System.Drawing.Point(63, 541);
            this.HowToPlay_Button.Name = "HowToPlay_Button";
            this.HowToPlay_Button.Size = new System.Drawing.Size(275, 80);
            this.HowToPlay_Button.TabIndex = 2;
            this.HowToPlay_Button.Text = "How-To Play";
            this.HowToPlay_Button.UseVisualStyleBackColor = true;
            this.HowToPlay_Button.Click += new System.EventHandler(this.HowToPlay_Button_Click);
            // 
            // Controls_Button
            // 
            this.Controls_Button.Location = new System.Drawing.Point(63, 651);
            this.Controls_Button.Name = "Controls_Button";
            this.Controls_Button.Size = new System.Drawing.Size(275, 80);
            this.Controls_Button.TabIndex = 3;
            this.Controls_Button.Text = "Controls";
            this.Controls_Button.UseVisualStyleBackColor = true;
            this.Controls_Button.Click += new System.EventHandler(this.Controls_Button_Click);
            // 
            // BreathOfTheWild_Connect4_Intro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::ICS4U1_01_Connect4_ZeldaGame.Properties.Resources.LegendOfZelda_BreathOfTheWild_EnvironmentBackground;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(906, 734);
            this.Controls.Add(this.Controls_Button);
            this.Controls.Add(this.HowToPlay_Button);
            this.Controls.Add(this.StartGame_Button);
            this.Controls.Add(this.Link_Green_Tunic);
            this.DoubleBuffered = true;
            this.Name = "BreathOfTheWild_Connect4_Intro";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.Link_Green_Tunic)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox Link_Green_Tunic;
        private System.Windows.Forms.Button StartGame_Button;
        private System.Windows.Forms.Button HowToPlay_Button;
        private System.Windows.Forms.Button Controls_Button;
    }
}

