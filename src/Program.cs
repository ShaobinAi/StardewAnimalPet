using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Media;
using System.Threading;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using Timer=System.Windows.Forms.Timer;

[assembly: AssemblyTitle("StardewAnimal")]
[assembly: AssemblyDescription("StardewAnimal · Desktop Pets")]
[assembly: AssemblyVersion("1.4.0.0")]
[assembly: AssemblyFileVersion("1.4.0.0")]
[assembly: ComVisible(false)]

namespace StardewAnimal
{
    sealed class PetError : Exception
    {
        public readonly string English;
        public PetError(string zh,string en):base(zh){English=en;}
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            const string name=@"Local\StardewAnimal.Windows.Pet.1";
            bool first;
            using(var gate=new Mutex(true,name,out first))
            using(var wake=new EventWaitHandle(false,EventResetMode.AutoReset,name+".Show"))
            {
                if(!first){wake.Set();return;}
                Windows.Setup();
                string folder=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"save");
                try
                {
                    var startup=Environment.GetFolderPath(Environment.SpecialFolder.Startup,Environment.SpecialFolderOption.DoNotVerify);
                    using(var app=new PetApp(folder,wake,true,startup))Application.Run(app);
                }
                catch(Exception ex)
                {
                    bool english=new Journal(folder).Load().Language=="en";
                    string error=english?"StardewAnimal could not start.":"启动桌宠时遇到问题。";
                    var detail=english&&ex is PetError?((PetError)ex).English:ex.Message;
                    MessageBox.Show(error+"\r\n"+detail,"StardewAnimal",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                }
            }
        }
    }

    sealed class PetApp : ApplicationContext
    {
        public readonly Layer Back=new Layer(true),PetWindow=new Layer(false);
        public readonly MenuWindow Menu;
        public readonly Life Pet;
        public readonly Board Panel;
        readonly Art art=new Art();
        readonly Stage stage;
        readonly Journal journal;
        readonly StartupShortcut startup;
        internal readonly NotifyIcon Tray;
        readonly Icon icon;
        readonly ContextMenuStrip trayMenu;
        readonly EventWaitHandle wake;
        readonly Timer ticker=new Timer();
        readonly Stopwatch clock=Stopwatch.StartNew();
        readonly double noticeUntil;
        readonly Dictionary<string,SoundPlayer> players=new Dictionary<string,SoundPlayer>();
        Point pressed,offset;
        bool holding,hidden,blocked,disposed;
        double then,nextScreen,nextSave,nextMenu,overrideUntil;
        public PetApp(string folder,EventWaitHandle wake,bool withTray,string startupFolder)
        {
            this.wake=wake;
            startup=new StartupShortcut(startupFolder,Application.ExecutablePath);
            journal=new Journal(folder);
            var settings=journal.Load();
            var screen=settings.Placed?Screen.FromPoint(new Point(settings.X,settings.Y)):Screen.PrimaryScreen;
            Pet=new Life(settings,screen.WorkingArea,Environment.TickCount);
            Pet.PlaySound=Voice;
            Pet.Changed=Schedule;
            stage=new Stage(art,Pet);
            Panel=new Board(art,Pet);
            Menu=new MenuWindow(Panel,Pet,Command);
            PetWindow.MouseDown+=MouseDown;
            PetWindow.MouseMove+=MouseMove;
            PetWindow.MouseUp+=MouseUp;
            PetWindow.MouseCaptureChanged+=delegate{
                if(holding&&!PetWindow.Capture&&Control.MouseButtons==MouseButtons.None)
                    Release(Cursor.Position,false);
            };
            Back.TopMost=PetWindow.TopMost=settings.Top;
            PetWindow.Owner=Back;
            if(withTray)
            {
                using(Stream s=Art.Resource("StardewAnimal.ico"))icon=new Icon(s,32,32);
                trayMenu=new ContextMenuStrip();
                TrayItem("open","打开菜单","Open Menu",delegate{Restore(false);Menu.Open();});
                TrayItem("call","叫到鼠标旁","Call to Cursor",delegate{Restore(true);});
                TrayItem("pet","轻轻摸头","Pet Animal",delegate{Restore(false);Pet.Tap();});
                var pass=TrayItem("through","鼠标穿透","Click-through",delegate{Command("through");});
                var sound=TrayItem("sound","动物声音","Animal Sounds",delegate{Command("sound");});
                TrayItem("show","隐藏桌宠","Hide Pet",delegate{if(hidden||blocked)Restore(false);else HidePet();});
                trayMenu.Items.Add(new ToolStripSeparator());
                TrayItem("exit","退出 StardewAnimal","Exit StardewAnimal",delegate{ExitThread();});
                trayMenu.Opening+=delegate{
                    pass.Checked=Panel.Through;sound.Checked=Pet.S.Sound;
                    UpdateTray();
                };
                Tray=new NotifyIcon{Icon=icon,Text="StardewAnimal",ContextMenuStrip=trayMenu,Visible=true};
                UpdateTray();
                Tray.MouseClick+=delegate(object sender,MouseEventArgs e){
                    if(e.Button==MouseButtons.Left){Restore(false);Menu.Open();}
                };
            }
            if(!File.Exists(Path.Combine(folder,"pet.json")))Pet.Message("左键摸头  右键菜单","Click to pet, right-click for menu",5);
            nextSave=10;
            overrideUntil=8;
            Display();
            Menu.Open(startup:true);
            noticeUntil=clock.Elapsed.TotalSeconds+15;
            ticker.Interval=32;ticker.Tick+=Update;
            then=clock.Elapsed.TotalSeconds;ticker.Start();
        }
        ToolStripMenuItem TrayItem(string id,string zh,string en,EventHandler action)
        {
            var item=new ToolStripMenuItem(zh,null,action){Name=id,Tag=new Phrase(zh,en)};
            trayMenu.Items.Add(item);
            return item;
        }
        void UpdateTray()
        {
            if(Tray==null)return;
            foreach(ToolStripItem item in trayMenu.Items)
                if(item.Tag is Phrase)item.Text=Pet.Local((Phrase)item.Tag);
            if(hidden||blocked)trayMenu.Items["show"].Text=Pet.Local("显示桌宠","Show Pet");
            Tray.Text=TrayText;
        }
        string TrayText
        {
            get
            {
                string name="StardewAnimal · "+Pet.Name;
                // Use the longer farm animal mood descriptions where there is room.
                if(Pet.English&&Pet.BubbleTime>0)
                {
                    if(Pet.Bubble==Mood.Annoyed)return name+" looks grumpy.";
                    if(Pet.Bubble==Mood.Love&&Pet.Drop<0)return name+" looks really happy today!";
                }
                return name+" · "+Pet.Status;
            }
        }
        void Voice(string id)
        {
            try
            {
                SoundPlayer player;
                if(!players.TryGetValue(id,out player))
                {
                    player=new SoundPlayer(Art.Resource(id+".wav"));
                    player.Load();players[id]=player;
                }
                player.Play();
            }
            catch(InvalidOperationException){Pet.S.Sound=false;Pet.Message("声音暂时不可用","Sound is unavailable.",2);}
            catch(System.ComponentModel.Win32Exception){Pet.S.Sound=false;}
        }
        void Schedule(){nextSave=Math.Min(nextSave,clock.Elapsed.TotalSeconds+.38);}
        void Save()
        {
            bool ok=journal.Save(Pet.S);
            if(!ok&&!Panel.SaveFailed)Pet.Message("存档失败，请检查目录权限","Can't save in this folder.",6);
            Panel.SaveFailed=!ok;
            nextSave=clock.Elapsed.TotalSeconds+30;
        }
        public void Display()
        {
            if(disposed||hidden||blocked)return;
            stage.Draw();
            int x=(int)Math.Round(Pet.X),y=(int)Math.Round(Pet.Y),z=Pet.Z;
            bool text=Pet.ToastTime>0||Pet.Reminder>0;
            int crop=text||Pet.Act==Activity.Pond||Pet.Act==Activity.Ball||Pet.Act==Activity.Butterfly?0:60;
            Back.ShowFrame(stage.Scenery,stage.Origin,z,text?(Action<Graphics>)stage.Label:null,crop);
            PetWindow.ShowFrame(stage.Body,new Point(x-Stage.Fx*z,y-Stage.Fy*z),z,null);
            if(!Back.Visible)Back.Show();
            if(!PetWindow.Visible)PetWindow.Show();
        }
        void HidePet()
        {
            hidden=true;
            Menu.Hide();PetWindow.Hide();Back.Hide();
            Save();
        }
        public void Restore(bool move)
        {
            hidden=blocked=false;
            overrideUntil=clock.Elapsed.TotalSeconds+8;
            if(Panel.Through){Panel.Through=false;PetWindow.IgnoreMouse(false);}
            if(move)
            {
                Point pt=Cursor.Position;
                Pet.MoveTo(Screen.FromPoint(pt).WorkingArea,pt.X,pt.Y+Pet.Z*12,false);
            }
            Display();
        }
        void Screens(double now)
        {
            nextScreen=now+1;
            Pet.SetClock(DateTime.Now);
            Screen sc=Screen.FromPoint(new Point((int)Pet.X,(int)Pet.Y));
            if(sc.WorkingArea!=Pet.Work&&!Pet.Dragging)
            {
                Pet.Stop();Pet.SetWork(sc.WorkingArea);Pet.ClampPosition();Pet.Anchor();
                if(Menu.Visible)Menu.Open(Menu.ShowingNotice);
            }
            bool full=Pet.S.AutoHide&&now>overrideUntil&&(!Menu.Visible||Menu.ShowingNotice)&&!holding&&Windows.FullScreen(sc.Bounds);
            if(full!=blocked)
            {
                blocked=full;
                if(full){Menu.Hide();PetWindow.Hide();Back.Hide();}
                else Display();
            }
            if(Tray!=null)Tray.Text=TrayText;
        }
        void Update(object sender,EventArgs args)
        {
            double now=clock.Elapsed.TotalSeconds,dt=Math.Min(.2,now-then);
            then=now;
            if(wake!=null&&wake.WaitOne(0)){Restore(false);Menu.Open();}
            if(Menu.ShowingNotice&&now>=noticeUntil)Menu.Hide();
            if(now>=nextSave)Save();
            if(!hidden&&now>=nextScreen)Screens(now);
            if(hidden||blocked){ticker.Interval=300;return;}
            bool animate=!holding||Pet.Dragging;
            if(animate)Pet.Tick(dt,Cursor.Position);
            bool still=Pet.Act==Activity.Rest||Pet.Act==Activity.Sleep;
            bool quiet=still&&Pet.Drop<0&&Pet.BubbleTime<=0;
            ticker.Interval=holding?24:quiet?(Pet.Weather==Sky.Clear?125:50):32;
            if(animate)Display();
            if(Menu.Visible&&now>nextMenu){Menu.Invalidate();nextMenu=now+.35;}
        }
        void MouseDown(object sender,MouseEventArgs e)
        {
            if(e.Button==MouseButtons.Right)
            {
                if(Menu.Visible&&!Menu.ShowingNotice)Menu.Hide();else Menu.Open();
                return;
            }
            if(e.Button!=MouseButtons.Left)return;
            Menu.Hide();
            Point pt=PetWindow.PointToScreen(e.Location);
            if(stage.OnItem(pt)){Pet.Collect(true);Display();return;}
            BeginHold(pt);
        }
        void BeginHold(Point pt)
        {
            holding=true;pressed=pt;
            offset=new Point((int)Pet.X-pt.X,(int)Pet.Y-pt.Y);
            PetWindow.Capture=true;
        }
        void MouseMove(object sender,MouseEventArgs e)
        {
            if(!holding)return;
            Point pt=PetWindow.PointToScreen(e.Location);
            if(!Pet.Dragging && Math.Abs(pt.X-pressed.X)+Math.Abs(pt.Y-pressed.Y)<6)return;
            Pet.MoveTo(Screen.FromPoint(pt).WorkingArea,pt.X+offset.X,pt.Y+offset.Y,true);
            Display();
        }
        void MouseUp(object sender,MouseEventArgs e)
        {
            if(!holding||e.Button!=MouseButtons.Left)return;
            Release(PetWindow.PointToScreen(e.Location),true);
        }
        void Release(Point pt,bool pet)
        {
            holding=false;PetWindow.Capture=false;
            if(Pet.Dragging)Pet.MoveTo(Screen.FromPoint(pt).WorkingArea,pt.X+offset.X,pt.Y+offset.Y,false);
            else if(pet)Pet.Tap();
            Display();
        }
        void ChangeStartup()
        {
            bool enable=Panel.Startup!=StartupState.On;
            Panel.Startup=startup.SetEnabled(enable);
            if(Panel.Startup==StartupState.Conflict)
                Pet.Message("存在同名快捷方式，已保留","Shortcut name already in use",4);
            else if(Panel.Startup!=(enable?StartupState.On:StartupState.Off))
                Pet.Message("无法修改自启动，请检查权限","Can't change startup settings",4);
            else if(enable)
                Pet.Message("已开启开机自启动","Start with Windows is on",2);
            else
                Pet.Message("已关闭开机自启动","Start with Windows is off",2);
            Menu.Invalidate();
            Display();
        }
        public void Command(string id)
        {
            if(id=="quit"){ExitThread();return;}
            if(id=="hide"){HidePet();return;}
            if(id=="close"){Menu.Hide();return;}
            if(id=="rename"){Menu.Rename();return;}
            if(id=="tab4")Panel.Startup=startup.Read();
            if(id=="startup"){ChangeStartup();return;}
            bool wasEnglish=Pet.English;
            bool close=Panel.Hit(id);
            if(Pet.English!=wasEnglish)UpdateTray();
            if(id=="top"){Back.TopMost=PetWindow.TopMost=Pet.S.Top;}
            if(id=="through")
            {
                PetWindow.IgnoreMouse(Panel.Through);
                if(Panel.Through)Pet.Message("点托盘小鸡恢复操作","Click the tray icon to interact.",4);
            }
            if(id=="sound"&&Pet.S.Sound)Voice(Pet.Pet.Voice??"splash");
            if(close)Menu.Hide();else Menu.Invalidate();
            Display();Schedule();
        }
        protected override void ExitThreadCore()
        {
            ticker.Stop();base.ExitThreadCore();
        }
        protected override void Dispose(bool disposing)
        {
            if(disposing&&!disposed)
            {
                disposed=true;
                ticker.Dispose();
                Pet.Collect(false);
                Save();
                if(Tray!=null){Tray.Visible=false;Tray.Dispose();trayMenu.Dispose();icon.Dispose();}
                Menu.Dispose();PetWindow.Dispose();Back.Dispose();
                Panel.Dispose();stage.Dispose();art.Dispose();
                foreach(var s in players.Values){s.Stream.Dispose();s.Dispose();}
            }
            base.Dispose(disposing);
        }
    }
}
