using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace StardewAnimal
{
    static partial class Tests
    {
        static Life NewPet(int id)
        {
            return new Life(new Settings{Pet=id,Weather=1},new Rectangle(0,0,1920,1040),56);
        }
        static void Advance(Life p,double seconds)
        {
            while(seconds>1e-7)
            {
                double dt=Math.Min(.025,seconds);
                p.Tick(dt,new Point(450,300));
                seconds-=dt;
            }
        }
        static void Shot(Graphics g,Art art,Life p,int cx,int cy,int zoom)
        {
            using(var stage=new Stage(art,p))
            {
                stage.Draw();
                var s=g.Save();
                g.TranslateTransform(cx-stage.Foot.X*zoom,cy-stage.Foot.Y*zoom);
                Stage.ScaleImage(g,stage.Scenery,zoom);
                g.TranslateTransform((stage.Foot.X-Stage.Fx)*zoom,(stage.Foot.Y-Stage.Fy)*zoom);
                Stage.ScaleImage(g,stage.Body,zoom);
                g.Restore(s);
            }
        }
        static void Scenes(Art art)
        {
            var pet=NewPet(0);
            using(var board=new Board(art,pet))
            using(var notice=new Bitmap(Board.W,Board.NoticeHeight))
            using(var g=Graphics.FromImage(notice))
            {
                board.Draw(g,true);notice.Save("preview/notice.png",ImageFormat.Png);
                board.Hit("lang-en");board.Draw(g,true);notice.Save("preview/notice-en.png",ImageFormat.Png);
                board.Hit("lang-zh");
            }
            using(var board=new Board(art,pet))
            using(var bmp=new Bitmap(Board.W,Board.H))
            using(var g=Graphics.FromImage(bmp))
            {
                for(int i=0;i<5;i++)
                {
                    board.Page=i;
                    if(i==2){pet.SetPet(5);pet.WeatherTo(3);}
                    if(i==3){pet.S.Items[0]=3;pet.S.Items[8]=1;pet.S.Items[7]=2;}
                    board.Hit("lang-zh");board.Draw(g);bmp.Save("preview/menu"+i+".png",ImageFormat.Png);
                    board.Hit("lang-en");board.Draw(g);bmp.Save("preview/menu"+i+"-en.png",ImageFormat.Png);
                }
            }
            using(var b=new Bitmap(1320,584))
            using(var g=Graphics.FromImage(b))
            {
                g.Clear(Color.FromArgb(45,58,78));
                for(int i=0;i<6;i++)
                {
                    var chicken=NewPet(0);
                    if(i==0||i==1) {for(int j=0;j<(i==0?1:4);j++)chicken.Tap();}
                    if(i==2)chicken.Feed(true);
                    if(i==3)chicken.Produce();
                    if(i==4)chicken.Sleep();
                    if(i==5)chicken.Play(true);
                    Advance(chicken,(i==2?1.18:i==3?2.2:i==5?.71:.45)/chicken.ActionRate);
                    Shot(g,art,chicken,i*213+107,196,5);
                }
                for(int i=0;i<3;i++)
                {
                    var duck=NewPet(5);
                    duck.Swim();Advance(duck,new double[]{1.48,2.6,4.43}[i]/duck.ActionRate);
                    Shot(g,art,duck,220+i*440+(int)Math.Round((duck.X-duck.PropX)/duck.Z)*4,424,4);
                }
                b.Save("preview/interactions.png",ImageFormat.Png);
            }
            using(var b=new Bitmap(9*144,3*136))
            using(var g=Graphics.FromImage(b))
            {
                g.Clear(Color.FromArgb(220,227,196));
                for(int i=0;i<Breed.All.Length;i++)
                {
                    var p=NewPet(i);
                    p.Facing=i%2==0?1:3;
                    Shot(g,art,p,72+(i%9)*144,115+i/9*136,p.Pet.Small?5:3);
                }
                b.Save("preview/animals.png",ImageFormat.Png);
            }
        }
    }
}
