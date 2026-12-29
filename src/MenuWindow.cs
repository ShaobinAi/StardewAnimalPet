using System;
using System.Drawing;
using System.Windows.Forms;

namespace StardewAnimal
{
    sealed class MenuWindow : Form
    {
        readonly Board board;
        readonly Life p;
        readonly TextBox editor;
        Font editFont;
        readonly Action<string> run;
        string down="";
        bool opening,notice;
        public bool ShowingNotice {get{return notice&&Visible;}}
        protected override bool ShowWithoutActivation {get{return notice;}}
        float scale;
        public MenuWindow(Board board,Life p,Action<string> run)
        {
            Text="StardewAnimal";
            this.board=board;this.p=p;this.run=run;
            AutoScaleMode=AutoScaleMode.None;
            FormBorderStyle=FormBorderStyle.None;
            DoubleBuffered=true; ShowInTaskbar=false;
            KeyPreview=true;TopMost=true;
            StartPosition=FormStartPosition.Manual;
            editor=new TextBox{MaxLength=8,Visible=false,BackColor=Art.ColorOf(0xffefc1),ForeColor=Art.ColorOf(0x53281a)};
            editor.LostFocus+=delegate{if(editor.Visible)SaveName();};
            Controls.Add(editor);
        }
        public static Rectangle Fit(Rectangle work,Point foot,int z,float preferred,out float factor,int height=Board.H)
        {
            factor=Math.Min(preferred,Math.Min((work.Width-8f)/Board.W,(work.Height-8f)/height));
            int w=(int)(Board.W*factor),h=(int)(height*factor);
            int gap=18*z+12;
            int x=foot.X+gap+w<=work.Right?foot.X+gap:foot.X-gap-w;
            int y=foot.Y-h/2-z*9;
            if(x<work.Left)
            {
                x=foot.X-w/2;
                y=foot.Y-h-z*34>=work.Top?foot.Y-h-z*34:foot.Y+z*4;
            }
            return new Rectangle(Settings.Clamp(x,work.Left+3,work.Right-w-3),
                Settings.Clamp(y,work.Top+3,work.Bottom-h-3),w,h);
        }
        public void Open(bool startup=false)
        {
            opening=true;
            notice=startup;
            AccessibleName=notice?board.NoticeTitle:Text;
            AccessibleDescription=notice?board.NoticeText:null;
            Point at=new Point((int)p.X,(int)p.Y);
            Bounds=Fit(p.Work,at,p.Z,Windows.Scale(at),out scale,notice?Board.NoticeHeight:Board.H);
            board.Hover=board.Key=down="";
            board.Page=0;
            Show();
            if(!notice)Activate();
            Invalidate();Update();
            opening=false;
        }
        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            if(!opening&&!Disposing)Hide();
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Alt+F4 dismisses this panel. The pet needs the same window again.
            if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();}
            base.OnFormClosing(e);
        }
        public void Rename()
        {
            editor.Bounds=new Rectangle((int)(35*scale),(int)(34*scale),(int)(157*scale),(int)(30*scale));
            var old=editFont;
            editor.Font=editFont=new Font(p.English?"Segoe UI":"Microsoft YaHei UI",17*scale,FontStyle.Regular,GraphicsUnit.Pixel);
            if(old!=null)old.Dispose();
            editor.Text=p.Data.Nick;
            editor.Visible=true; editor.Focus();editor.SelectAll();
        }
        void SaveName()
        {
            string nick=editor.Text.Trim();
            if(nick.Length>0&&Char.IsHighSurrogate(nick[nick.Length-1]))nick=nick.Substring(0,nick.Length-1);
            p.Data.Nick=nick;
            editor.Visible=false;run("saved");Invalidate();
        }
        protected override void Dispose(bool disposing)
        {
            if(disposing&&editFont!=null){editFont.Dispose();editFont=null;}
            base.Dispose(disposing);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.ScaleTransform(scale,scale);
            board.Draw(e.Graphics,notice);
        }
        string FindAt(Point pt){return board.At(new Point((int)(pt.X/scale),(int)(pt.Y/scale)));}
        protected override void OnMouseMove(MouseEventArgs e)
        {
            string id=FindAt(e.Location);
            if(id!=board.Hover)
            {
                board.Hover=id;board.Key="";
                Cursor=id==""?Cursors.Default:Cursors.Hand;
                Invalidate();
            }
            base.OnMouseMove(e);
        }
        protected override void OnMouseLeave(EventArgs e){board.Hover="";Invalidate();base.OnMouseLeave(e);}
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if(editor.Visible)SaveName();
            if(e.Button==MouseButtons.Right){Hide();return;}
            down=FindAt(e.Location); base.OnMouseDown(e);
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            string id=FindAt(e.Location);
            if(e.Button==MouseButtons.Left&&id!=""&&id==down)run(id);
            down="";
        }
        protected override bool ProcessCmdKey(ref Message msg,Keys key)
        {
            if(notice)
            {
                if(key==Keys.Enter||key==Keys.Space||key==Keys.Escape){Hide();return true;}
                return base.ProcessCmdKey(ref msg,key);
            }
            if(editor.Visible)
            {
                if(key==Keys.Enter){SaveName();return true;}
                if(key==Keys.Escape){editor.Visible=false;return true;}
                return base.ProcessCmdKey(ref msg,key);
            }
            switch(key)
            {
                case Keys.Escape:Hide();break;
                case Keys.Tab:board.Navigate(1,0,true);break;
                case Keys.Shift|Keys.Tab:board.Navigate(-1,0,true);break;
                case Keys.Left:board.Navigate(-1,0,false);break;
                case Keys.Right:board.Navigate(1,0,false);break;
                case Keys.Up:board.Navigate(0,-1,false);break;
                case Keys.Down:board.Navigate(0,1,false);break;
                case Keys.Space:case Keys.Enter:if(board.Key!="")run(board.Key);break;
                default:return base.ProcessCmdKey(ref msg,key);
            }
            Invalidate();return true;
        }
    }
}
