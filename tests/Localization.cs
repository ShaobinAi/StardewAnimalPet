using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;

namespace StardewAnimal
{
    static partial class Tests
    {
        static void Languages(Art art)
        {
            Check(Breed.All.Length==27&&Breed.All.Count(b=>b.Type==Family.Cat)==5&&
                  Breed.All.Count(b=>b.Type==Family.Dog)==5,"five cats and five dogs");
            var resources=typeof(Art).Assembly.GetManifestResourceNames();
            Check(!resources.Contains("cat5.png")&&!resources.Contains("dog5.png"),"unused variants not embedded");
            foreach(var label in Breed.Items.Concat(Breed.Groups).Concat(Breed.Weather)
                .Concat(Breed.All.SelectMany(b=>new[]{b.Name,b.Talent,b.Harvest})))
                Check(label.Zh.Length>0&&label.En.Length>0&&label.En.All(c=>c<=127),"translated "+label.Zh);

            var p=NewPet(0);
            using(var b=new Board(art,p))
            using(var bmp=new Bitmap(Board.W,Board.H))
            using(var g=Graphics.FromImage(bmp))
            {
                b.Hit("lang-zh");
                Check(!p.English&&p.Name=="白鸡","Chinese header");
                Check(b.NoticeText=="StardewAnimal 为非官方同人作品，本软件原创代码版权归开发者所有，《星露谷物语》（Stardew Valley）及其相关游戏素材的版权归 ConcernedApe 及相应权利人所有。","approved notice");
                b.Draw(g,true);
                Check(b.Buttons.Count==1&&b.At(b.Buttons[0].Center)=="close","notice has only a dismiss action");
                b.Hit("tab4");b.Draw(g);
                b.Key="lang-zh";b.Navigate(1,0,false);
                Check(b.Key=="lang-en"&&!b.Hit(b.Key)&&b.Page==4,"keyboard language change");
                Check(p.Name=="White Chicken"&&p.Status=="Resting","English header");
                Check(b.NoticeText.Contains("unofficial fan project")&&b.NoticeText.Contains("ConcernedApe")&&
                      b.NoticeText.Contains("Stardew Valley")&&b.NoticeText.All(c=>c<128),"English notice");
                p.Data.Nick="小米";
                b.Hit("lang-zh");Check(p.Name=="小米","keep nickname in Chinese");
                b.Hit("lang-en");Check(p.Name=="小米","keep nickname in English");
                p.Data.Nick="";
                p.Produce();Advance(p,2/p.ActionRate);p.Collect(true);
                Check(p.DesktopText=="Egg  +1","English pickup");
                b.Hit("lang-zh");Check(p.DesktopText=="白鸡蛋  +1"&&p.S.Items[0]==1,"translate visible pickup");
                p.SetPet(5);p.Swim();Advance(p,4.05/p.ActionRate);
                double at=p.T;
                Check(p.Status=="潜水觅食","Chinese dive");
                b.Hit("lang-en");
                Check(p.Status=="Diving"&&p.T==at&&p.Diving,"language preserves swim");
                p.Reminder=5;Check(p.DesktopText.StartsWith("Time for a break"),"English break");
                b.Hit("lang-zh");Check(p.DesktopText.StartsWith("休息"),"Chinese break");
                p.Reminder=0;

                foreach(string lang in new[]{"en","zh"})
                {
                    b.Hit("lang-"+lang);b.Key="";
                    for(int i=0;i<Breed.All.Length;i++)
                    {
                        p.SetPet(i);p.Data.Bond=100;
                        b.Hit("tab0");b.Draw(g);
                        b.Hit("tab1");b.Draw(g);
                        Check(b.Buttons.Any(t=>t.Id=="animal"+i),"localized pet card "+i);
                    }
                    p.SetPet(4);p.Data.Bond=100;
                    p.Play(false);b.Hit("tab0");b.Draw(g);
                    for(int i=0;i<=5;i++){p.WeatherTo(i);b.Hit("tab2");b.Draw(g);}
                    b.Hit("tab3");
                    for(int i=0;i<3;i++){b.Sheet=i;b.Draw(g);}
                    b.Hit("tab4");b.Draw(g);
                    foreach(string above in new[]{"through","auto"})
                    {
                        b.Key=above;b.Navigate(0,1,false);
                        Check(b.Key=="startup","keyboard access to startup from "+above);
                        b.Navigate(0,-1,false);
                        Check(b.Key=="through"||b.Key=="auto","navigate back from startup");
                    }
                    b.Key="";
                    foreach(var t in b.Buttons)
                        Check(b.At(t.Center)==t.Id&&(t.Bounds.Bottom<423||t.Id=="hide"||t.Id=="quit"),"language menu target "+t.Id);
                }
            }
        }

        static void LegacyRoster()
        {
            var dir=Path.GetFullPath("tests/tmp/profile-"+Guid.NewGuid().ToString("N"));
            Check(new Journal(dir).Load().Language=="en","first launch starts in English");
            Directory.CreateDirectory(dir);
            var file=Path.Combine(dir,"pet.json");
            File.WriteAllText(file+".bak","{\"Language\":\"zh\"}");
            Check(new Journal(dir).Load().Language=="zh","backup alone preserves Chinese");
            var old=Enumerable.Range(0,29).Select(i=>new Diary{Nick="Pet"+i,Bond=40+i,Count=10*i}).ToArray();
            var json=new JavaScriptSerializer();
            for(int i=0;i<29;i++)
            {
                File.WriteAllText(file,json.Serialize(new{Pet=i,Pets=old,SpeedPercent=50,Items=new[]{6,7}}));
                var journal=new Journal(dir);
                var s=journal.Load();
                int original=i==19?14:i==25?20:i;
                Check(s.Language=="zh"&&s.Pets.Length==27&&s.Pets[s.Pet].Nick=="Pet"+original,"old selection "+i);
                Check(s.SpeedPercent==50&&s.Items[1]==7,"old settings and basket "+i);
                s.Language="en";
                Check(journal.Save(s),"save upgraded roster");
                var next=new Journal(dir).Load();
                Check(next.Language=="en"&&next.Pet==s.Pet&&next.Pets[next.Pet].Bond==40+original,"restart preserves selection "+i);
                if(i==28)
                {
                    Check(Breed.All[next.Pet].Type==Family.Horse,"horse remains horse");
                    int[] kept=Enumerable.Range(0,29).Where(n=>n!=19&&n!=25).ToArray();
                    for(int n=0;n<kept.Length;n++)Check(next.Pets[n].Count==10*kept[n],"old diary "+kept[n]);
                    File.WriteAllText(file,"{bad");
                    var rescued=new Journal(dir).Load();
                    Check(rescued.Pet==26&&rescued.Pets[26].Nick=="Pet28","old backup also migrates");
                }
            }
            File.WriteAllText(file,"{\"Language\":\"unknown\",\"Pet\":5}");
            Check(new Journal(dir).Load().Language=="zh","unknown language fallback");
        }
    }
}
