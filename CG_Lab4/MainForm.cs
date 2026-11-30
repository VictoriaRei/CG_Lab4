using System;
using System.Drawing;
using System.Windows.Forms;

namespace CG_Lab4
{
    public partial class MainForm : Form
    {
        private Bitmap _original;

        public MainForm()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "Изображения|*.bmp;*.jpg;*.jpeg;*.png";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    using (var tmp = new Bitmap(dlg.FileName))
                        _original = new Bitmap(tmp);

                    pics[0].Image = _original;
                }
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (_original == null)
            {
                MessageBox.Show("Сначала загрузите изображение.");
                return;
            }

            int T = (int)numThreshold.Value;
            int r1 = (int)numR1.Value;
            int r2 = (int)numR2.Value;
            if (r1 > r2) { int t = r1; r1 = r2; r2 = t; }

            // 1. Серое
            var gray = ImageProcessor.ToGrayArray(_original);
            pics[1].Image = ImageProcessor.GrayArrayToBitmap(gray);

            // 2. Пороговая обработка (Задание 1)
            pics[2].Image = ImageProcessor.Threshold(gray, T);

            // 3. Яркостный срез с сохранением фона (Задание 2, вариант 4)
            pics[3].Image = ImageProcessor.BrightnessSliceKeepBackground(gray, r1, r2);

            // 4. Сглаживание 3x3 (Задание 3, вариант 1)
            pics[4].Image = ImageProcessor.MeanFilter3x3(gray);

            // 5. Дилатация (Задание 4, вариант 1)
            var binary = new byte[gray.GetLength(0), gray.GetLength(1)];
            for (int y = 0; y < binary.GetLength(0); y++)
                for (int x = 0; x < binary.GetLength(1); x++)
                    binary[y, x] = (byte)(gray[y, x] >= T ? 255 : 0);

            pics[5].Image = ImageProcessor.Dilate3x3(binary);
        }
    }
}