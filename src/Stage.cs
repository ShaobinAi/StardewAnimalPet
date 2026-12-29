using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace StardewAnimal
{
    // Two transparent surfaces keep decoration out of the desktop's hit-test path.
    sealed class Stage : IDisposable
    {
        public readonly Bitmap Scenery=new Bitmap(208,90,PixelFormat.Format32bppPArgb);
        public readonly Bitmap Body=new Bitmap(80,68,PixelFormat.Format32bppPArgb);
        public const int Cx=104, Cy=67, Fx=40, Fy=60;
        readonly Art art;
        readonly Life p;
        Pond pond;
        public Point Origin {get;private set;}
        public Point Foot {get{return new Point(x,y);}}
        int x,y,tx,ty;
        double now;
        public Stage(Art art,Life p){this.art=art;this.p=p;}
        public void Dispose(){if(pond!=null)pond.Dispose();Scenery.Dispose();Body.Dispose();}
        static int Round(double v){return (int)Math.Round(v);}
        static void Box(Graphics g,int color,int x,int y,int w,int h,int alpha=255)
        {Art.Block(g,color,x,y,w,h,alpha);}
        static void Shadow(Graphics g,int x,int y,int w)
        {
            Box(g,0x30193c,x-w/2+2,y-2,w-4,1,47);
            Box(g,0x30193c,x-w/2,y-1,w,2,67);
            Box(g,0x30193c,x-w/2+2,y+1,w-4,1,45);
        }
        public static void Spark(Graphics g,int x,int y,int color,int size)
        {
            Box(g,color,x-size,y,2*size+1,1);
            Box(g,color,x,y-size,1,2*size+1);
            Box(g,0xffffff,x,y,1,1);
        }
        void Weather(Graphics g)
        {
            Sky w=p.Weather;
            if(w==Sky.Clear)return;
            bool storm=w==Sky.Thunder;
            int n=storm?31:w==Sky.Rain?20:w==Sky.Snow?14:7;
            double speed=w==Sky.Breeze?13:w==Sky.Snow?16:storm?108:76;
            for(int i=0;i<n;i++)
            {
                int s=i*43+i*i*29;
                double a=(now*(speed+i%6)+s)%61;
                int px=x-35+(s*7+i*3)%70,py=y-58+(int)a;
                if(w==Sky.Breeze)
                {
                    px=x-39+(int)((now*26+s)%78); py+=Round(Math.Sin(now*3+i)*3);
                    int c=i%2==0?0xffbb77:0xf79abb;
                    Box(g,0x92385a,px,py+1,2,1,168);Box(g,c,px,py,2,1);
                    Box(g,0xffefd2,px+1,py-(int)(now*5+i)%2,1,1);
                }
                else if(w==Sky.Snow)
                {
                    px+=Round(Math.Cos(now+i*3)*4);
                    Box(g,0x9bc3e8,px,py+1,2,1,203); Box(g,0xffffff,px,py,2,1);
                    if(i%3==0){Box(g,0xd2efff,px-1,py,3,1);Box(g,0xffffff,px,py-1,1,3);}
                }
                else
                {
                    px-=(int)(a/4)-6;
                    if(a<57)
                    {
                        Box(g,0x4c87cb,px,py,1,3,192);
                        Box(g,0xb2e9fe,px-1,py+2,1,2,230);
                    }
                    else Box(g,0xbbebff,px-2,y+1,3,1,210);
                }
            }
            if(storm&&now%8<.34)
            {
                for(int j=0;j<11;j++)Box(g,0xffe285,x+22-j/2+(j>4?3:0),y-54+j,2,1);
                Box(g,0xfffae0,x+20,y-49,5,1);
            }
        }
        void Extras(Graphics g,Pose pose)
        {
            if(p.Act==Activity.Pond)
            {
                if(pond==null)pond=new Pond(art);
                pond.Draw(g,p,tx,ty,x,y);
            }
            if(!p.IsSwimming&&!p.Dragging)Shadow(g,x,y,p.Pet.Small?p.Baby?8:14:p.Baby?16:24);
            if(p.Act==Activity.Eat)
            {
                int hx=tx,hy=ty;
                if(p.Pet.Barn||p.Pet.Type==Family.Cat||p.Pet.Type==Family.Dog||
                   (p.Pet.Small&&p.Pet.Type!=Family.Duck&&p.Pet.Type!=Family.Dino))
                {hx=x;hy=y+5;}
                int food=p.Pet.Type==Family.Cat?19:p.Pet.Type==Family.Dog?21:
                    p.Pet.Type==Family.Rabbit||p.Pet.Type==Family.Horse?26:p.Pet.Type==Family.Turtle?17:25;
                if(p.Pet.Small&&p.Pet.Group==0&&p.Pet.Type!=Family.Rabbit)
                {
                    int n=(int)Math.Max(0,11*(1-p.T/p.Duration));
                    for(int i=0;i<n;++i)
                    {
                        int xi=hx+(i*7)%13-6,yi=hy+i%3-2;
                        Box(g,0x975125,xi,yi,2,1);Box(g,i%2==1?0xffc43d:0xffec92,xi,yi-1,1,1);
                    }
                }
                else if(p.T<p.Duration-.3)
                {
                    if(!p.Pet.Companion||p.Pet.Type==Family.Horse)
                        art.Blit(g,"land",175,144,15,20,hx-10,hy-7,10,10);
                    art.Item(g,food,hx,hy-1,p.T<1.65?12:8);
                }
                if(p.Feeding)
                {
                    int d=(int)(p.T*10)%6; Box(g,0xffe27e,hx+5,hy-d,2,1);
                    Box(g,0xc3e966,hx-6,hy+d-6,1,1);
                }
            }
            if(p.Act==Activity.Ball)
            {
                Shadow(g,tx,ty,8);
                Art.Ball(g,tx,ty-5-Round(p.PropHeight),1);
            }
            if(p.Act==Activity.Butterfly)
            {
                int frame=(int)(p.T*13)%6;
                art.Tile(g,(frame<4?frame:6-frame)*16,128,16,16,tx-8,ty-10-Round(p.PropHeight));
            }
            if(p.Act==Activity.Produce&&p.Drop<0)
            {
                if(p.Pet.Type==Family.Pig)
                {
                    for(int i=-3;i<=3;i++)Box(g,i%2==0?0x8b492a:0xcd8046,x+i*4,y-Round(5*Math.Abs(Math.Sin(9*p.T+i))),2,2);
                }
                if(p.Pet.Type==Family.Cow||p.Pet.Type==Family.Goat||p.Pet.Type==Family.Sheep)
                    art.Tile(g,p.Pet.Type==Family.Sheep?176:160,168,16,16,x+12*p.Sign-8,y-14+Round(Math.Sin(p.T*9)*2));
            }
            if(p.Drop>=0)
            {
                Shadow(g,tx,ty,10);
                int k=(int)(p.DropMotion*6)%4;
                Spark(g,tx+7,ty-11,0xffda42,k<2?1:2);
                if(k%3!=0)Spark(g,tx-7,ty-6,0xffe795,1);
            }
            Weather(g);
            if(p.BubbleTime>0)
            {
                double age=p.BubbleLength-p.BubbleTime;
                bool intro=age<.108,ending=p.BubbleTime<.108;
                int phase=(int)((intro?age:ending?p.BubbleTime:age%1)*30);
                int head=p.Pet.Small?(p.Baby?12:17):p.Baby?22:p.Pet.Type==Family.Cat?23:32;
                int by=y-head-Math.Max(0,pose.Lift)-Round(Math.Sin(Math.Min(1,age*2.5)*Math.PI)*2);
                art.Emotion(g,(intro||ending)?Mood.Blank:p.Bubble,
                    (intro||ending)?Math.Min(3,phase):(int)(age*7)%4,x,by,16);
            }
        }
        public void Draw()
        {
            Pose pose=Pose.For(p);
            now=p.Time;
            if(p.Act==Activity.Pond)
            {
                // The backdrop stays in screen pixels. Rounding a moving duck's
                // location must never move the shore by a fraction of a sprite pixel.
                tx=Cx;ty=57;
                Origin=new Point(Round(p.PropX)-tx*p.Z,Round(p.PropY)-ty*p.Z);
                x=tx+Round((p.X-p.PropX)/p.Z); y=ty+Round((p.Y-p.PropY)/p.Z);
            }
            else
            {
                x=Cx;y=Cy;
                Origin=new Point(Round(p.X)-x*p.Z,Round(p.Y)-y*p.Z);
                tx=x+Round((p.PropX-p.X)/p.Z); ty=y+Round((p.PropY-p.Y)/p.Z);
            }
            using(var g=Graphics.FromImage(Scenery))
            {
                g.Clear(Color.Transparent); Art.Pixels(g); Extras(g,pose);
            }
            using(var g=Graphics.FromImage(Body))
            {
                g.Clear(Color.Transparent); Art.Pixels(g);
                int nudge=p.BubbleTime>1.72&&p.Bubble==Mood.Annoyed?Round(Math.Sin((p.BubbleLength-p.BubbleTime)*32)):0;
                art.Sprite(g,p.Pet,p.Sheet,pose.Frame,pose.Mirror,Fx+nudge,Fy-pose.Lift,1);
                if(p.Drop>=0)
                    art.Item(g,p.Drop,Fx+tx-Cx,Fy-6-Pose.Hop(p.DropMotion/.5,8),16);
            }
        }
        public bool OnItem(Point pt)
        {
            return p.Drop>=0 && Math.Abs(pt.X-p.PropX)<=8*p.Z && Math.Abs(pt.Y-p.PropY+6*p.Z)<=15*p.Z;
        }
        public static void ScaleImage(Graphics g,Bitmap frame,int z,int crop=0)
        {
            Art.Pixels(g);
            int width=frame.Width-2*crop;
            g.DrawImage(frame,new Rectangle(0,0,width*z,frame.Height*z),crop,0,width,frame.Height,GraphicsUnit.Pixel);
        }
        public void Label(Graphics g)
        {
            string text=p.DesktopText;
            if(text==null)return;
            int z=p.Z,sz=13+z;
            g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            using(var font=new Font(p.English?"Segoe UI":"Microsoft YaHei UI",sz,FontStyle.Bold,GraphicsUnit.Pixel))
            {
                SizeF size=g.MeasureString(text,font);
                int w=(int)Math.Ceiling(size.Width)+16,h=(int)Math.Ceiling(size.Height)+6;
                int u=Settings.Clamp(Round(p.X)-w/2,p.Work.Left,p.Work.Right-w)-Origin.X;
                int v=Math.Max(p.Work.Top,Round(p.Y)-(p.Pet.Small?40:52)*z-h)-Origin.Y;
                Box(g,0x643223,u,v,w,h);
                Box(g,0xffe4a5,u+2,v+2,w-4,h-4);
                g.DrawString(text,font,Brushes.SaddleBrown,u+8,v+3);
            }
        }
    }
}
