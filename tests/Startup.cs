using System;
using System.IO;
using System.Windows.Forms;

namespace StardewAnimal
{
    static partial class Tests
    {
        static void StartupChecks()
        {
            // Isolated paths only. Never read or modify the real sign-in folder.
            var dir=Path.GetFullPath("tests/tmp/startup-"+Guid.NewGuid().ToString("N"));
            string folder=Path.Combine(dir,"启动 目录"),link=Path.Combine(folder,"StardewAnimal.lnk");
            string pet=Path.Combine(dir,"桌面 伙伴.exe");
            var first=new StartupShortcut(folder,pet);
            Check(first.Read()==StartupState.Off&&!Directory.Exists(dir),"reading does not opt in");
            Check(new StartupShortcut("",pet).SetEnabled(true)==StartupState.Unavailable,"missing known folder");
            Directory.CreateDirectory(dir);
            File.Copy(Application.ExecutablePath,pet);
            Check(first.SetEnabled(true)==StartupState.On&&File.Exists(link),"create real Unicode Windows shortcut");
            var reopened=new StartupShortcut(folder,pet);
            Check(reopened.Read()==StartupState.On,"read after restart");
            Check(reopened.SetEnabled(true)==StartupState.On&&Directory.GetFiles(folder).Length==1,"idempotent enable");
            string other=Path.Combine(folder,"unrelated.txt");
            File.WriteAllText(other,"keep");
            var moved=new StartupShortcut(folder,Application.ExecutablePath);
            Check(moved.Read()==StartupState.OtherCopy,"recognize different installation");
            Check(moved.SetEnabled(false)==StartupState.OtherCopy&&first.Read()==StartupState.On,"leave other copy alone");
            Check(moved.SetEnabled(true)==StartupState.On&&first.Read()==StartupState.OtherCopy,"switch to current copy on request");
            Check(moved.SetEnabled(false)==StartupState.Off&&!File.Exists(link),"remove owned link");
            Check(File.ReadAllText(other)=="keep","unrelated files untouched");
            Check(first.SetEnabled(true)==StartupState.On,"create again");
            File.Delete(link);
            Check(first.Read()==StartupState.Off,"external removal is respected");
            File.WriteAllText(link,"not a StardewAnimal shortcut");
            Check(first.SetEnabled(true)!=StartupState.On&&first.SetEnabled(false)!=StartupState.On&&
                  File.ReadAllText(link)=="not a StardewAnimal shortcut","protect unrelated same-name file");
            var unavailable=new StartupShortcut(other,pet);
            Check(unavailable.SetEnabled(true)!=StartupState.On&&File.ReadAllText(other)=="keep","failure never appears enabled");
        }
    }
}
