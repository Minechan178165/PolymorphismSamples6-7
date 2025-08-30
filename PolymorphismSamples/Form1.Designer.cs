namespace PolymorphismSamples
{
    partial class FormCookie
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
            buttonSing = new Button();
            buttonReset = new Button();
            pictureBoxDog = new PictureBox();
            pictureBoxBird = new PictureBox();
            pictureBoxCat = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDog).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxBird).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCat).BeginInit();
            SuspendLayout();
            // 
            // buttonSing
            // 
            buttonSing.Location = new Point(45, 261);
            buttonSing.Name = "buttonSing";
            buttonSing.Size = new Size(871, 34);
            buttonSing.TabIndex = 0;
            buttonSing.Text = "鳴く";
            buttonSing.UseVisualStyleBackColor = true;
            buttonSing.Click += buttonSing_Click;
            // 
            // buttonReset
            // 
            buttonReset.Location = new Point(45, 323);
            buttonReset.Name = "buttonReset";
            buttonReset.Size = new Size(871, 34);
            buttonReset.TabIndex = 1;
            buttonReset.Text = "元に戻す";
            buttonReset.UseVisualStyleBackColor = true;
            buttonReset.Click += buttonReset_Click;
            // 
            // pictureBoxDog
            // 
            pictureBoxDog.Image = Properties.Resources.DogCookie;
            pictureBoxDog.Location = new Point(45, 32);
            pictureBoxDog.Name = "pictureBoxDog";
            pictureBoxDog.Size = new Size(260, 178);
            pictureBoxDog.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxDog.TabIndex = 2;
            pictureBoxDog.TabStop = false;
            // 
            // pictureBoxBird
            // 
            pictureBoxBird.Image = Properties.Resources.BirdCookie;
            pictureBoxBird.Location = new Point(631, 32);
            pictureBoxBird.Name = "pictureBoxBird";
            pictureBoxBird.Size = new Size(285, 178);
            pictureBoxBird.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxBird.TabIndex = 3;
            pictureBoxBird.TabStop = false;
            // 
            // pictureBoxCat
            // 
            pictureBoxCat.Image = Properties.Resources.CatCookie;
            pictureBoxCat.Location = new Point(325, 32);
            pictureBoxCat.Name = "pictureBoxCat";
            pictureBoxCat.Size = new Size(287, 178);
            pictureBoxCat.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxCat.TabIndex = 4;
            pictureBoxCat.TabStop = false;
            // 
            // FormCookie
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(954, 450);
            Controls.Add(pictureBoxCat);
            Controls.Add(pictureBoxBird);
            Controls.Add(pictureBoxDog);
            Controls.Add(buttonReset);
            Controls.Add(buttonSing);
            Name = "FormCookie";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBoxDog).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxBird).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCat).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonSing;
        private Button buttonReset;
        private PictureBox pictureBoxDog;
        private PictureBox pictureBoxBird;
        private PictureBox pictureBoxCat;
    }
}
