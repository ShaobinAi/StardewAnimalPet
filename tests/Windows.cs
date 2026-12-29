using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace StardewAnimal
{
    static partial class Tests
    {
        [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr hwnd,int msg,IntPtr key,IntPtr pt);
        static void Mouse(Form form,int msg,Point at,int key)
        {
            Point v=form.PointToClient(at);
            SendMessage(form.Handle,msg,(IntPtr)key,(IntPtr)((v.Y<<16)|(v.X&65535)));
        }
        static void Click(Form f,Point pt)
        {
            Mouse(f,0x201,pt,1); Mouse(f,0x202,pt,0);
        }
        static void MenuClick(PetApp app,string id)
        {
            app.Menu.Refresh();
            var control=app.Panel.Buttons.Find(t=>t.Id==id);
            Check(control!=null,"menu target "+id);
            var pt=control.Center;
            pt.X=pt.X*app.Menu.ClientSize.Width/Board.W;
            pt.Y=pt.Y*app.Menu.ClientSize.Height/(app.Menu.ShowingNotice?Board.NoticeHeight:Board.H);
            Click(app.Menu,app.Menu.PointToScreen(pt));
        }
        static void WindowChecks()
        {
            var dir=Path.GetFullPath("tests/tmp/live-"+Guid.NewGuid().ToString("N"));
            var startup=Path.Combine(dir,"Startup");
            using(var wake=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset))
            using(var app=new PetApp(dir,wake,true,startup))
            using(var steps=new Timer{Interval=160})
            {
                int n=0,limit=30;
                Exception issue=null;
                var p=app.Pet;
                var pet=app.PetWindow;
                Check(p.English&&p.Name=="White Chicken"&&p.DesktopText=="Click to pet, right-click for menu",
                      "English name and hint on first launch");
                Check(app.Menu.AccessibleName=="Copyright Notice"&&app.Menu.AccessibleDescription.Contains("unofficial fan project"),
                      "English notice on first launch");
                Check(app.Tray.ContextMenuStrip.Items["open"].Text=="Open Menu","English tray on first launch");
                Check(app.Menu.ShowingNotice&&app.Menu.AccessibleDescription==app.Panel.NoticeText,"notice opens on launch");
                Check(p.Work.Contains(app.Menu.Bounds),"startup notice inside work area");
                MenuClick(app,"close");
                Check(!app.Menu.Visible&&pet.Visible,"dismiss leaves pet running");
                Point first=new Point((int)p.X,(int)p.Y-8*p.Z);
                bool relocated=false;
                steps.Tick+=delegate
                {
                    try
                    {
                        if(--limit==0)throw new Exception("Window test timeout");
                        switch(n++)
                        {
                            case 0:
                                Console.WriteLine("Screen {0}, body {1}, backdrop {2}, point {3}",p.Work,pet.Bounds,app.Back.Bounds,first);
                                Console.WriteLine("Visible {0} / {1}, full screen {2}",pet.Visible,app.Back.Visible,Windows.FullScreen(Screen.PrimaryScreen.Bounds));
                                Check(pet.Visible&&app.Back.Visible,"visible layers");
                                Check(pet.Bounds.Contains(first),"window origin");
                                var hit=Windows.WindowFromPoint(first);
                                // The taskbar corner can be covered by a notification. Retry
                                // the identical hit test away from it in this test profile.
                                if(!relocated&&hit!=pet.Handle&&hit!=app.Back.Handle)
                                {
                                    Console.WriteLine("Initial hit {0}, actual bounds {1}. Retesting away from screen edge.",
                                        hit==IntPtr.Zero?"none":"other window",Windows.ActualBounds(pet.Handle));
                                    relocated=true;
                                    p.X=p.Work.Left+p.Work.Width*.65;p.Y=p.Work.Top+p.Work.Height*.65;
                                    p.Anchor();app.Display();
                                    first=new Point((int)p.X,(int)p.Y-8*p.Z);
                                    n--;break;
                                }
                                Check(hit==pet.Handle,"white hen hit target, got "+
                                    (hit==IntPtr.Zero?"no desktop window":hit==app.Back.Handle?"backdrop":"other window"));
                                Check(Windows.WindowFromPoint(new Point(pet.Left+2,pet.Top+2))!=pet.Handle,"transparent padding");
                                Click(pet,first);
                                Check(p.Bubble==Mood.Love&&p.Taps==1,"heart on release");
                                break;
                            case 1:
                                Click(pet,first);Click(pet,first);Click(pet,first);
                                Check(p.Taps==4&&p.Bubble==Mood.Annoyed,"four taps");
                                break;
                            case 2:
                                Point to=new Point(first.X-66,first.Y-36);
                                Mouse(pet,0x201,first,1);Mouse(pet,0x200,to,1);Mouse(pet,0x202,to,0);
                                Check(!p.Dragging&&p.X==to.X&&p.Y==to.Y+8*p.Z,"drag follows anchor");
                                Mouse(pet,0x204,to,2);Mouse(pet,0x205,to,0);
                                break;
                            case 3:
                                Check(app.Menu.Visible&&!app.Menu.ShowingNotice&&app.Menu.Bounds.Width>0,"context menu");
                                Check(p.Work.Contains(app.Menu.Bounds),"context menu fits monitor");
                                Check(app.Panel.Buttons.Count>10,"interactive panel");
                                MenuClick(app,"tab4");Check(p.S.SpeedPercent==75,"default speed");
                                Check(app.Panel.Startup==StartupState.Off&&!Directory.Exists(startup),"no startup entry by default");
                                MenuClick(app,"startup");
                                Check(app.Panel.Startup==StartupState.On&&File.Exists(Path.Combine(startup,"StardewAnimal.lnk")),
                                      "enable startup from options");
                                MenuClick(app,"lang-zh");
                                Check(!p.English&&app.Menu.Visible&&app.Panel.Page==4,"switch to Chinese in place");
                                MenuClick(app,"lang-en");
                                Check(p.English&&app.Menu.Visible&&app.Panel.Page==4,"switch to English in place");
                                Check(app.Tray.Text.Contains("White Chicken")&&
                                      app.Tray.ContextMenuStrip.Items["open"].Text=="Open Menu","English tray");
                                MenuClick(app,"lang-zh");
                                Check(app.Tray.Text.Contains("白鸡")&&
                                      app.Tray.ContextMenuStrip.Items["open"].Text=="打开菜单","Chinese tray");
                                MenuClick(app,"speed100");Check(p.S.SpeedPercent==100,"normal speed button");
                                MenuClick(app,"speed50");Check(p.S.SpeedPercent==50,"half speed button");
                                MenuClick(app,"tab1");MenuClick(app,"animal5");MenuClick(app,"tab0");MenuClick(app,"trick");
                                Check(!app.Menu.Visible&&p.Act==Activity.Pond,"select duck and swim");
                                Advance(p,2.5/p.ActionRate);app.Display();
                                break;
                            case 4:
                                Check(p.IsSwimming,"duck entered pond");
                                Point pond=new Point((int)p.PropX,(int)p.PropY+7*p.Z);
                                Check(Windows.WindowFromPoint(pond)!=app.Back.Handle,"pond is passive");
                                var shore=Windows.ActualBounds(app.Back.Handle);
                                var start=Windows.ActualBounds(pet.Handle);
                                Advance(p,.42/p.ActionRate);app.Display();
                                Check(Windows.ActualBounds(pet.Handle).X!=start.X,"duck swims across desktop");
                                Check(Windows.ActualBounds(app.Back.Handle)==shore,"native shoreline remains fixed");
                                app.Command("through");
                                Check(Windows.WindowFromPoint(new Point((int)p.X,(int)p.Y-8*p.Z))!=pet.Handle,"complete pass-through");
                                app.Command("hide");Check(!pet.Visible&&!app.Back.Visible,"hide both layers");
                                wake.Set();break;
                            case 5:
                                if(!app.Menu.Visible){n--;if(p.Time>15)throw new Exception("no recovery");break;}
                                Check(pet.Visible&&!app.Panel.Through&&!app.Menu.ShowingNotice,"relaunch recovers pet without repeating notice");
                                app.Command("top");Check(!pet.TopMost,"toggle topmost");
                                app.Command("top");app.Command("zoom3");
                                Console.WriteLine("Resized at scale {0}, width {1}, visible {2}",p.Z,pet.Width,pet.Visible);
                                Check(pet.Width==3*appStageWidth&&Windows.ActualBounds(pet.Handle)==pet.Bounds,"resized body");
                                app.Command("tab1");app.Command("animal8");
                                app.Command("tab0");app.Command("product");
                                Advance(p,2.4/p.ActionRate);app.Display();
                                break;
                            case 6:
                                Check(p.Drop>=0,"pickup available");
                                var at=new Point((int)p.PropX,(int)p.PropY-6*p.Z);
                                Check(Windows.WindowFromPoint(at)==pet.Handle,"milk hit target");
                                Click(pet,at); Check(p.Drop==-1&&p.S.Items[11]==1,"milk click");
                                app.Command("quit");break;
                        }
                    }
                    catch(Exception error){issue=error;steps.Stop();app.ExitThread();}
                };
                steps.Start();
                Application.Run(app);
                if(issue!=null)throw issue;
            }
            var got=new Journal(dir).Load();
            Check(got.Language=="zh","Chinese selection persisted after closing app");
            Check(got.Pet==8&&got.Items[11]==1&&got.Zoom==3&&got.SpeedPercent==50,"saved on exit");
            using(var again=new PetApp(dir,null,false,startup))
            {
                Check(again.Menu.ShowingNotice&&again.Menu.AccessibleName=="版权声明"&&
                      again.Menu.AccessibleDescription.Contains("非官方同人作品"),"saved Chinese on next launch");
                Check(Windows.GetForegroundWindow()!=again.Menu.Handle,"startup notice does not take focus");
                var at=new Point((int)again.Pet.X,(int)again.Pet.Y-8*again.Pet.Z);
                Mouse(again.PetWindow,0x204,at,2);Mouse(again.PetWindow,0x205,at,0);
                Check(again.Menu.Visible&&!again.Menu.ShowingNotice&&again.Panel.Buttons.Count>10,
                      "right-click replaces notice with normal menu");
                MenuClick(again,"tab4");
                MenuClick(again,"lang-en");
                Check(again.Panel.Startup==StartupState.On,"startup survives relaunch and language change");
                MenuClick(again,"startup");
                Check(again.Panel.Startup==StartupState.Off&&!File.Exists(Path.Combine(startup,"StardewAnimal.lnk")),
                      "disable startup from English options");
            }
        }
        const int appStageWidth=80;
    }
}
