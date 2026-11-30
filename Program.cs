using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Fortodesk
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            // ===== 单实例检测 =====
            bool createdNew;
            System.Threading.Mutex mutex;
            try
            {
                mutex = new System.Threading.Mutex(true, "Global\\FortodeskControllerMutex_UniqueKey", out createdNew);
            }
            catch (System.Threading.AbandonedMutexException)
            {
                // ★ 前一实例崩溃/被强杀后，互斥会处于废弃状态，构造抛
                // AbandonedMutexException——但此时所有权其实已归本实例。
                // 接回句柄按"已获得"处理；原先没人接这个异常，程序恰好
                // 在最需要重启的时候反而起不来
                createdNew = true;
                mutex = System.Threading.Mutex.OpenExisting("Global\\FortodeskControllerMutex_UniqueKey");
            }
            using (mutex)
            {
                if (!createdNew)
                {
                    MessageBox.Show("程序已经在运行中，不能重复启动！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            } // using结束时自动释放mutex
        }
    }
}
