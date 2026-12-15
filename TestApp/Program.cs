using log4net.Config;
using System;
using System.Diagnostics;
using System.Drawing.Text;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Policy;
using System.Threading;
using System.Windows.Forms;

namespace TestApp
{
    internal static class Program
    {
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SetCurrentProcessExplicitAppUserModelID(
                    string AppID);

        private static Mutex? mutex;

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);

        private const int SW_RESTORE = 9;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            SetCurrentProcessExplicitAppUserModelID("TestApp_UtilityKits");

            bool createdNew;
            mutex = new Mutex(true, "WinFormsApp1_Mutex", out createdNew);



            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Trace.TraceInformation("Initialize操作完了");
            try
            {
                string targetFontName = "Mgen+ 2p regular";
                string SystemFontName = SystemFonts.MenuFont.Name;
                // インストールされているフォントを取得
                InstalledFontCollection ifc = new InstalledFontCollection();

                // フォント名が存在するか判定（大文字・小文字を区別しない）
                bool isExist = ifc.Families.Any(f => f.Name.ToLower() == targetFontName.ToLower());
                bool isExist2 = ifc.Families.Any(f => f.Name.ToLower() == SystemFontName.ToLower());
                if (isExist) 
                {
                    Application.SetDefaultFont(new Font("Mgen+ 2p regular", 9F));
                }
                else if (isExist2) 
                {
                    Trace.TraceInformation("フォントが存在しません。現在のシステムフォントを使用します。");
                    Application.SetDefaultFont(new Font(SystemFontName, 9F));
                }
                else if (System.Environment.OSVersion.Version.Major == 10)
                {
                    Trace.TraceInformation("フォントが存在しません。Windows10/11のデフォルトフォントを使用します。");
                    Application.SetDefaultFont(new Font("Yu Gothic UI", 9F));
                }
                else 
                {
                    Trace.TraceInformation("フォントが存在しません。代替フォントを使用します。");
                    Application.SetDefaultFont(new Font("MS UI Gothic", 9F));
                }

                if (!createdNew) 
                { 
                    //MessageBox.Show("アプリケーションは既に実行中です。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Trace.TraceWarning("アプリケーションはすでに実行中です。既存のウィンドウを開きます。");
                    return;
                }
                // ログ保存先のディレクトリを作成
                Directory.CreateDirectory(
                    Path.Combine(Environment.CurrentDirectory, "log")
                );

                // log4netの初期化
                XmlConfigurator.Configure();

                ApplicationConfiguration.Initialize();

                Trace.TraceInformation(
    $"CurrentDirectory: {Environment.CurrentDirectory}"
);

                Trace.TraceInformation(
                    $"BaseDirectory: {AppDomain.CurrentDomain.BaseDirectory}"
                );

                Application.Run(new Form1());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            finally
            {
                if (createdNew)
                {
                    mutex!.ReleaseMutex();
                }

                mutex?.Dispose();
            }


        }





    }
}