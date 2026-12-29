using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace StardewAnimal
{
    // The pond is a five-by-four patch of the spring farm. Each 16-pixel tile
    // corresponds to one 64-pixel game tile at the same scale as the duck.
    sealed class Pond : IDisposable
    {
        const int Width=88, Height=73, Left=4, Top=7;
        const int CenterX=Left+40, WaterY=Top+42;
        public const int MarginBottom=Height-WaterY;
        static readonly int[] Bed={0,1,1,1,2, 3,4,4,4,5, 6,8,6,6,7, 9,6,8,6,7};
        static readonly int[] Bank={0,1,9,1,2, 3,4,4,4,5, -1,-1,-1,-1,-1, 6,7,7,7,8};
        static readonly int[] Corner={14,10,8,6,4,3,2,2,1,1};
        readonly Bitmap frame=new Bitmap(Width,Height,PixelFormat.Format32bppPArgb);
        readonly GraphicsPath edge=new GraphicsPath(FillMode.Winding);
        readonly GraphicsPath grass=new GraphicsPath(FillMode.Winding);
        readonly Art art;
        int lastPhase=-1,lastDrift=-1,lastBank=-1,lastLily=-1;

        public Pond(Art art)
        {
            this.art=art;
            // Cut only the dry outside corners. The inner edge and its moving
            // highlights come from the two alternating sets of bank tiles.
            for(int j=0;j<64;j++)
            {
                int d=Math.Min(j,63-j);
                int cut=d<Corner.Length?Corner[d]:0;
                int a=Left+cut, w=80-cut*2;
                edge.AddRectangle(new Rectangle(a,Top+j,w,1));
                int l=2+(j/4)%3, r=2+((j+3)/5)%3;
                grass.AddRectangle(new Rectangle(a-l,Top+j-2,w+l+r,5));
            }
        }
        public void Dispose(){edge.Dispose();grass.Dispose();frame.Dispose();}

        void Tile(Graphics g,int col,int v,int x,int y)
        {
            art.Blit(g,"pond",col*16,v,16,16,x,y,16,16);
        }
        void Surface(double t)
        {
            // Ten frames, 200 ms per frame. Two rows alternate in a checkerboard.
            // The second row takes over seamlessly after one tile of vertical drift.
            int phase=(int)(t*5)%10,drift=(int)(t*1.5)%32;
            int bank=(int)t%2,lily=(int)(t*2)%4;
            if(phase==lastPhase&&drift==lastDrift&&bank==lastBank&&lily==lastLily)return;
            using(var g=Graphics.FromImage(frame))
            {
                g.Clear(Color.Transparent);Art.Pixels(g);
                g.SetClip(grass);
                for(int j=0;j<5;j++)for(int i=0;i<6;i++)
                    Tile(g,0,112,i*16,j*16);
                g.SetClip(edge);
                for(int n=0;n<Bed.Length;n++)
                    Tile(g,Bed[n],32,Left+n%5*16,Top+n/5*16);
                for(int row=0;row<=4;row++)for(int col=0;col<5;col++)
                    Tile(g,phase,((row+col+(drift>>4))&1)*16,Left+col*16,Top+row*16-drift%16);
                for(int n=0;n<Bank.Length;n++)
                    if(Bank[n]>=0)Tile(g,Bank[n],48+16*bank,Left+n%5*16,Top+n/5*16);
                Tile(g,1,112,Left,Top+32);
                Tile(g,bank==0?2:4,112,Left+64,Top+32);
                g.ResetClip();
                // These pads use all four frames, at the farm map's 500 ms cadence.
                Tile(g,6+lily,112,CenterX-23,WaterY+3);
                art.Tile(g,128+16*lily,96,16,16,CenterX+10,WaterY+2);
                art.Tile(g,176,112,16,16,Left+10,Top-7);
                Tile(g,3,112,Left+55,Top-5);
                art.Tile(g,192,112,16,16,Left+63,Top-7);
            }
            lastPhase=phase;lastDrift=drift;lastBank=bank;lastLily=lily;
        }

        void DrawSurface(Graphics g,int x,int y,double alpha)
        {
            if(alpha>=1){g.DrawImageUnscaled(frame,x-CenterX,y-WaterY);return;}
            using(var opacity=new ImageAttributes())
            {
                opacity.SetColorMatrix(new ColorMatrix { Matrix33=(float)alpha });
                g.DrawImage(frame,new Rectangle(x-CenterX,y-WaterY,Width,Height),
                    0,0,Width,Height,GraphicsUnit.Pixel,opacity);
            }
        }
        static int WakeX(Life p,int cx,Life.Wave wave)
        {
            return cx+(int)Math.Round((wave.X-p.PropX)/p.Z);
        }
        public void Draw(Graphics g,Life p,int cx,int cy,int duckX,int duckY)
        {
            double t=p.T;
            double alpha=Math.Min(t/.52,(p.Duration-t)/.6);
            if(alpha<=0)return;
            Surface(p.WaterTime);
            DrawSurface(g,cx,cy,alpha);
            if(p.IsSwimming)
            {
                int w=p.Baby?7:11,h=p.Baby?4:6;
                art.Blit(g,"pond",128,80,12,7,duckX-w/2,duckY-1-h/2,w,h);
                // Emit each ripple from the position at which the duck paddled.
                // It stays on the water while the duck moves ahead.
                foreach(var wave in p.Ripples)
                {
                    if(wave.Born<=0)continue;
                    int step=(int)((p.WaterTime-wave.Born)/(wave.Still?.15:.075));
                    if(step<0||step>=8)continue;
                    int side=p.Baby?10:16;
                    art.Blit(g,"pond",step*16,80,16,16,
                        WakeX(p,cx,wave)-side/2,cy-side/2,side,side);
                }
            }
            double splash=p.WaterTime-p.Splash.Born;
            if(p.Splash.Born>0&&splash>=0&&splash<.8)
            {
                int side=p.Baby?12:16;
                art.Blit(g,"pond",(int)(splash*10)*16,96,16,16,
                    WakeX(p,cx,p.Splash)-side/2,cy-side+2,side,side);
            }
        }
    }
}
