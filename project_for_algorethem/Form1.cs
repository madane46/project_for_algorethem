using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SortingComparer
{
    public partial class Form1 : Form
    {
        private int[] dataArray; // المصفوفة العشوائية
        private Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
            // تعيين نطاق الـ NumericUpDown من 1 إلى 100000
            nudCount.Minimum = 1;
            nudCount.Maximum = 100000;
            nudCount.Value = 1000; // قيمة افتراضية
        }

        // إنشاء مصفوفة عشوائية
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            int n = (int)nudCount.Value;
            dataArray = new int[n];
            for (int i = 0; i < n; i++)
            {
                dataArray[i] = rnd.Next(100, 1000);  // قيم عشوائية من 1 إلى 10000
            }
            lblStatus.Text = $"تم توليد مصفوفة عشوائية من الحجم {n}";
        }

        // زر بدء الفرز والمقارنة
        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (dataArray == null)
            {
                MessageBox.Show("يرجى إنشاء مصفوفة عشوائية أولاً", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // تعطيل عناصر التحكم أثناء المعالجة
            btnGenerate.Enabled = false;
            btnStart.Enabled = false;
            nudCount.Enabled = false;
            lblStatus.Text = "جارٍ الفرز...";

            // نسخ المصفوفة لكل خوارزمية
            var arr1 = (int[])dataArray.Clone();
            var arr2 = (int[])dataArray.Clone();
            var arr3 = (int[])dataArray.Clone();
            var arr4 = (int[])dataArray.Clone();
            var arr5 = (int[])dataArray.Clone();

            Stopwatch sw;
            double timeBubble, timeSelection, timeInsertion, timeMerge, timeQuick;

            // 1. الترتيب الفقاعي
            sw = Stopwatch.StartNew();
            await Task.Run(() => BubbleSort(arr1));
            sw.Stop();
            timeBubble = sw.Elapsed.TotalMilliseconds; // double لدقة أعلى
            lblBubbleTime.Text = timeBubble.ToString("F3") + " مللي ثانية"; // 3 منازل عشرية

            // 2. الترتيب بالاختيار
            sw.Restart();
            await Task.Run(() => SelectionSort(arr2));
            sw.Stop();
            timeSelection = sw.Elapsed.TotalMilliseconds;
            lblSelectionTime.Text = timeSelection.ToString("F3") + " مللي ثانية";

            // 3. الترتيب بالإدراج
            sw.Restart();
            await Task.Run(() => InsertionSort(arr3));
            sw.Stop();
            timeInsertion = sw.Elapsed.TotalMilliseconds;
            lblInsertionTime.Text = timeInsertion.ToString("F3") + " مللي ثانية";

            // 4. الترتيب بالدمج
            sw.Restart();
            await Task.Run(() => MergeSort(arr4));
            sw.Stop();
            timeMerge = sw.Elapsed.TotalMilliseconds;
            lblMergeTime.Text = timeMerge.ToString("F3") + " مللي ثانية";

            // 5. الترتيب السريع
            sw.Restart();
            await Task.Run(() => QuickSort(arr5, 0, arr5.Length - 1));
            sw.Stop();
            timeQuick = sw.Elapsed.TotalMilliseconds;
            lblQuickTime.Text = timeQuick.ToString("F3") + " مللي ثانية";

            // تحديد أفضل خوارزمية (الأقل زمنًا)
            double minTime = timeBubble;
            string bestAlg = "الترتيب الفقاعي";
            if (timeSelection < minTime) { minTime = timeSelection; bestAlg = "الترتيب بالاختيار"; }
            if (timeInsertion < minTime) { minTime = timeInsertion; bestAlg = "الترتيب بالإدراج"; }
            if (timeMerge < minTime) { minTime = timeMerge; bestAlg = "الترتيب بالدمج"; }
            if (timeQuick < minTime) { minTime = timeQuick; bestAlg = "الترتيب السريع"; }

            lblBestAlgName.Text = bestAlg;
            lblBestTimeValue.Text = minTime.ToString("F3") + " مللي ثانية";

            // إعادة تمكين عناصر التحكم
            lblStatus.Text = "انتهى الفرز.";
            btnGenerate.Enabled = true;
            btnStart.Enabled = true;
            nudCount.Enabled = true;
        }

        // خوارزمية الترتيب الفقاعي (محسنة)
        private void BubbleSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
        }

        // خوارزمية الترتيب بالاختيار
        private void SelectionSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }
                int temp = arr[i];
                arr[i] = arr[minIndex];
                arr[minIndex] = temp;
            }
        }

        // خوارزمية الترتيب بالإدراج
        private void InsertionSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 1; i < n; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }

        // خوارزمية الترتيب بالدمج
        private void MergeSort(int[] arr)
        {
            if (arr.Length <= 1) return;

            int mid = arr.Length / 2;
            int[] left = new int[mid];
            int[] right = new int[arr.Length - mid];
            Array.Copy(arr, 0, left, 0, mid);
            Array.Copy(arr, mid, right, 0, arr.Length - mid);

            MergeSort(left);
            MergeSort(right);
            Merge(left, right, arr);
        }

        private void Merge(int[] left, int[] right, int[] result)
        {
            int i = 0, j = 0, k = 0;
            while (i < left.Length && j < right.Length)
            {
                if (left[i] <= right[j])
                {
                    result[k++] = left[i++];
                }
                else
                {
                    result[k++] = right[j++];
                }
            }
            while (i < left.Length) result[k++] = left[i++];
            while (j < right.Length) result[k++] = right[j++];
        }

        // خوارزمية الترتيب السريع
        private void QuickSort(int[] arr, int low, int high)
        {
            if (low < high)
            {
                int pivotIndex = Partition(arr, low, high);
                QuickSort(arr, low, pivotIndex - 1);
                QuickSort(arr, pivotIndex + 1, high);
            }
        }

        private int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;
            for (int j = low; j < high; j++)
            {
                if (arr[j] < pivot)
                {
                    i++;
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }
            }
            int tempPivot = arr[i + 1];
            arr[i + 1] = arr[high];
            arr[high] = tempPivot;
            return i + 1;
        }
    }
}