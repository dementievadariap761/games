namespace games
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnGame = new System.Windows.Forms.Button();
            this.btnGenre = new System.Windows.Forms.Button();
            this.btnAge = new System.Windows.Forms.Button();
            this.btnDeveloper = new System.Windows.Forms.Button();
            this.btnPublisher = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnGame
            // 
            this.btnGame.Location = new System.Drawing.Point(137, 131);
            this.btnGame.Name = "btnGame";
            this.btnGame.Size = new System.Drawing.Size(136, 108);
            this.btnGame.TabIndex = 0;
            this.btnGame.Text = "game";
            this.btnGame.UseVisualStyleBackColor = true;
            this.btnGame.Click += new System.EventHandler(this.btnGame_Click);
            // 
            // btnGenre
            // 
            this.btnGenre.Location = new System.Drawing.Point(290, 131);
            this.btnGenre.Name = "btnGenre";
            this.btnGenre.Size = new System.Drawing.Size(137, 108);
            this.btnGenre.TabIndex = 1;
            this.btnGenre.Text = "genre";
            this.btnGenre.UseVisualStyleBackColor = true;
            this.btnGenre.Click += new System.EventHandler(this.btnGenre_Click);
            // 
            // btnAge
            // 
            this.btnAge.Location = new System.Drawing.Point(372, 245);
            this.btnAge.Name = "btnAge";
            this.btnAge.Size = new System.Drawing.Size(146, 100);
            this.btnAge.TabIndex = 2;
            this.btnAge.Text = "age";
            this.btnAge.UseVisualStyleBackColor = true;
            this.btnAge.Click += new System.EventHandler(this.btnAge_Click);
            // 
            // btnDeveloper
            // 
            this.btnDeveloper.Location = new System.Drawing.Point(449, 131);
            this.btnDeveloper.Name = "btnDeveloper";
            this.btnDeveloper.Size = new System.Drawing.Size(126, 108);
            this.btnDeveloper.TabIndex = 3;
            this.btnDeveloper.Text = "developer";
            this.btnDeveloper.UseVisualStyleBackColor = true;
            this.btnDeveloper.Click += new System.EventHandler(this.btnDeveloper_Click);
            // 
            // btnPublisher
            // 
            this.btnPublisher.Location = new System.Drawing.Point(198, 245);
            this.btnPublisher.Name = "btnPublisher";
            this.btnPublisher.Size = new System.Drawing.Size(145, 100);
            this.btnPublisher.TabIndex = 4;
            this.btnPublisher.Text = "publisher";
            this.btnPublisher.UseVisualStyleBackColor = true;
            this.btnPublisher.Click += new System.EventHandler(this.btnPublisher_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(825, 424);
            this.Controls.Add(this.btnPublisher);
            this.Controls.Add(this.btnDeveloper);
            this.Controls.Add(this.btnAge);
            this.Controls.Add(this.btnGenre);
            this.Controls.Add(this.btnGame);
            this.Name = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnGame;
        private System.Windows.Forms.Button btnGenre;
        private System.Windows.Forms.Button btnAge;
        private System.Windows.Forms.Button btnDeveloper;
        private System.Windows.Forms.Button btnPublisher;
    }
}

