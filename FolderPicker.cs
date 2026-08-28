using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace TRPatchTools
{
    /// <summary>
    /// Same folder picker the original TRPatch Tool uses (Vista IFileOpenDialog).
    /// Falls back to FolderBrowserDialog if COM is unavailable.
    /// </summary>
    internal static class FolderPicker
    {
        const int FOS_PICKFOLDERS = 0x20;
        const int FOS_FORCEFILESYSTEM = 0x40;
        const int FOS_PATHMUSTEXIST = 0x800;
        const int FOS_NOCHANGEDIR = 0x8;
        const uint SIGDN_FILESYSPATH = 0x80058000;
        const int ERROR_CANCELLED = unchecked((int)0x800704C7);

        public static string Show(IWin32Window owner, string selectedPath)
        {
            try
            {
                string path = ShowVista(owner != null ? owner.Handle : IntPtr.Zero, selectedPath);
                if (path != null)
                    return path;
                if (_cancelled)
                    return null;
            }
            catch
            {
            }

            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Please choose folder";
                dlg.ShowNewFolderButton = false;
                dlg.RootFolder = Environment.SpecialFolder.MyComputer;
                if (!string.IsNullOrEmpty(selectedPath) && Directory.Exists(selectedPath))
                    dlg.SelectedPath = selectedPath;
                if (dlg.ShowDialog(owner) == DialogResult.OK)
                    return dlg.SelectedPath;
            }
            return null;
        }

        static bool _cancelled;

        static string ShowVista(IntPtr owner, string selectedPath)
        {
            _cancelled = false;
            var dialog = (IFileOpenDialog)new FileOpenDialogRCW();
            uint options;
            dialog.GetOptions(out options);
            dialog.SetOptions(options | FOS_PICKFOLDERS | FOS_FORCEFILESYSTEM | FOS_PATHMUSTEXIST | FOS_NOCHANGEDIR);
            dialog.SetTitle("Please choose folder");
            if (!string.IsNullOrEmpty(selectedPath) && Directory.Exists(selectedPath))
            {
                IShellItem folder;
                Guid iid = typeof(IShellItem).GUID;
                if (SHCreateItemFromParsingName(selectedPath, IntPtr.Zero, ref iid, out folder) == 0)
                    dialog.SetFolder(folder);
            }
            int hr = dialog.Show(owner);
            if (hr == ERROR_CANCELLED)
            {
                _cancelled = true;
                return null;
            }
            if (hr != 0)
                return null;
            IShellItem result;
            dialog.GetResult(out result);
            string path;
            result.GetDisplayName(SIGDN_FILESYSPATH, out path);
            return path;
        }

        [ComImport]
        [Guid("DC1C5A9C-E88A-4DDE-A5A1-60F82A20AEF7")]
        class FileOpenDialogRCW { }

        [ComImport]
        [Guid("42F85136-DB7E-439C-85F1-E4075D135FC8")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IFileOpenDialog
        {
            [PreserveSig] int Show(IntPtr parent);
            void SetFileTypes();
            void SetFileTypeIndex();
            void GetFileTypeIndex();
            void Advise();
            void Unadvise();
            void SetOptions(uint fos);
            void GetOptions(out uint fos);
            void SetDefaultFolder();
            void SetFolder(IShellItem psi);
            void GetFolder();
            void GetCurrentSelection();
            void SetFileName();
            void GetFileName();
            void SetTitle([MarshalAs(UnmanagedType.LPWStr)] string title);
            void SetOkButtonLabel();
            void SetFileNameLabel();
            void GetResult(out IShellItem ppsi);
            void AddPlace();
            void SetDefaultExtension();
            void Close();
            void SetClientGuid();
            void ClearClientData();
            void SetFilter();
            void GetResults();
            void GetSelectedItems();
        }

        [ComImport]
        [Guid("43826D1E-E718-42EE-BC55-A1E261C37BFE")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IShellItem
        {
            void BindToHandler();
            void GetParent();
            void GetDisplayName(uint sigdnName, [MarshalAs(UnmanagedType.LPWStr)] out string ppszName);
            void GetAttributes();
            void Compare();
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = true)]
        static extern int SHCreateItemFromParsingName(
            [MarshalAs(UnmanagedType.LPWStr)] string pszPath,
            IntPtr pbc,
            [In] ref Guid riid,
            out IShellItem ppv);
    }
}
