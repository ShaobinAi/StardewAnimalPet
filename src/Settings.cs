using System;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace StardewAnimal
{
    sealed class Diary
    {
        public string Nick="";
        public double Full=82, Energy=92, CoatWait;
        public int Bond=20, Count;
        public long GrownOn;
        public bool Baby { get { return GrownOn>DateTime.Today.Ticks; } }
    }

    sealed class Settings
    {
        public const int DefaultSpeed=75;
        public static readonly int[] Speeds={50,DefaultSpeed,100};
        public int SpeedPercent=DefaultSpeed;
        public string Language="zh";
        public int RosterVersion;
        public int Pet, Zoom=5, Range=1, Weather, BreakMinutes;
        public bool Top=true, Sound, AutoHide, Placed;
        public int X,Y;
        public int[] Items=new int[Breed.Items.Length];
        public Diary[] Pets=new Diary[Breed.All.Length];
        public Settings()
        {
            for(int i=0;i<Pets.Length;i++)Pets[i]=new Diary();
        }
        public static int Clamp(int v,int lo,int hi){return Math.Max(lo,Math.Min(hi,v));}
        // Versions through 1.2 stored the 29 diaries in display order. Keep
        // each surviving animal's own diary, including both turtle variants.
        public void UpgradeRoster()
        {
            if(RosterVersion!=0)return;
            const int purpleCat=19,purpleDog=25;
            var previous=Pets;
            Pets=new Diary[Breed.All.Length];
            int selected=Pet;
            for(int old=0,i=0;old<29;old++)
            {
                if(old==purpleCat||old==purpleDog)continue;
                if(previous!=null&&old<previous.Length)Pets[i]=previous[old];
                if(selected==old)Pet=i;
                ++i;
            }
            if(selected==purpleCat)Pet=Array.FindIndex(Breed.All,b=>b.Type==Family.Cat);
            if(selected==purpleDog)Pet=Array.FindIndex(Breed.All,b=>b.Type==Family.Dog);
            RosterVersion=1;
        }
        public void Validate()
        {
            if(Language!="en")Language="zh";
            Pet=Clamp(Pet,0,Breed.All.Length-1);
            Zoom=Clamp(Zoom,3,7);
            if(Array.IndexOf(Speeds,SpeedPercent)<0)SpeedPercent=DefaultSpeed;
            Range=Clamp(Range,0,2);
            Weather=Clamp(Weather,0,5);
            if(BreakMinutes!=25&&BreakMinutes!=45)BreakMinutes=0;
            Array.Resize(ref Items,Breed.Items.Length);
            Array.Resize(ref Pets,Breed.All.Length);
            for(int i=0;i<Items.Length;i++)Items[i]=Clamp(Items[i],0,9999999);
            for(int i=0;i<Pets.Length;++i)
            {
                var d=Pets[i]??(Pets[i]=new Diary());
                if(d.Nick==null||d.Nick.Length>8)d.Nick="";
                d.Bond=Clamp(d.Bond,0,100);
                d.Energy=Math.Min(100,Math.Max(0,d.Energy));
                d.Full=Math.Min(100,Math.Max(0,d.Full));
                d.CoatWait=Breed.All[i].Type==Family.Sheep?Math.Min(78,Math.Max(0,d.CoatWait)):0;
                if(Breed.All[i].Days==0 || d.GrownOn>DateTime.Today.AddDays(15).Ticks)d.GrownOn=0;
            }
        }
    }

    sealed class Journal
    {
        readonly string path;
        readonly JavaScriptSerializer json=new JavaScriptSerializer();
        bool recovered;
        string previous;
        public Journal(string folder){path=Path.Combine(folder,"pet.json");}
        public Settings Load()
        {
            // Only a first launch starts in English. Older saves without Language used Chinese.
            if(!File.Exists(path)&&!File.Exists(path+".bak"))return new Settings{Language="en"};
            foreach(string file in new[]{path,path+".bak"})
            {
                if(!File.Exists(file))continue;
                try
                {
                    var s=json.Deserialize<Settings>(File.ReadAllText(file,Encoding.UTF8));
                    s.UpgradeRoster();
                    s.Validate();
                    return s;
                }
                catch(Exception){recovered=true;}
            }
            return new Settings();
        }
        public bool Save(Settings s)
        {
            try
            {
                s.RosterVersion=1;
                string text=json.Serialize(s);
                if(text==previous)return true;
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path+".tmp",text,new UTF8Encoding(false));
                if(File.Exists(path))File.Replace(path+".tmp",path,recovered?null:path+".bak");
                else File.Move(path+".tmp",path);
                recovered=false;
                previous=text;
                return true;
            }
            catch(IOException){return false;}
            catch(UnauthorizedAccessException){return false;}
        }
    }
}
