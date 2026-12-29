using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;

namespace StardewAnimal
{
    static partial class Tests
    {
        static readonly HashSet<string> seen=new HashSet<string>();
        static void CheckPose(Art art,Life p)
        {
            var pose=Pose.For(p);
            string key=p.Sheet+" "+pose.Frame;
            if(!seen.Add(key))return;
            Bitmap texture=art.Get(p.Sheet);
            int size=p.Pet.Small?16:32,cols=p.Pet.Type==Family.Horse?7:4;
            int x=pose.Frame%cols*size,y=pose.Frame/cols*size;
            Check(x>=0&&x+size<=texture.Width&&y>=0&&y+size<=texture.Height,"invalid frame "+key);
            int opaque=0;
            for(int v=0;v<size;v++)for(int u=0;u<size;u++)if(texture.GetPixel(x+u,y+v).A>32)opaque++;
            Check(opaque>7,"empty frame "+key);
        }
        static void Sample(Art art,Life p,int steps)
        {
            for(int j=0;j<steps;j++)
            {
                p.Tick(.1,new Point(200,300));
                CheckPose(art,p);
                if(p.X<p.Left-.01||p.Y<p.Top-.01||p.X>p.Right+.01||p.Y>p.Bottom+.01)
                    throw new Exception("escaped work area "+p.Pet.Art+" "+p.Status);
            }
        }
        static void SampleAction(Art art,Life p,double seconds)
        {
            Sample(art,p,(int)Math.Ceiling(seconds*10/p.ActionRate));
        }
        static void Speeds(Art art)
        {
            Check(NewPet(0).S.SpeedPercent==75,"relaxed default");
            foreach(int speed in Settings.Speeds)
            {
                var hen=NewPet(0);hen.S.SpeedPercent=speed;
                double ratio=speed/100.0;
                double start=hen.X;
                hen.Track();Advance(hen,1);
                double moved=Math.Sqrt(Math.Pow(hen.X-start,2)+Math.Pow(hen.Y-hen.StartY,2));
                Check(Math.Abs(moved-44*hen.Z*ratio)<.001,"movement "+speed);
                Check(Math.Abs(hen.Stride-44*ratio)<.001,"walk cycle "+speed);
                hen.Feed(true);Advance(hen,1.18/ratio);
                Check(hen.Feeding&&Pose.For(hen).Frame==27,"peck frame "+speed);
                Advance(hen,1.90/ratio);
                Check(hen.Act==Activity.Eat,"feeding still visible "+speed);
                Advance(hen,.05/ratio);
                Check(hen.Act==Activity.Rest,"feeding finished "+speed);
                hen.Play(true);Advance(hen,4.28/ratio);
                Check(hen.Act==Activity.Ball,"ball chase "+speed);
                Advance(hen,.05/ratio);Check(hen.Act==Activity.Rest,"caught ball "+speed);
                hen.Produce();Advance(hen,1.61/ratio);
                Check(hen.Drop<0,"laying anticipation "+speed);
                Advance(hen,.08/ratio);Check(hen.Drop==0,"laying complete "+speed);
                Advance(hen,9.8);Check(hen.Drop==0,"pickup not early "+speed);
                Advance(hen,.25);Check(hen.S.Items[0]==1&&hen.Drop<0,"ten-second pickup "+speed);
                hen.Tap();Advance(hen,1.7);hen.Tap();
                Check(hen.Taps==1&&hen.Bubble==Mood.Love,"tap timeout "+speed);
                for(int i=0;i<3;i++){Advance(hen,.5);hen.Tap();}
                Check(hen.Bubble==Mood.Annoyed,"four taps "+speed);
                hen.MoveTo(hen.Work,600,520,true);
                Advance(hen,.19/ratio);
                Check(hen.X==600&&hen.Y==520&&Pose.For(hen).Frame==1,"immediate drag, scaled pose "+speed);
                hen.MoveTo(hen.Work,735,550,false);
                Check(hen.HomeX==735&&hen.HomeY==550,"immediate drop "+speed);
                hen.S.BreakMinutes=25;hen.RestartTimer();hen.Sleep();Advance(hen,1501);
                Check(hen.Reminder>0,"real-time reminder "+speed);
                var duck=NewPet(5);duck.S.SpeedPercent=speed;
                duck.Swim();Advance(duck,4.35/ratio);
                Check(duck.Diving&&Pose.For(duck).Frame==55,"dive frame "+speed);
                Advance(duck,5.07/ratio);
                Check(duck.Act==Activity.Pond,"pond still visible "+speed);
                Advance(duck,.06/ratio);
                Check(duck.Act==Activity.Rest&&duck.X==duck.HomeX,"pond gone "+speed);
            }
            var swimmer=NewPet(5);
            using(var b=new Board(art,swimmer))
            {
                swimmer.Swim();Advance(swimmer,2.5);
                double x=swimmer.X,t=swimmer.T;
                b.Hit("speed50");
                Check(swimmer.X==x&&swimmer.T==t&&swimmer.IsSwimming,"no reset on speed change");
                Advance(swimmer,.6);
                Check(Math.Abs(swimmer.T-t-.3)<.001,"new rate applies immediately");
                b.Hit("speed100");Advance(swimmer,.5);
                Check(Math.Abs(swimmer.T-t-.8)<.001,"full speed resumes");
                b.Hit("speed75");swimmer.SetPet(0);
                Check(swimmer.S.SpeedPercent==75,"shared speed");
            }
        }
        static void Behavior(Art art)
        {
            Speeds(art);
            var pet=NewPet(0);
            Check(!pet.Baby&&pet.Sheet=="White Chicken","default adult");
            var sounds=new List<string>();pet.PlaySound=sounds.Add;
            foreach(Mood m in new[]{Mood.Love,Mood.Music,Mood.Curious,Mood.Annoyed})
            {
                pet.Tap();Check(pet.Bubble==m&&pet.BubbleTime>0,"tap mood "+m);Advance(pet,.24);
            }
            Check(sounds.Count==0,"starts muted");
            pet.S.Sound=true;Advance(pet,2.3);pet.Tap();
            Check(pet.Taps==1&&sounds.Single()=="cluck","new streak");
            pet.Data.Full=44;pet.Feed(true);Advance(pet,3.4/pet.ActionRate);
            Check(pet.Data.Full>70&&pet.Bubble==Mood.Love,"feeding");
            pet.Track();double x=pet.X;Advance(pet,1.5);
            Check(pet.X<x&&pet.Follow,"follow");
            pet.Track();Check(!pet.Follow&&pet.HomeX==pet.X,"stop tracking");
            pet.Sleep();Advance(pet,24);Check(pet.Act==Activity.Sleep,"forced nap");
            pet.Tap();Check(pet.Act!=Activity.Sleep,"tap wakes");
            pet.Stop();pet.S.Range=0;
            var home=pet.X;Advance(pet,120);Check(pet.X==home,"locked area");
            pet.S.BreakMinutes=25;pet.RestartTimer();pet.Sleep();Advance(pet,1501);
            Check(pet.Reminder>0&&pet.TimerMinutes==25,"rest reminder");
            for(int id=0;id<Breed.All.Length;id++)
            {
                var p=NewPet(id);
                var b=p.Pet;
                if(b.Voice!=null)
                {
                    using(var input=Art.Resource(b.Voice+".wav"))
                    using(var player=new SoundPlayer(input))
                    {player.Load();Check(player.IsLoadCompleted&&input.Length>44,"effect "+b.Voice);}
                }
                CheckPose(art,p);
                if(b.Regular>=0)
                {
                    Check(p.Produce(),"trigger product "+b.Art);SampleAction(art,p,2);
                    Check(p.Drop==b.Regular,"expected normal product "+b.Art);
                    p.Collect(true);p.Collect(true);
                    Check(p.S.Items[b.Regular]==1,"one pickup "+b.Art);
                    if(b.Type==Family.Sheep)
                    {
                        Check(p.Sheet=="ShearedSheep"&&!p.Produce(),"no duplicate wool");
                        p.SetPet(0);p.SetPet(id);
                        Check(p.Sheet=="ShearedSheep","persistence on switching");
                        p.Sleep();Sample(art,p,810);Check(p.Sheet=="Sheep","regrowth");
                    }
                }
                for(int run=0;run<(b.Days>0?2:1);run++)
                {
                    if(run==1)
                    {
                        p.ToggleAge();Check(p.Baby&&!p.Produce(),"no juvenile product");
                        Check(p.Data.GrownOn==DateTime.Today.AddDays(b.Days).Ticks,"age deadline");
                    }
                    p.Feed(true);SampleAction(art,p,3.5);
                    p.Play(true);SampleAction(art,p,4.5);
                    Check(p.Act==Activity.Rest,"play completed");
                    p.Talent();SampleAction(art,p,10);
                    p.Sleep();Sample(art,p,55);p.Sleep();
                    p.Track();Sample(art,p,45);p.Track();
                    p.Stop();
                    for(int direction=0;direction<4;direction++)
                    {
                        p.Facing=direction; p.Moving=true;
                        for(int j=0;j<10;j++){p.Stride=j*4;CheckPose(art,p);}
                    }
                    p.Stop();
                    p.SetClock(new DateTime(2026,7,12,11,0,0));
                    var acts=new HashSet<Activity>();
                    for(int j=0;j<4800;j++){Sample(art,p,1);acts.Add(p.Act);}
                    Check(acts.Contains(Activity.Walk)&&acts.Contains(Activity.Eat),"autonomy "+b.Art);
                    if(b.Regular>=0&&!p.Baby)Check(acts.Contains(Activity.Produce)&&p.Data.Count>1,"automatic harvest "+b.Art);
                    if(b.Type==Family.Duck)Check(acts.Contains(Activity.Pond),"swims unprompted");
                    if(p.Baby)Check(!acts.Contains(Activity.Produce),"no spontaneous juvenile products");
                }
            }
            Console.WriteLine("Verified {0} distinct sprite frames, including {1} adult variants.",seen.Count,Breed.All.Length);
            var sample=NewPet(0);
            sample.Produce();Advance(sample,10.5+1.65/sample.ActionRate);
            Check(sample.Drop<0&&sample.S.Items[0]==1,"auto pickup");
            sample.Produce();Advance(sample,1.9/sample.ActionRate);sample.SetPet(5);
            Check(sample.S.Items[0]==2&&sample.Drop<0,"collect on change");
            sample.Data.Bond=100;
            for(int i=0;i<20;i++)
            {
                sample.Data.Full=80;sample.Produce();Advance(sample,1.8/sample.ActionRate);sample.Collect(false);
            }
            Check(sample.S.Items[7]>0&&sample.S.Items[6]>0,"duck feathers and eggs");
            var collection=new Settings{Weather=1};
            var friend=new Life(collection,new Rectangle(0,0,1920,1040),8);
            for(int i=0;i<Breed.All.Length;i++)
            {
                friend.SetPet(i);
                if(friend.Pet.Regular<0)continue;
                friend.Data.Bond=100;
                for(int j=0;j<(friend.Pet.Deluxe<0?1:45);j++)
                {
                    friend.Data.Full=90;
                    friend.Produce();Advance(friend,2/friend.ActionRate);friend.Collect(false);
                }
            }
            for(int i=0;i<Breed.Items.Length;i++)Check(collection.Items[i]>0,"unreachable collectible "+Breed.Items[i].En);
        }
        static void PondAndMenu(Art art)
        {
            foreach(Rectangle work in new[]{new Rectangle(0,0,1280,680),new Rectangle(-1920,-180,1920,1040),
                new Rectangle(0,0,2560,1080),new Rectangle(0,0,1080,2340),new Rectangle(80,0,768,512)})
            foreach(int z in new[]{3,5,7})
            foreach(int origin in new[]{work.Left,work.Right,work.Left+work.Width/2})
            {
                var p=new Life(new Settings{Pet=5,Zoom=z,Placed=true,Weather=1,X=origin,Y=work.Bottom},work,200);
                double startX=p.X,startY=p.Y;
                float factor;
                var panel=MenuWindow.Fit(work,new Point((int)startX,(int)startY),z,1.5f,out factor);
                Check(work.Contains(panel),"menu fits "+work);
                p.Swim();Check(p.Act==Activity.Pond&&!p.IsSwimming,"approach");
                Check(p.Y==startY,"no jump on spawn");
                Check(p.PropX-44*z>=work.Left&&p.PropX+44*z<=work.Right&&
                      p.PropY-49*z>=work.Top&&p.PropY+24*z<=work.Bottom,"pond fits "+work);
                SampleAction(art,p,1.9);
                Check(p.IsSwimming&&!p.Diving&&Pose.For(p).Frame>=28,"swimming frames");
                SampleAction(art,p,2.5);
                Check(p.Diving&&Pose.For(p).Frame>=54,"diving frames");
                SampleAction(art,p,5.3);
                Check(p.Act==Activity.Rest&&p.X==startX&&p.Y==startY,"return to bank");
                p.Swim();Sample(art,p,30);p.MoveTo(work,origin,work.Top,false);
                Check(!p.IsSwimming&&!p.Dragging&&p.Y>=p.Top,"drag cancels swim");
            }
            var pet=NewPet(0);
            using(var b=new Board(art,pet))
            using(var bitmap=new Bitmap(Board.W,Board.H))
            using(var g=Graphics.FromImage(bitmap))
            {
                var visited=new HashSet<string>();
                for(int page=0;page<5;page++)
                {
                    b.Hit("tab"+page);
                    for(int sub=0;sub<(page==1?5:page==3?3:1);sub++)
                    {
                        b.Group=sub;b.Sheet=sub;b.Draw(g);
                        foreach(var t in b.Buttons)
                        {
                            Check(b.At(t.Center)==t.Id,"distinct mouse target "+t.Id);
                            Check(new Rectangle(0,0,Board.W,Board.H).Contains(t.Bounds),"button bounds "+t.Id);
                            visited.Add(t.Id);
                        }
                        b.Key="";b.Navigate(1,0,true);
                        for(int i=0;i<b.Buttons.Count;i++)b.Navigate(1,0,true);
                        Check(b.Key=="tab"+page,"keyboard traversal");
                    }
                }
                Check(visited.Count(t=>t.StartsWith("animal"))==Breed.All.Length,"roster access");
                b.Hit("animal5");b.Hit("age");Check(pet.Baby,"change age");
                b.Hit("age");b.Hit("trick");Check(pet.Act==Activity.Pond,"duck menu");
                b.Hit("animal0");Check(!pet.IsSwimming&&pet.Sheet=="White Chicken","change during pond");
                for(int w=1;w<=5;w++)
                {
                    b.Hit("sky"+w);Check((int)pet.Weather==w,"manual weather");
                    using(var stage=new Stage(art,pet)){stage.Draw();}
                }
                b.Hit("sky0");pet.SetClock(new DateTime(2026,12,3,20,15,0));Sky before=pet.Weather;
                pet.SetClock(new DateTime(2026,12,3,20,59,0));Check(before==pet.Weather,"auto weather stability");
            }
        }
        static void Saves()
        {
            var dir=Path.GetFullPath("tests/tmp/profile-"+Guid.NewGuid().ToString("N"));
            var journal=new Journal(dir);
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir,"pet.json"),"{\"Pet\":4,\"Zoom\":6}");
            var s=journal.Load();
            Check(s.SpeedPercent==75&&s.Pet==4&&s.Zoom==6,"legacy profile gets slower default");
            s.SpeedPercent=50;s.Items[5]=23;s.Pets[4].Nick="金豆";
            Check(journal.Save(s),"save");
            s.Pet=10;Check(journal.Save(s),"backup");
            var latest=journal.Load();
            Check(latest.Pet==10&&latest.SpeedPercent==50,"read latest with speed");
            File.WriteAllText(Path.Combine(dir,"pet.json"),"{bad");
            var read=new Journal(dir);
            Settings copy=read.Load();
            Check(copy.Pet==4&&copy.Items[5]==23&&copy.Pets[4].Nick=="金豆","recover valid state");
            Check(read.Save(copy),"repair");
            Check(File.ReadAllText(Path.Combine(dir,"pet.json.bak")).Contains("金豆"),"protect good backup");
            copy.Zoom=-1;copy.Range=44;copy.Pet=200;copy.Items=null;copy.Pets=null;copy.SpeedPercent=0;copy.Validate();
            Check(copy.SpeedPercent==75,"invalid speed fallback");
            Check(copy.Pets.Length==Breed.All.Length&&copy.Zoom==3&&copy.Range==2&&copy.Pet<Breed.All.Length,"invalid settings");
        }
    }
}
