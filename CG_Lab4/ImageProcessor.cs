using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CG_Lab4
{
    public static class ImageProcessor
    {
        // ---------- Вспомогательные: Bitmap <-> массивы ----------

        // Читаем Bitmap в массив байт (яркость, 1 канал)
        public static byte[,] ToGrayArray(Bitmap bmp)
        {
            int w = bmp.Width, h = bmp.Height;
            var result = new byte[h, w];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Color c = bmp.GetPixel(x, y);
                    result[y, x] = (byte)Math.Min(255,
                        0.299 * c.R + 0.587 * c.G + 0.114 * c.B);
                }
            }
            return result;
        }

        // Превращаем массив яркостей в Bitmap (ч/б)
        public static Bitmap GrayArrayToBitmap(byte[,] arr)
        {
            int h = arr.GetLength(0), w = arr.GetLength(1);
            var bmp = new Bitmap(w, h);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    byte v = arr[y, x];
                    bmp.SetPixel(x, y, Color.FromArgb(v, v, v));
                }
            return bmp;
        }

        // ---------- Задание 1: пороговая обработка ----------

        public static Bitmap Threshold(byte[,] gray, int threshold)
        {
            int h = gray.GetLength(0), w = gray.GetLength(1);
            var result = new byte[h, w];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    result[y, x] = (byte)(gray[y, x] >= threshold ? 255 : 0);
            return GrayArrayToBitmap(result);
        }

        // ---------- Задание 2 (вариант 4): яркостный срез с сохранением фона ----------

        public static Bitmap BrightnessSliceKeepBackground(byte[,] gray, int r1, int r2)
        {
            int h = gray.GetLength(0), w = gray.GetLength(1);
            var result = new byte[h, w];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int v = gray[y, x];
                    result[y, x] = (byte)((v >= r1 && v <= r2) ? 255 : v);
                }
            return GrayArrayToBitmap(result);
        }

        // ---------- Задание 3 (вариант 1): линейная масочная фильтрация 3x3 ----------
        public static Bitmap MeanFilter3x3(byte[,] gray)
        {
            int h = gray.GetLength(0), w = gray.GetLength(1);
            var result = new byte[h, w];

            // "Безопасное" чтение пикселя — копирование крайних рядов
            Func<int, int, int> get = (y, x) =>
            {
                if (y < 0) y = 0;
                if (y >= h) y = h - 1;
                if (x < 0) x = 0;
                if (x >= w) x = w - 1;
                return gray[y, x];
            };

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int sum = 0;
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                            sum += get(y + dy, x + dx);
                    int v = sum / 9;             // B = 1/9
                    if (v < 0) v = 0;
                    if (v > 255) v = 255;
                    result[y, x] = (byte)v;
                }
            }
            return GrayArrayToBitmap(result);
        }

        // ---------- Задание 4: дилатация ----------
        public static Bitmap Dilate3x3(byte[,] binary)
        {
            int h = binary.GetLength(0), w = binary.GetLength(1);
            var result = new byte[h, w];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    byte maxVal = 0;
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int yy = y + dy, xx = x + dx;
                            if (yy < 0 || yy >= h || xx < 0 || xx >= w) continue;
                            if (binary[yy, xx] > maxVal) maxVal = binary[yy, xx];
                        }
                    }
                    result[y, x] = maxVal;
                }
            }
            return GrayArrayToBitmap(result);
        }

        // ---------- Универсальная дилатация  ----------
        public static Bitmap Dilate(byte[,] binary, bool[,] se, Point anchor)
        {
            int h = binary.GetLength(0), w = binary.GetLength(1);
            int sh = se.GetLength(0), sw = se.GetLength(1);
            var result = new byte[h, w];

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    byte maxVal = 0;
                    for (int j = 0; j < sh; j++)
                        for (int i = 0; i < sw; i++)
                        {
                            if (!se[j, i]) continue;
                            int yy = y + (j - anchor.Y);
                            int xx = x + (i - anchor.X);
                            if (yy < 0 || yy >= h || xx < 0 || xx >= w) continue;
                            if (binary[yy, xx] > maxVal) maxVal = binary[yy, xx];
                        }
                    result[y, x] = maxVal;
                }
            return GrayArrayToBitmap(result);
        }

        // Перевод бинарного изображения (0/255) в bool[,] для морфологии
        public static bool[,] ToBoolBinary(byte[,] gray, int threshold)
        {
            int h = gray.GetLength(0), w = gray.GetLength(1);
            var result = new bool[h, w];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    result[y, x] = gray[y, x] >= threshold;
            return result;
        }
    }
}
