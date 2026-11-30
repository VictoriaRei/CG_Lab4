namespace CG_Lab4
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tableLayout;
        private System.Windows.Forms.PictureBox[] pics = new System.Windows.Forms.PictureBox[6];
        private System.Windows.Forms.Label[] labels = new System.Windows.Forms.Label[6];
        private System.Windows.Forms.Button btnLoad, btnProcess;
        private System.Windows.Forms.NumericUpDown numThreshold, numR1, numR2;
        private System.Windows.Forms.Label lblThreshold, lblR1, lblR2;
        private System.Windows.Forms.GroupBox grpParams;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnProcess = new System.Windows.Forms.Button();
            this.grpParams = new System.Windows.Forms.GroupBox();
            this.lblThreshold = new System.Windows.Forms.Label();
            this.lblR1 = new System.Windows.Forms.Label();
            this.lblR2 = new System.Windows.Forms.Label();
            this.numThreshold = new System.Windows.Forms.NumericUpDown();
            this.numR1 = new System.Windows.Forms.NumericUpDown();
            this.numR2 = new System.Windows.Forms.NumericUpDown();

            string[] captions = {
                "Исходное изображение",
                "Оттенки серого",
                "Пороговая обработка",
                "Яркостный срез с фоном",
                "Сглаживание 3x3",
                "Дилатация"
            };

            this.tableLayout.ColumnCount = 3;
            this.tableLayout.RowCount = 2;

            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayout.Height = 650;

            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3F));
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3F));
            this.tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.4F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));

            for (int i = 0; i < 6; i++)
            {
                var panel = new System.Windows.Forms.Panel { Dock = System.Windows.Forms.DockStyle.Fill };
                this.pics[i] = new System.Windows.Forms.PictureBox
                {
                    Dock = System.Windows.Forms.DockStyle.Fill,
                    SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom,
                    BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
                };
                this.labels[i] = new System.Windows.Forms.Label
                {
                    Text = captions[i],
                    Dock = System.Windows.Forms.DockStyle.Top,
                    TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                    Height = 24
                };
                panel.Controls.Add(this.pics[i]);
                panel.Controls.Add(this.labels[i]);
                this.tableLayout.Controls.Add(panel, i % 3, i / 3);
            }

            this.btnLoad.Text = "Загрузить...";
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            this.btnLoad.SetBounds(260, 20, 120, 30); 

            this.btnProcess.Text = "Обработать";
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            this.btnProcess.SetBounds(400, 20, 120, 30);

            this.grpParams.Text = "Параметры";
            this.grpParams.SetBounds(10, 10, 230, 130); 
            this.grpParams.Controls.Add(this.lblThreshold);
            this.grpParams.Controls.Add(this.numThreshold);
            this.grpParams.Controls.Add(this.lblR1);
            this.grpParams.Controls.Add(this.numR1);
            this.grpParams.Controls.Add(this.lblR2);
            this.grpParams.Controls.Add(this.numR2);

            this.lblThreshold.Text = "Порог (Задание 1):";
            this.lblThreshold.SetBounds(10, 25, 130, 20);
            this.numThreshold.SetBounds(150, 23, 60, 22);
            this.numThreshold.Minimum = 0;
            this.numThreshold.Maximum = 255;
            this.numThreshold.Value = 128;

            this.lblR1.Text = "r1 (Задание 2):";
            this.lblR1.SetBounds(10, 55, 130, 20);
            this.numR1.SetBounds(150, 53, 60, 22);
            this.numR1.Minimum = 0;
            this.numR1.Maximum = 255;
            this.numR1.Value = 80;

            this.lblR2.Text = "r2 (Задание 2):";
            this.lblR2.SetBounds(10, 85, 130, 20);
            this.numR2.SetBounds(150, 83, 60, 22);
            this.numR2.Minimum = 0;
            this.numR2.Maximum = 255;
            this.numR2.Value = 160;

            this.ClientSize = new System.Drawing.Size(1200, 800); 
            this.Controls.Add(this.tableLayout);
            this.Controls.Add(this.grpParams);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnProcess);
            this.Text = "Лабораторная работа №4 (Задания 2, 3, 4)";
        }
    }
}