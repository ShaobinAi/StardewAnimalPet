using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security;
using System.Text;

namespace StardewAnimal
{
    enum StartupState { Off, On, OtherCopy, Conflict, Unavailable }

    // The shortcut itself is the setting. A portable save never opts another
    // Windows account into launching the pet at sign-in.
    sealed class StartupShortcut
    {
        const string Description="StardewAnimal · Start with Windows";
        readonly string file,exe;

        public StartupShortcut(string directory,string executable)
        {
            if(!String.IsNullOrEmpty(directory))
                file=Path.Combine(directory,"StardewAnimal.lnk");
            exe=Path.GetFullPath(executable);
        }

        public StartupState Read()
        {
            if(file==null)return StartupState.Unavailable;
            try
            {
                FileAttributes attributes;
                try {attributes=File.GetAttributes(file);}
                catch(FileNotFoundException){return StartupState.Off;}
                catch(DirectoryNotFoundException){return StartupState.Off;}
                if((attributes&(FileAttributes.Directory|FileAttributes.ReparsePoint))!=0)return StartupState.Conflict;
                var link=(IShellLinkW)new ShellLink();
                try
                {
                    ((IPersistFile)link).Load(file,0);
                    var text=new StringBuilder(32768);
                    link.GetDescription(text,text.Capacity);
                    if(text.ToString()!=Description)return StartupState.Conflict;
                    text.Clear();
                    link.GetArguments(text,text.Capacity);
                    if(text.Length!=0)return StartupState.Conflict;
                    text.Clear();
                    link.GetPath(text,text.Capacity,IntPtr.Zero,0);
                    return String.Equals(text.ToString(),exe,StringComparison.OrdinalIgnoreCase)?
                        StartupState.On:StartupState.OtherCopy;
                }
                finally{Marshal.ReleaseComObject(link);}
            }
            catch(Exception error)
            {
                if(!AccessError(error))throw;
                return StartupState.Unavailable;
            }
        }

        public StartupState SetEnabled(bool enabled)
        {
            var state=Read();
            if(enabled&&state!=StartupState.Off&&state!=StartupState.OtherCopy)return state;
            if(!enabled&&state!=StartupState.On)return state;
            try
            {
                if(enabled)
                {
                    var folder=Path.GetDirectoryName(file);
                    Directory.CreateDirectory(folder);
                    var link=(IShellLinkW)new ShellLink();
                    try
                    {
                        link.SetPath(exe);
                        link.SetWorkingDirectory(Path.GetDirectoryName(exe));
                        link.SetDescription(Description);
                        ((IPersistFile)link).Save(file,true);
                    }
                    finally{Marshal.ReleaseComObject(link);}
                }
                else File.Delete(file);
            }
            catch(Exception error)
            {
                if(!AccessError(error))throw;
            }
            return Read();
        }

        static bool AccessError(Exception error)
        {
            return error is IOException || error is UnauthorizedAccessException ||
                error is SecurityException || error is COMException || error is ArgumentException;
        }

        // Native Unicode shell links support spaces and non-ASCII paths directly.
        [ComImport,Guid("00021401-0000-0000-C000-000000000046")]
        class ShellLink {}

        [ComImport,Guid("000214F9-0000-0000-C000-000000000046"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IShellLinkW
        {
            void GetPath([Out,MarshalAs(UnmanagedType.LPWStr)] StringBuilder output,int count,IntPtr data,uint flags);
            void GetIDList(out IntPtr list);
            void SetIDList(IntPtr list);
            void GetDescription([Out,MarshalAs(UnmanagedType.LPWStr)] StringBuilder output,int count);
            void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string description);
            void GetWorkingDirectory([Out,MarshalAs(UnmanagedType.LPWStr)] StringBuilder output,int count);
            void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string folder);
            void GetArguments([Out,MarshalAs(UnmanagedType.LPWStr)] StringBuilder output,int count);
            void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string args);
            void GetHotkey(out short hotkey);
            void SetHotkey(short hotkey);
            void GetShowCmd(out int mode);
            void SetShowCmd(int mode);
            void GetIconLocation([Out,MarshalAs(UnmanagedType.LPWStr)] StringBuilder output,int count,out int index);
            void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string path,int index);
            void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string path,uint reserved);
            void Resolve(IntPtr hwnd,uint flags);
            void SetPath([MarshalAs(UnmanagedType.LPWStr)] string path);
        }
    }
}
