using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;
namespace StardewAnimal
{
    static partial class Tests
    {
        static int count;
        static void Check(bool ok,string info)
        {
            count++;
            if(!ok)throw new InvalidOperationException(info);
        }
        [STAThread] public static int Main(string[] args)
        {
            try
            {
                if(args.Length>0&&args[0]=="--window"){Windows.Setup();WindowChecks();}
                else
                {
                    Saves();LegacyRoster();StartupChecks();
                    if(args.Length==0||args[0]!="--core")
                    {
                        using(var art=new Art())
                        {
                            Behavior(art);PondAndMenu(art);Water(art);Languages(art);
                            Scenes(art);Demo(art);PondDemo(art);
                        }
                    }
                }
                Console.WriteLine("PASS - {0} checks",count);
                return 0;
            }
            catch(Exception e){Console.Error.WriteLine(e.ToString());return 1;}
        }
    }
}
