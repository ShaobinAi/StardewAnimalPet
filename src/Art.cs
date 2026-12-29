using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Reflection;
using System.IO;

namespace StardewAnimal
{
    sealed class Art : IDisposable
    {
        readonly Dictionary<string,Bitmap> sheets=new Dictionary<string,Bitmap>();
        public static Stream Resource(string file)
        {
            var input=Assembly.GetExecutingAssembly().GetManifestResourceStream(file);
            if(input==null)throw new PetError("缺少内嵌素材 "+file,"Missing embedded asset "+file);
            return input;
        }
        public Bitmap Get(string name)
        {
            Bitmap map;
            if(!sheets.TryGetValue(name,out map))
            {
                using(var s=Resource(name+".png"))
                using(var image=new Bitmap(s))map=image.Clone(new Rectangle(0,0,image.Width,image.Height),PixelFormat.Format32bppPArgb);
                sheets[name]=map;
            }
            return map;
        }
        public void Dispose(){foreach(var map in sheets.Values)map.Dispose();sheets.Clear();}
        public static void Pixels(Graphics g)
        {
            g.InterpolationMode=InterpolationMode.NearestNeighbor;
            g.SmoothingMode=SmoothingMode.None;
            g.PixelOffsetMode=PixelOffsetMode.Half;
            g.CompositingMode=CompositingMode.SourceOver;
        }
        public static Color ColorOf(int rgb){return Color.FromArgb(255,(rgb>>16)&255,(rgb>>8)&255,rgb&255);}
        public static void Block(Graphics g,int rgb,int x,int y,int w,int h,int opacity=255)
        {
            if(w<=0||h<=0)return;
            using(var b=new SolidBrush(Color.FromArgb(opacity,ColorOf(rgb))))g.FillRectangle(b,x,y,w,h);
        }
        public void Blit(Graphics g,string sheet,int u,int v,int w,int h,int x,int y,int width,int height,bool flip=false)
        {
            var image=Get(sheet);
            if(flip)
            {
                var state=g.Save();g.TranslateTransform(x+width,y);g.ScaleTransform(-1,1);
                g.DrawImage(image,new Rectangle(0,0,width,height),u,v,w,h,GraphicsUnit.Pixel);g.Restore(state);
            }
            else g.DrawImage(image,new Rectangle(x,y,width,height),u,v,w,h,GraphicsUnit.Pixel);
        }
        public void Tile(Graphics g,int u,int v,int w,int h,int x,int y,int zoom=1)
        {
            Blit(g,"land",u,v,w,h,x,y,w*zoom,h*zoom);
        }
        public void Item(Graphics g,int id,int x,int y,int size)
        {
            Blit(g,"land",id%10*16,144+id/10*16,16,16,x-size/2,y-size/2,size,size);
        }
        public void Emotion(Graphics g,Mood which,int phase,int x,int y,int size)
        {
            Blit(g,"emotes",(phase%4)*16,(int)which*16,16,16,x-size/2,y-size,size,size);
        }
        public void Sprite(Graphics g,Breed pet,string sheet,int pose,bool flip,int x,int feet,int zoom)
        {
            int unit=pet.Small?16:32;
            int cols=pet.Type==Family.Horse?7:4;
            int size=unit*zoom;
            Blit(g,sheet,pose%cols*unit,pose/cols*unit,unit,unit,x-size/2,feet-size,size,size,flip);
        }
        public static void Ball(Graphics g,int x,int y,int z)
        {
            string[] dots={"..bbbbb..",".brrrwwb.","brllrrwwb","brlrrrwwb","brrrrwwwb","brwwwwrrb","bwwwrrrsb",".bwrrssb.","..bbbbb.."};
            for(int j=0;j<9;j++)for(int i=0;i<9;i++)
            {
                char c=dots[j][i];if(c=='.')continue;
                int rgb=c=='b'?0x6b3027:c=='s'?0x982d22:c=='r'?0xe5523a:c=='w'?0xffebaa:0xfffcdf;
                Block(g,rgb,x+(i-4)*z,y+(j-4)*z,z,z);
            }
        }
    }

