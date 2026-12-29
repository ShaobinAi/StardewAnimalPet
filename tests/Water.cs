using System;
using System.Collections.Generic;
using System.Drawing;

namespace StardewAnimal
{
    static partial class Tests
    {
        // Sample open water clear of the duck, splashes, lily pads and shore.
        static int WaterSample(Bitmap frame,int cx,int cy)
        {
            int hash=17;
            for(int j=-10;j<-5;j++)
                for(int i=-9;i<=9;i++)
                    hash=unchecked(hash*31+frame.GetPixel(cx+i,cy+j).ToArgb());
            return hash;
        }
        static void Water(Art art)
        {
            foreach(int speed in Settings.Speeds)
            foreach(bool baby in new[]{false,true})
            {
                var p=NewPet(5);
                p.S.SpeedPercent=speed;
                if(baby)p.ToggleAge();
                p.Resize(baby?7:3);
                p.X=baby?p.Left+.35:p.Right-.35;
                p.Y=baby?p.Bottom:p.Top+.25;
                p.Anchor();p.Swim();
                using(var stage=new Stage(art,p))
                {
                    stage.Draw();
                    var origin=stage.Origin;
                    int cx=((int)Math.Round(p.PropX)-origin.X)/p.Z;
                    int cy=((int)Math.Round(p.PropY)-origin.Y)/p.Z;
                    var phases=new HashSet<int>();
                    double previous=0;
                    for(int i=0;i<45;i++)
                    {
                        double next=.63+i*.2;
                        Advance(p,(next-previous)/p.ActionRate);
                        previous=next;
                        stage.Draw();
                        Check(stage.Origin==origin,"stationary pond from jump to return");
                        Check(Math.Abs(origin.X+stage.Foot.X*p.Z-p.X)<=(p.Z+1)*.5 &&
                              Math.Abs(origin.Y+stage.Foot.Y*p.Z-p.Y)<=(p.Z+1)*.5,"duck aligns with water layer");
                        if(i<10)phases.Add(WaterSample(stage.Scenery,cx,cy));
                        if(i<40)
                        {
                            for(int col=-31;col<=31;col++)
                                if(stage.Scenery.GetPixel(cx+col,cy).A!=255)
                                    throw new InvalidOperationException("gap across pond at "+col);
                        }
                    }
                    Check(phases.Count==10,"ten distinct water phases");
                    Advance(p,.13/p.ActionRate);
                    stage.Draw();
                    Check(p.Act==Activity.Rest&&stage.Scenery.GetPixel(cx,cy).A==0,"pond clears on return");
                    p.Swim();Advance(p,1.35/p.ActionRate);stage.Draw();
                    double contact=p.Splash.X,at=p.T,x=p.X;
                    int before=WaterSample(stage.Scenery,cx,cy);
                    p.Tap();Advance(p,1.1/p.ActionRate);stage.Draw();
                    Check(p.T==at&&p.X==x&&p.Bubble==Mood.Love,"duck pauses for petting");
                    Check(p.WaterTime-p.Splash.Born>.8&&before!=WaterSample(stage.Scenery,cx,cy),
                          "splash dissipates and water moves while petting");
                    Advance(p,1.5/p.ActionRate);
                    Check(p.Splash.X==contact&&p.X!=x,"entry splash anchored to water");
                    Advance(p,1.6/p.ActionRate);stage.Draw();
                    Check(p.Diving&&stage.Scenery.GetPixel(cx,cy).A==255,"pond remains during dive");
                    p.SetPet(0);stage.Draw();
                    Check(stage.Scenery.GetPixel(cx,cy).A==0,"no pond after switching pets");
                }
            }
        }
    }
}
