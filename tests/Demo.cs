using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace StardewAnimal
{
    static partial class Tests
    {
        static void GifHeader(BinaryWriter file,int w,int h,int z)
        {
            file.Write(Encoding.ASCII.GetBytes("GIF89a"));
            file.Write((ushort)(w*z));file.Write((ushort)(h*z));
            file.Write(new byte[]{0x70,0,0,0x21,0xff,11});
            file.Write(Encoding.ASCII.GetBytes("NETSCAPE2.0"));
            file.Write(new byte[]{3,1,0,0,0});
        }
        static void PondDemo(Art art)
        {
            const int w=120,h=84,z=5;
            var duck=NewPet(5);
            duck.X=300;duck.Y=700;duck.Anchor();duck.Swim();
            double center=duck.PropX,level=duck.PropY;
            using(var image=new Bitmap(w,h,PixelFormat.Format32bppArgb))
            using(var g=Graphics.FromImage(image))
            using(var file=new BinaryWriter(File.Create("preview/pond.gif")))
            {
                GifHeader(file,w,h,z);
                int frames=(int)Math.Ceiling(duck.Duration/duck.ActionRate/.08)+15;
                for(int i=0;i<frames;i++)
                {
                    g.Clear(Art.ColorOf(0x29394e));
                    Shot(g,art,duck,w/2+(int)Math.Round((duck.X-center)/duck.Z),
                         54+(int)Math.Round((duck.Y-level)/duck.Z),1);
                    g.Flush();
                    Frame(file,image,z);
                    duck.Tick(.08,Point.Empty);
                }
                file.Write((byte)0x3b);
            }
        }
        // Capture the actual stage, at its native resolution, then scale the palette indices.
        static void Demo(Art art)
        {
            const int w=180,h=84,z=4;
            using(var image=new Bitmap(w,h,PixelFormat.Format32bppArgb))
            using(var g=Graphics.FromImage(image))
            using(var file=new BinaryWriter(File.Create("preview/StardewAnimal.gif")))
            {
                GifHeader(file,w,h,z);
                var hen=NewPet(0);
                var duck=NewPet(5);
                duck.X=300;duck.Y=700;duck.Anchor();duck.Stop();duck.Facing=1;
                hen.X=1320;hen.Y=700;hen.Anchor();hen.Track();hen.BubbleTime=0;
                var cursor=new Point(1475,670);
                // Keep the GIF at 80 ms per frame and give slower actions more frames.
                int previous=-1;
                for(int i=0;i<156/hen.ActionRate;i++)
                {
                    int cue=(int)(i*hen.ActionRate);
                    int tap=i-(int)Math.Ceiling(14/hen.ActionRate);
                    if(tap==0||tap==10||tap==14||tap==18)hen.Tap();
                    if(cue!=previous)
                    {
                        if(cue==9)hen.Track();
                        if(cue==60)hen.Feed(false);
                        if(cue==98)hen.Produce();
                        if(cue==137)hen.Collect(false);
                        if(cue==139)hen.Tap();
                        if(cue==17)duck.Swim();
                        if(cue==141)duck.Tap();
                        previous=cue;
                    }
                    hen.Tick(.08,cursor);duck.Tick(.08,cursor);
                    g.Clear(Art.ColorOf(0x29394e));
                    Shot(g,art,hen,23+(int)Math.Round((hen.X-1320)/5),54,1);
                    Shot(g,art,duck,81+(int)Math.Round((duck.X-300)/5),54,1);
                    g.Flush();
                    Frame(file,image,z);
                }
                file.Write((byte)0x3b);
            }
        }
        // Blending the translucent water over different terrain tiles can exceed
        // GIF's 256 colors. Only the preview needs to approximate the extra colors.
        static byte Nearest(Color[] palette,Color color)
        {
            int best=int.MaxValue,index=0;
            for(int i=0;i<palette.Length;i++)
            {
                int r=palette[i].R-color.R,g=palette[i].G-color.G,b=palette[i].B-color.B;
                int d=r*r+g*g+b*b;
                if(d<best){best=d;index=i;}
            }
            return (byte)index;
        }
        static void Frame(BinaryWriter file,Bitmap source,int zoom)
        {
            int w=source.Width,h=source.Height;
            int[] pixels=new int[w*h];
            var bits=source.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
            Marshal.Copy(bits.Scan0,pixels,0,pixels.Length);source.UnlockBits(bits);
            using(var indexed=new Bitmap(w*zoom,h*zoom,PixelFormat.Format8bppIndexed))
            using(var m=new MemoryStream())
            {
                var colors=new Dictionary<int,byte>();
                var palette=indexed.Palette;
                var output=indexed.LockBits(new Rectangle(0,0,w*zoom,h*zoom),ImageLockMode.WriteOnly,PixelFormat.Format8bppIndexed);
                var row=new byte[output.Stride];
                for(int v=0;v<h;v++)
                {
                    for(int u=0;u<w;u++)
                    {
                        int rgb=pixels[v*w+u];byte id;
                        if(!colors.TryGetValue(rgb,out id))
                        {
                            var color=Color.FromArgb(rgb);
                            if(colors.Count<palette.Entries.Length)
                            {
                                id=(byte)colors.Count;
                                palette.Entries[id]=color;
                            }
                            else id=Nearest(palette.Entries,color);
                            colors.Add(rgb,id);
                        }
                        for(int j=0;j<zoom;j++)row[u*zoom+j]=id;
                    }
                    for(int j=0;j<zoom;j++)Marshal.Copy(row,0,output.Scan0+(v*zoom+j)*row.Length,row.Length);
                }
                indexed.UnlockBits(output);indexed.Palette=palette;
                indexed.Save(m,ImageFormat.Gif);
                byte[] b=m.ToArray();
                int entries=(2<<(b[10]&7))*3;
                int frame=13+entries;
                while(b[frame]==0x21)
                {
                    frame+=2;
                    while(b[frame]>0)frame+=b[frame]+1;
                    frame++;
                }
                Check(b[frame]==0x2c&&(b[10]&128)!=0,"GIF frame structure");
                file.Write(new byte[]{0x21,0xf9,4,4,8,0,0,0});
                file.Write(b,frame,9);
                file.Write((byte)(0x80|(b[10]&7)|(b[frame+9]&64)));
                file.Write(b,13,entries);
                file.Write(b,frame+10,b.Length-frame-11);
            }
        }
    }
}
