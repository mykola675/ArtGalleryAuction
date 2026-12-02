using System;
using System.Windows.Forms;

namespace ArtGalleryAuction
{
    internal static class Program
    {
        /// <summary>
        /// Точка входу в програму.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
