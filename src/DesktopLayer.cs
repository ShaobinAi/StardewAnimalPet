using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace StardewAnimal
{
    static class Windows
    {
        [StructLayout(LayoutKind.Sequential)]
        struct Edges {public int x1,y1,x2,y2;}
        [DllImport("user32.dll")]static extern bool SetProcessDpiAwarenessContext(IntPtr context);
        [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")]static extern IntPtr MonitorFromPoint(Point pt,int flags);
        [DllImport("shcore.dll")]static extern int GetDpiForMonitor(IntPtr monitor,int kind,out uint dpiX,out uint dpiY);
        [DllImport("user32.dll")]internal static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")]internal static extern IntPtr WindowFromPoint(Point point);
        [DllImport("user32.dll")]internal static extern int GetWindowLong(IntPtr handle,int index);
        [DllImport("user32.dll")]internal static extern int SetWindowLong(IntPtr handle,int index,int flags);
        [DllImport("user32.dll")]static extern int GetClassName(IntPtr handle,StringBuilder name,int n);
        [DllImport("user32.dll")]static extern bool GetWindowRect(IntPtr handle,out Edges r);
        [DllImport("user32.dll")]static extern bool IsZoomed(IntPtr handle);
        public static Rectangle ActualBounds(IntPtr handle)
        {
            Edges r;
            if(!GetWindowRect(handle,out r))return Rectangle.Empty;
            return Rectangle.FromLTRB(r.x1,r.y1,r.x2,r.y2);
        }
        public static void Setup()
        {
            try{if(!SetProcessDpiAwarenessContext(new IntPtr(-4)))SetProcessDPIAware();}
            catch(EntryPointNotFoundException){SetProcessDPIAware();}
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
        }
        public static float Scale(Point pt)
        {
            try
            {
                uint dx,dy;
                if(GetDpiForMonitor(MonitorFromPoint(pt,2),0,out dx,out dy)==0)return Math.Max(1,dx/96f);
            }
            catch(EntryPointNotFoundException){}catch(DllNotFoundException){}
            return 1;
        }
        public static bool FullScreen(Rectangle monitor)
        {
            IntPtr handle=GetForegroundWindow();
            Edges r;
            if(IsZoomed(handle)||!GetWindowRect(handle,out r)||r.x1!=monitor.Left||r.y1!=monitor.Top||r.x2!=monitor.Right||r.y2!=monitor.Bottom)return false;
            var name=new StringBuilder(128);
            GetClassName(handle,name,name.Capacity);
            string cls=name.ToString();
            return cls!="WorkerW"&&cls!="Progman"&&cls!="Shell_TrayWnd"&&(GetWindowLong(handle,-16)&0xc00000)==0;
        }
    }

    sealed class Layer : Form
    {
        const int SkipMouse=0x20;
        bool transparent;
        public Layer(bool transparent)
        {
            this.transparent=transparent;
            Text="StardewAnimal";
            FormBorderStyle=FormBorderStyle.None;
            ShowInTaskbar=false;
            StartPosition=FormStartPosition.Manual;
            AutoScaleMode=AutoScaleMode.None;
            SetStyle(ControlStyles.StandardDoubleClick,false);
            TopMost=true; Cursor=Cursors.Hand;
        }
        protected override bool ShowWithoutActivation{get{return true;}}
        protected override void WndProc(ref Message m)
        {
            if(m.Msg==0x21){m.Result=new IntPtr(3);return;} // MA_NOACTIVATE
            base.WndProc(ref m);
        }
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp=base.CreateParams;
                cp.ExStyle|=0x08080080|(transparent?SkipMouse:0);
                return cp;
            }
        }
        public void IgnoreMouse(bool value)
        {
            if(transparent==value)return;
            transparent=value;
            if(IsHandleCreated)
            {
                int style=Windows.GetWindowLong(Handle,-20);
                Windows.SetWindowLong(Handle,-20,value?style|SkipMouse:style&~SkipMouse);
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        struct Info
        {
            public int size,w,h;
            public short count,depth;
            public int compression,bytes,xppm,yppm,used,important;
        }
        [StructLayout(LayoutKind.Sequential,Pack=1)]
        struct Blend {public byte op,flags,alpha,format;}
        [DllImport("user32.dll",SetLastError=true)]
        static extern bool UpdateLayeredWindow(IntPtr window,IntPtr dest,ref Point location,ref Size dim,
            IntPtr src,ref Point from,int key,ref Blend blend,int mode);
        [DllImport("gdi32.dll")]static extern IntPtr CreateCompatibleDC(IntPtr screen);
        [DllImport("gdi32.dll")]static extern IntPtr CreateDIBSection(IntPtr dc,ref Info header,int usage,
            out IntPtr bits,IntPtr section,int offset);
        [DllImport("gdi32.dll")]static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
        [DllImport("gdi32.dll")]static extern bool DeleteObject(IntPtr obj);
        [DllImport("gdi32.dll")]static extern bool DeleteDC(IntPtr dc);
        IntPtr dc,dib,previous;
        Bitmap view;
        int[] cached,next;
        bool fresh;
        // Compare the small sprite surfaces before doing a desktop-sized blit.
        // During a walk the shadow often only needs to change position.
        bool Unchanged(Bitmap frame)
        {
            int n=frame.Width*frame.Height;
            if(cached==null||cached.Length!=n)
            {
                cached=new int[n];next=new int[n];fresh=false;
            }
            var bits=frame.LockBits(new Rectangle(0,0,frame.Width,frame.Height),ImageLockMode.ReadOnly,
                PixelFormat.Format32bppPArgb);
            try{Marshal.Copy(bits.Scan0,next,0,n);}
            finally{frame.UnlockBits(bits);}
            bool same=fresh;
            if(same)for(int i=0;i<n;i++)if(cached[i]!=next[i]){same=false;break;}
            var old=cached;cached=next;next=old;
            fresh=true;
            return same;
        }
        void Allocate(Size dim)
        {
            if(view!=null&&view.Size==dim)return;
            Release();
            dc=CreateCompatibleDC(IntPtr.Zero);
            var header=new Info{size=40,w=dim.Width,h=-dim.Height,count=1,depth=32};
            IntPtr pixels;
            dib=CreateDIBSection(dc,ref header,0,out pixels,IntPtr.Zero,0);
            if(dib==IntPtr.Zero)throw new PetError("无法创建透明画布","Could not create the transparent window.");
            previous=SelectObject(dc,dib);
            view=new Bitmap(dim.Width,dim.Height,4*dim.Width,PixelFormat.Format32bppPArgb,pixels);
        }
        public void ShowFrame(Bitmap src,Point pos,int zoom,Action<Graphics> label,int crop=0)
        {
            Size dim=new Size((src.Width-2*crop)*zoom,src.Height*zoom);
            pos.X+=crop*zoom;
            if(label!=null)fresh=false;
            else if(Unchanged(src)&&view!=null&&view.Size==dim)
            {
                if(Location!=pos)Location=pos;
                return;
            }
            Allocate(dim);
            using(var g=Graphics.FromImage(view))
            {
                g.Clear(Color.Transparent);
                Stage.ScaleImage(g,src,zoom,crop);
                if(label!=null)label(g);
            }
            Point zero=Point.Empty;
            Blend blend=new Blend{alpha=255,format=1};
            if(!UpdateLayeredWindow(Handle,IntPtr.Zero,ref pos,ref dim,dc,ref zero,0,ref blend,2))
                throw new Win32Exception(Marshal.GetLastWin32Error());
            // Layered-window updates can skip WM_WINDOWPOSCHANGED. Keep WinForms in sync too.
            if(Location!=pos||Size!=dim)UpdateBounds(pos.X,pos.Y,dim.Width,dim.Height);
        }
        void Release()
        {
            if(view!=null){view.Dispose();view=null;}
            if(dc!=IntPtr.Zero)
            {
                if(previous!=IntPtr.Zero)SelectObject(dc,previous);
                if(dib!=IntPtr.Zero)DeleteObject(dib);
                DeleteDC(dc);previous=dib=dc=IntPtr.Zero;
            }
        }
        protected override void Dispose(bool disposing){if(disposing)Release();base.Dispose(disposing);}
    }
}
