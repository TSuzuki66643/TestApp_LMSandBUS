using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestApp
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            this.MaximizeBox = false;
            InitializeComponent();
            Option();
        }

        private void Option()
        {


        }

        private void button1_Click(object sender, EventArgs e)
        {
            // アプリケーションの実行フォルダ
            string appPath = AppDomain.CurrentDomain.BaseDirectory;

            // Windowsに登録されているドキュメントフォルダを取得
            // OneDriveにリダイレクトされている場合も対応
            string documentsPath = Environment.GetFolderPath(
                Environment.SpecialFolder.MyDocuments
            );

            // バックアップ先フォルダ
            string backupPath = Path.Combine(
                documentsPath,
                "LMS_Backup"
            );

            // フォルダが存在しない場合は作成
            Directory.CreateDirectory(backupPath);

            // コピー元・コピー先
            string sourceFile = Path.Combine(appPath, "Config.ini");
            string destinationFile = Path.Combine(
                backupPath,
                textBox1.Text + ".ini"
            );

            // ファイルをコピー
            File.Copy(sourceFile, destinationFile, true);

            this.Close();
        }
    }
}