    struct Pose
    {
        public int Frame,Lift;
        public bool Mirror;
        public static int Hop(double phase,int height)
        {
            return phase<0||phase>1?0:(int)Math.Round(4*height*phase*(1-phase));
        }
        public static Pose For(Life p)
        {
            var a=p.Pet;
            Family k=a.Type;
            bool horse=k==Family.Horse;
            bool right=p.Facing==1,left=p.Facing==3;
            int pace=(int)(p.Stride/(p.Playing?4:3.8));
            int frame=p.Moving?pace%4:0;
            int f=p.Facing;
            double t=p.T;
            int slow=(int)(t*3)%2,beat=(int)(t*6)%4;
            bool flip=(a.Barn||horse)&&left;
            int pic=(flip?1:f)*4+frame;
            int rise=0;
            if(horse)pic=(left?1:f)*7+(p.Moving?1+pace%6:0);
            if(p.Act==Activity.Rest || p.Act==Activity.Follow&&!p.Moving)
            {
                if(a.Small && t>1.1 && t%2.4<1.68)
                {
                    pic=16+f*2+slow;
                    if(k==Family.Dino){pic=(left||right)?18+slow:16+slow;flip=left;}
                }
                if(a.Barn&&t>1.15)pic=f==0?12+slow:f==2?15:14;
                if(k==Family.Cat&&t>1)pic=16+slow;
                if(k==Family.Dog&&t>1)pic=t%1.9<1.62?18:19;
                if(horse&&t>=1.18){pic=21+(int)Math.Min(3,(t-1.18)*4);flip=left;}
            }
            if(p.Moving&&p.Playing)
            {
                if(k==Family.Dog&&(left||right)){pic=32+pace%3;flip=left;}
                if(k==Family.Cat&&(left||right)){pic=24+pace%4;flip=left;}
            }
            if(k==Family.Rabbit&&p.Moving)rise=Hop(p.Stride/12%1,p.Playing?5:2);
            if(p.Act==Activity.Specialty)
            {
                flip=false;
                if(k==Family.Cat)pic=t<.4?16+(int)(t*10):20+beat;
                if(k==Family.Dog)pic=t<.4?20+(int)(t*10):24+beat%3;
                if(k==Family.Turtle)pic=(int)Math.Min(6,Math.Floor(Math.Min(t,p.Duration-t)*7))+16;
                if(p.Variation==1)
                {
                    if(k==Family.Cat)pic=t<.5?24+(int)(t*6):t<p.Duration-.5?30+slow:24;
                    if(k==Family.Dog)pic=t<.4?16+(int)(t*8):18+beat%2;
                    if(k==Family.Turtle)pic=24+beat;
                }
            }
            if(p.Act==Activity.Sleep)
            {
                flip=false;
                if(k==Family.Cat||k==Family.Dog)pic=28+(int)(t*1.2)%2;
                else if(k==Family.Turtle)pic=22;
                else if(horse)pic=23+slow;
                else if(a.Barn)pic=13;
                else if(k==Family.Rabbit)pic=18;
                else if(k==Family.Dino)pic=18;
                else pic=17;
                rise=-(int)(t*1.15)%2;
            }
            if(p.Feeding||p.Diving)
            {
                bool dip=beat==2||beat==3;
                flip=false;
                if(a.Small)
                {
                    if(k==Family.Duck)
                    {
                        pic=24+beat;flip=left;
                        if(p.Diving)
                        {
                            double edge=t<5?Math.Min(t-3.65,4.94-t):Math.Min(t-6.55,7.45-t);
                            pic=24+(int)Math.Min(3,edge*11);
                        }
                    }
                    else if(k==Family.Dino){pic=dip?22:18;flip=left;}
                    else if(k==Family.Rabbit){pic=dip?26:24;}
                    else if(p.Baby){pic=20+beat;flip=left;}
                    else pic=24+beat;
                }
                else if(a.Barn)pic=16+beat;
                else if(horse){pic=21+beat;flip=left;}
                else if(k==Family.Cat)pic=20+beat;
                else if(k==Family.Dog)pic=18+(dip?1:0);
                else pic=24+beat;
            }
            if(p.Act==Activity.Produce&&p.Drop<0&&a.Lays)
            {
                if(a.Small)pic=left?14:6;
                rise=Hop(t/.62,2)+Hop((t-.93)/.79,5);
            }
            if(p.IsSwimming)
            {
                pic+=28;rise=(int)Math.Round(Math.Sin(4*p.WaterTime));
            }
            else if(p.Act==Activity.Pond)
                rise=Hop((t-.52)/.70,10)+Hop((t-Life.Takeoff)/.63,9);
            if(p.Act==Activity.Held){pic=beat;flip=false;rise=2;}
            if(!p.IsSwimming&&p.BubbleTime>0&&p.Bubble==Mood.Love)
                rise+=Hop((p.BubbleLength-p.BubbleTime)/.35,3);
            return new Pose{Frame=pic,Mirror=flip,Lift=rise};
        }
    }
}
