// libs:
using System;
using Sys = Cosmos.Kernel.System;
using System.Drawing;
using Cosmos.Kernel.System.Graphics;
using Cosmos.Kernel.System.Graphics.Fonts;


namespace NumoOS
{
    public class Kernel : Sys.Kernel
    {
        private Shell? shell;
        protected override void BeforeRun()
        {
            Console.Clear();
            var devices = Sys.Storage.StorageManager.Devices;
            Sys.FileSystem.VfsManager.RegisterFileSystem("fat", new Sys.FileSystem.Fat.FatFileSystemType());

       
            bool mnt = Sys.FileSystem.VfsManager.TryMount("fat", "0", Sys.FileSystem.MountFlags.None, "/disk", out _);
            if (!mnt)
            {
                Sys.FileSystem.VfsManager.TryFormat("fat", "0", new Sys.FileSystem.Fat.FatFormatOptions());
                mnt = Sys.FileSystem.VfsManager.TryMount("fat", "0", Sys.FileSystem.MountFlags.None, "/disk", out _);
            }

            var config = new OsedcConfig();
            if (mnt) config.Load("/disk/osedc.cfg");
            var osedc = new OsedcMenu(config, "/disk/osedc.cfg");
            osedc.RunBootSequence();
            IFileSystem fs = (config.EnableDiskFS && mnt) ? new DiskFS() : new RamFS();

            shell = new Shell(this, config, mnt);

            if (config.EnableGUI)
            {
                var desktop = new Desktop(this, config, fs, mnt);
                desktop.RunLoop();
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  _   _                         ___  ____  \r\n\r\n | \\ | |_   _ _ __ ___   ___   / _ \\/ ___| \r\n |  \\| | | | | '_ ` _ \\ / _ \\ | | | \\___ \\ \r\n | |\\  | |_| | | | | | | (_) || |_| |___) |\r\n |_| \\_|\\__,_|_| |_| |_|\\___/  \\___/|____/ \r\n ------------------------------------------\r\n");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Type 'help' to get a list of commands.");
        }

        protected override void Run()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("NUMO>> ");
            Console.ForegroundColor = ConsoleColor.White;

            var input = Console.ReadLine();
            shell?.Execute(input);
        }
    }
}
