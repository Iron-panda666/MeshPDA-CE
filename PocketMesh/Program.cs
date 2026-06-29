using System;
using System.Windows.Forms;

namespace PocketMesh
{
    static class Program
    {
        [MTAThread]
        static void Main()
        {
            Application.Run(new MainForm());
        }
    }
}
