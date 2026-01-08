using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace DirSumy
{
    public partial class Form1 : Form
    {
        private string selectedFolderPath = string.Empty;
        private List<string> imageFiles = new List<string>();
        private readonly string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".tiff", ".ico" };

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "請選擇要分析的目錄";
                folderDialog.ShowNewFolderButton = false;

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedFolderPath = folderDialog.SelectedPath;
                    txtFolderPath.Text = selectedFolderPath;
                    AnalyzeFolder(selectedFolderPath);
                }
            }
        }

        private void AnalyzeFolder(string folderPath)
        {
            try
            {
                // 清空之前的數據
                imageFiles.Clear();
                listBoxImages.Items.Clear();
                pictureBoxMain.Image = null;

                if (!Directory.Exists(folderPath))
                {
                    MessageBox.Show("目錄不存在！", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 獲取所有文件
                string[] allFiles = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories);
                
                // 統計文件數量
                int totalFileCount = allFiles.Length;

                // 篩選圖片文件
                imageFiles = allFiles
                    .Where(file => imageExtensions.Contains(Path.GetExtension(file).ToLowerInvariant()))
                    .OrderBy(file => file)
                    .ToList();

                // 計算總大小
                long totalSize = 0;
                foreach (string file in allFiles)
                {
                    try
                    {
                        FileInfo fileInfo = new FileInfo(file);
                        totalSize += fileInfo.Length;
                    }
                    catch
                    {
                        // 忽略無法訪問的文件
                    }
                }

                // 更新UI顯示
                lblFileCount.Text = $"檔案數量：{totalFileCount:N0}";
                lblImageCount.Text = $"圖片數量：{imageFiles.Count:N0}";
                lblTotalSize.Text = $"總大小：{FormatFileSize(totalSize)}";
                lblFolderPath.Text = $"路徑：{folderPath}";

                // 更新圖片列表
                foreach (string imageFile in imageFiles)
                {
                    listBoxImages.Items.Add(Path.GetFileName(imageFile));
                }

                if (imageFiles.Count > 0)
                {
                    listBoxImages.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"分析目錄時發生錯誤：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void listBoxImages_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxImages.SelectedIndex >= 0 && listBoxImages.SelectedIndex < imageFiles.Count)
            {
                string selectedImagePath = imageFiles[listBoxImages.SelectedIndex];
                LoadImage(selectedImagePath);
            }
        }

        private void LoadImage(string imagePath)
        {
            try
            {
                if (File.Exists(imagePath))
                {
                    // 釋放之前的圖片資源
                    if (pictureBoxMain.Image != null)
                    {
                        pictureBoxMain.Image.Dispose();
                        pictureBoxMain.Image = null;
                    }

                    // 載入新圖片
                    using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                    {
                        Image img = Image.FromStream(fs);
                        pictureBoxMain.Image = new Bitmap(img);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"載入圖片時發生錯誤：{ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                pictureBoxMain.Image = null;
            }
        }

        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 釋放圖片資源
            if (pictureBoxMain.Image != null)
            {
                pictureBoxMain.Image.Dispose();
            }
            base.OnFormClosing(e);
        }
    }
}
