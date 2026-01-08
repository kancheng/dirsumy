# DirSumy - Directory Analyzer & Image Gallery

<!-- 中文：目錄分析器與圖片相簿 -->

A Windows Forms application built with C# that allows you to analyze directory status and browse images in a gallery view. <!-- 中文：一個使用 C# 構建的 Windows Forms 應用程式，可分析目錄狀態並以相簿方式瀏覽圖片。-->

## 📸 Demo

![Demo](demo.gif)

<!-- 中文：功能演示動畫 -->

## ✨ Features

<!-- 中文：功能特性 -->

- **📁 Directory Selection** <!-- 中文：目錄選擇 -->
  - Browse and select any folder on your system
  - <!-- 中文：瀏覽並選擇系統上的任何資料夾 -->

- **📊 Directory Analysis** <!-- 中文：目錄分析 -->
  - View total file count
  - <!-- 中文：查看檔案總數 -->
  - Count image files automatically
  - <!-- 中文：自動統計圖片檔案數量 -->
  - Calculate total directory size with smart formatting (B, KB, MB, GB, TB)
  - <!-- 中文：計算目錄總大小，智能格式化顯示（B, KB, MB, GB, TB） -->
  - Display selected folder path
  - <!-- 中文：顯示選中的資料夾路徑 -->

- **🖼️ Image Gallery** <!-- 中文：圖片相簿 -->
  - Browse all images in the selected directory
  - <!-- 中文：瀏覽選中目錄中的所有圖片 -->
  - Support for multiple image formats: JPG, JPEG, PNG, GIF, BMP, WEBP, TIFF, ICO
  - <!-- 中文：支援多種圖片格式：JPG, JPEG, PNG, GIF, BMP, WEBP, TIFF, ICO -->
  - Image preview with automatic zoom to fit
  - <!-- 中文：圖片預覽，自動縮放以適應顯示區域 -->
  - Navigate through images using the file list
  - <!-- 中文：使用檔案列表瀏覽圖片 -->

## 🛠️ Technology Stack

<!-- 中文：技術棧 -->

- **.NET 6.0** - Cross-platform framework
- **Windows Forms** - Desktop UI framework
- **C#** - Programming language

## 📋 Prerequisites

<!-- 中文：系統需求 -->

- Windows OS
- .NET 6.0 SDK or later
- Visual Studio 2022 (recommended) or Visual Studio Code

## 🚀 Getting Started

<!-- 中文：快速開始 -->

### Installation

<!-- 中文：安裝 -->

1. Clone the repository:
   ```bash
   git clone <repository-url>
   cd dirsumy
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Build the project:
   ```bash
   dotnet build
   ```

### Running the Application

<!-- 中文：運行應用程式 -->

1. Run the application:
   ```bash
   dotnet run
   ```

   Or open the project in Visual Studio and press `F5`.

2. Click the **"選擇目錄"** (Select Folder) button to choose a directory.

3. The application will automatically:
   - Analyze the directory structure
   - Count all files and images
   - Calculate the total size
   - Display all images in the gallery

4. Click on any image in the left panel to view it in the preview area.

## 📖 Usage Guide

<!-- 中文：使用指南 -->

### Step 1: Select a Directory
Click the **"選擇目錄"** button and navigate to the folder you want to analyze.

### Step 2: View Directory Statistics
After selecting a directory, the application displays:
- Total file count
- Image file count
- Total directory size
- Selected folder path

### Step 3: Browse Images
- All images in the selected directory (including subdirectories) are listed in the left panel
- Click on any image name to preview it in the right panel
- Images are automatically scaled to fit the preview area

## 🎯 Supported Image Formats

<!-- 中文：支援的圖片格式 -->

- `.jpg` / `.jpeg`
- `.png`
- `.gif`
- `.bmp`
- `.webp`
- `.tiff`
- `.ico`

## 📁 Project Structure

<!-- 中文：專案結構 -->

```
dirsumy/
├── DirSumy.csproj      # Project configuration file
├── Program.cs           # Application entry point
├── Form1.cs             # Main form logic
├── Form1.Designer.cs    # Form designer file
├── demo.gif             # Demo animation
└── README.md            # This file
```

## 🔧 Building from Source

<!-- 中文：從源碼構建 -->

```bash
# Restore NuGet packages
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run

# Create a release build
dotnet build -c Release
```

## 📝 License

<!-- 中文：授權 -->

This project is open source and available under the MIT License.

## 🤝 Contributing

<!-- 中文：貢獻 -->

Contributions, issues, and feature requests are welcome! Feel free to check the [issues page](https://github.com/yourusername/dirsumy/issues).

## 👤 Author

<!-- 中文：作者 -->

Created with ❤️ using C# and Windows Forms.

---

**Note**: This application is designed for Windows OS only due to Windows Forms dependency.

<!-- 中文：注意：此應用程式僅適用於 Windows 作業系統，因為依賴 Windows Forms。-->
