using System;
using System.Drawing;

namespace StardewAnimal
{
    // World positions are desktop pixels. Distances and arc heights in the animations are sprite pixels.
    sealed class Life
    {
        public readonly Settings S;
        public Breed Pet {get{return Breed.All[S.Pet];}}
        public Diary Data {get{return S.Pets[S.Pet];}}
        public bool English {get{return S.Language=="en";}}
        public string Local(string zh,string en){return English?en:zh;}
        public string Local(Phrase phrase){return English?phrase.En:phrase.Zh;}
        public string Name {get{return String.IsNullOrWhiteSpace(Data.Nick)?Local(Pet.Name):Data.Nick;}}
        public string Age {get{return Baby?Local("幼年","Baby"):Local("成年","Adult");}}
        public bool Baby {get{return Pet.Days>0&&Data.Baby;}}
        public string Sheet {get{return Pet.Sheet(Baby,Sheared>0);}}
        public int Z {get{return S.Zoom;}}
        public double ActionRate {get{return S.SpeedPercent/100.0;}}
        public Activity Act {get;private set;}
        public int Facing=1, Sign=1, Drop=-1, Taps;
        public double X,Y,Time,T,Duration,Stride,DropAge,DropMotion,Reminder;
        public double Sheared {get{return Data.CoatWait;}}
        public double PropX,PropY,PropHeight,HomeX,HomeY;
        public bool Moving,Feeding,Playing,Dragging;
        public int Variation;
        Phrase notice;
        public string Toast {get{return Local(notice);}}
        public string DesktopText {get{return Reminder>0?Local("休息一下，望望远处吧","Time for a break. Rest your eyes!"):ToastTime>0?Toast:null;}}
        public double ToastTime;
        public Mood Bubble;
        public double BubbleTime, BubbleLength;
        public Action<string> PlaySound;
        public Action Changed;
        public Rectangle Work;
        public Sky Weather;
        public bool Night;
        public double Left,Right,Top,Bottom;
        public const double Landing=1.22,Takeoff=8.22;
        public struct Wave { public double X,Born; public bool Still; }
        public double WaterTime {get;private set;}
        public Wave Splash;
        // At most three half-second strokes can overlap a 1.2 second ripple.
        public readonly Wave[] Ripples=new Wave[3];
        int stroke;
        public bool IsSwimming {get{return Act==Activity.Pond && T>=Landing && T<Takeoff;}}
        static bool DiveAt(double t){return t>=3.65&&t<4.94 || t>=6.55&&t<7.45;}
        public bool Diving {get{return IsSwimming && DiveAt(T);}}
        public bool ManualSleep {get;private set;}
        public bool Follow {get;private set;}
        public double StartX,StartY;
        double targetX,targetY,nextHarvest,nextTrick,nextSwim,lastPet=-50,firstTap=-50,hold,breakTime;
        bool foodGiven,triggered,landed,returnHome;
        int lastHour=-1;
        Random random;
        public Life(Settings state,Rectangle work,int seed)
        {
            S=state;
            random=new Random(seed);
            SetWork(work);
            X=S.Placed?S.X:work.Right-Math.Min(work.Width/4,46*Z);
            Y=S.Placed?S.Y:Bottom;
            ClampPosition();
            Anchor();
            SetPet(S.Pet);
            SetClock(DateTime.Now);
            RestartTimer();
        }
        public void SetWork(Rectangle r)
        {
            Work=r;
            int margin=Math.Min(20*Z,r.Width/3);
            Left=r.Left+margin;
            Right=r.Right-margin;
            Top=r.Top+Math.Min(57*Z,r.Height*2/3);
            Bottom=r.Bottom-Math.Min(6*Z,r.Height/5);
        }
        public void SetClock(DateTime local)
        {
            int stamp=local.DayOfYear*24+local.Hour;
            Night=local.Hour>=22||local.Hour<6;
            if(stamp==lastHour && S.Weather==0)return;
            lastHour=stamp;
            Weather=SkyFor(local,(Sky)S.Weather);
        }
        public static Sky SkyFor(DateTime d,Sky mode)
        {
            if(mode!=Sky.Auto)return mode;
            int roll=(d.DayOfYear*71+d.Year*7+(d.Hour/3)*37)%100;
            bool cold=d.Month<=2||d.Month==12;
            return roll<45?Sky.Clear:roll<68?Sky.Breeze:cold?Sky.Snow:
                roll>91&&d.Month>=5&&d.Month<=9?Sky.Thunder:Sky.Rain;
        }
        public void WeatherTo(int index)
        {
            S.Weather=index; lastHour=-1; SetClock(DateTime.Now); Notify();
        }
        static double Limit(double v,double lo,double hi){return Math.Max(lo,Math.Min(hi,v));}
        double Between(double a,double b){return a+(b-a)*random.NextDouble();}
        static double Ease(double a){a=Limit(a,0,1);return a*a*(3-2*a);}
        public void ClampPosition()
        {
            X=Limit(X,Left,Right); Y=Limit(Y,Top,Bottom);
        }
        public void Anchor()
        {
            S.X=(int)Math.Round(HomeX=X);
            S.Y=(int)Math.Round(HomeY=Y);
            S.Placed=true;
            returnHome=false;
        }
        void Notify(){if(Changed!=null)Changed();}
        void Sound(string id){if(S.Sound&&id!=null&&PlaySound!=null)PlaySound(id);}
        void Reward(int points){Data.Bond=Math.Min(100,Data.Bond+points);}
        void Express(Mood mood,double duration)
        {
            Bubble=mood; BubbleLength=BubbleTime=duration;
        }
        public void Message(string zh,string en,double seconds)
        {
            notice=new Phrase(zh,en);ToastTime=seconds;
        }
        public string Status
        {
            get
            {
                if(BubbleTime>0 && Bubble==Mood.Annoyed)return Local("有点烦了","Grumpy");
                if(Drop>=0)return Local("等你来捡","Ready to collect");
                if(BubbleTime>0&&Bubble==Mood.Love)return Local("很开心","Really happy");
                switch(Act)
                {
                    case Activity.Walk:return Local("在散步","Walking");
                    case Activity.Sleep:return Local("睡着了","Sleeping");
                    case Activity.Eat:return foodGiven?Local("在吃点心","Eating"):Local("在觅食","Foraging");
                    case Activity.Held:return Local("被抱起来了","Being held");
                    case Activity.Ball:return Local("在追球","Chasing a ball");
                    case Activity.Butterfly:return Local("在追蝴蝶","Chasing a butterfly");
                    case Activity.Pond:return Diving?Local("潜水觅食","Diving"):IsSwimming?Local("在游泳","Swimming"):Local("在水边","By the pond");
                    case Activity.Follow:return Local("跟着你","Following you");
                    case Activity.Specialty:
                        if(Variation==1)return Pet.Type==Family.Cat?Local("伸懒腰","Stretching"):
                            Pet.Type==Family.Dog?Local("在喘气","Panting"):Local("在探头","Peeking out");
                        return Local(Pet.Talent.Zh,Pet.Type==Family.Cat?"Grooming":Pet.Type==Family.Dog?"Wagging tail":"In its shell");
                    case Activity.Produce:
                        if(!English)return Pet.Harvest.Zh;
                        if(Pet.Lays)return "Laying an egg";
                        if(Pet.Type==Family.Pig)return "Digging";
                        if(Pet.Companion)return "Finding a gift";
                        if(Pet.Type==Family.Rabbit)return "Being brushed";
                        return Pet.Type==Family.Sheep?"Being sheared":"Being milked";
                    default:return Data.Full<32?Local("肚子饿了","Hungry"):Data.Energy<25?Local("有点困了","Sleepy"):Local("在发呆","Resting");
                }
            }
        }
        public void SetPet(int index)
        {
            Collect(false); S.Pet=index;
            ToastTime=BubbleTime=hold=0;
            Taps=0; lastPet=firstTap=-50;
            Follow=ManualSleep=Dragging=false;
            Facing=0; Sign=1;
            nextHarvest=Time+Between(32,48);
            nextSwim=Time+Between(6,10);
            nextTrick=Time+Between(12,23);
            Start(Activity.Rest,2.2);
            Notify();
        }
        public void ToggleAge()
        {
            if(Pet.Days<=0)return;
            Data.GrownOn=Baby?0:DateTime.Today.AddDays(Pet.Days).Ticks;
            Data.CoatWait=0;
            SetPet(S.Pet); Express(Mood.Happy,1.3);
        }
        public void RestartTimer(){breakTime=S.BreakMinutes*60; Reminder=0;}
        public int TimerMinutes {get{return (int)Math.Ceiling(breakTime/60);}}
        public void Tap()
        {
            if(Time-firstTap>1.65){firstTap=Time;Taps=0;}
            ++Taps;
            if(Act==Activity.Sleep){ManualSleep=false;Start(Activity.Rest,2);}
            hold=1.45;
            if(Taps>=4)
            {
                if(Taps==4){Data.Bond=Math.Max(0,Data.Bond-1);Sound(Pet.Voice);}
                Express(Mood.Annoyed,2.1);
                hold=2.1;
            }
            else
            {
                if(Taps==1)
                {
                    if(Time-lastPet>5){Reward(2);lastPet=Time;}
                    Sound(Pet.Voice);
                }
                Express(Taps==1?Mood.Love:Taps==2?Mood.Music:Mood.Curious,1.55);
            }
            Notify();
        }
        public void MoveTo(Rectangle r,int x,int y,bool held)
        {
            if(!Dragging)
            {
                Stop(); Start(Activity.Held,0);
                Dragging=true; Facing=0;
            }
            SetWork(r); X=x; Y=y; ClampPosition();
            if(!held)
            {
                Dragging=false;
                Anchor(); Start(Activity.Rest,2);
                Express(Mood.Happy,1.2);
                Notify();
            }
        }
        public void Resize(int scale)
        {
            Stop(); S.Zoom=scale; SetWork(Work);
            ClampPosition(); Anchor(); Notify();
        }
        public void Stop()
        {
            Collect(false); Follow=ManualSleep=false;
            hold=BubbleTime=0; Taps=0; firstTap=-50;
            Start(Activity.Rest,2);
        }
        int Inward {get{return Right-X>X-Left?1:-1;}}
        void Start(Activity action,double seconds)
        {
            T=Stride=0; Act=action; Duration=seconds; StartX=X; StartY=Y;
            PropX=X; PropY=Y;PropHeight=0;
            triggered=landed=Moving=Feeding=Playing=false;
        }
        void Finish()
        {
            Start(Activity.Rest,Between(1.45,3.95));
            Facing=random.Next(4);
            if(!Follow&&!ManualSleep&&(S.Range==0||S.Range==1&&
               (Math.Abs(X-HomeX)>72*Z||Math.Abs(Y-HomeY)>34*Z)))returnHome=true;
        }
        public void Feed(bool byHand)
        {
            if(byHand)Stop();
            Start(Activity.Eat,byHand?3.1:2.75);
            foodGiven=byHand;
            Sign=X<Left+10*Z?1:X>Right-10*Z?-1:random.Next(2)==0?1:-1;
            Facing=Sign>0?1:3;
            PropX=X+Sign*(Pet.Small?7:Pet.Type==Family.Turtle?9:12)*Z;
        }
        public void Sleep()
        {
            bool wake=Act==Activity.Sleep;
            Stop(); Facing=0;
            if(!wake)
            {
                ManualSleep=true; Start(Activity.Sleep,Double.PositiveInfinity);
                Express(Mood.Sleepy,2.3);
            }
            else Express(Mood.Happy,1.35);
        }
        public void Track()
        {
            bool active=Follow; Stop(); Follow=!active;
            if(Follow)Start(Activity.Follow,Double.PositiveInfinity);
            else Anchor();
            Express(Follow?Mood.Alert:Mood.Love,1.2);
        }
        public void Play(bool ball)
        {
            Stop();
            Start(ball?Activity.Ball:Activity.Butterfly,ball?4.3:5.4);
            Sign=Inward; Facing=Sign==1?1:3;
            Playing=true;
            Express(Mood.Alert,.68);
        }
        public void Talent(bool spontaneous=false)
        {
            nextTrick=Time+Between(24,47);
            switch(Pet.Type)
            {
                case Family.Duck: Swim();break;
                case Family.Rabbit: case Family.Horse:
                    Stop(); Sign=Inward; WalkTo(X+Sign*92*Z,Y,true);break;
                case Family.Dog:case Family.Cat:case Family.Turtle:
                    Stop(); Facing=0;
                    Variation=spontaneous?random.Next(2):0;
                    Start(Activity.Specialty,Between(3.1,4.8));break;
                default:Play(false);break;
            }
        }
        public void Swim()
        {
            if(Pet.Type!=Family.Duck)return;
            Stop(); Sign=Inward; Facing=Sign>0?1:3;
            // The pond has a fixed position until the duck has jumped back on shore.
            Start(Activity.Pond,9.45);
            WaterTime=0;stroke=0;Splash=new Wave();
            Array.Clear(Ripples,0,Ripples.Length);
            nextSwim=Time+Between(42,83);
            double border=Math.Min(45*Z,Work.Width*.5);
            PropX=Limit(StartX+Sign*45*Z,Work.Left+border,Work.Right-border);
            PropY=Math.Min(StartY,Work.Bottom-Pond.MarginBottom*Z);
        }
        public bool Produce()
        {
            if(Pet.Regular<0){Play(false);return true;}
            if(Baby){Message("长大以后才有收获","Still too young!",2);return false;}
            if(Sheared>0){Message("羊毛还在长","The wool is still growing.",2);return false;}
            if(Data.Full<18){Message("先喂我吃点东西吧","Please feed me first!",2);return false;}
            Stop(); Start(Activity.Produce,2.7);
            Sign=Inward; Facing=Pet.Lays?(Sign>0?1:3):0;
            nextHarvest=Time+(Pet.Type==Family.Dino||Pet.Type==Family.Ostrich?210:
                Pet.Type==Family.Duck||Pet.Type==Family.Goat?145:Pet.Companion?240:94)+Between(1,22);
            return true;
        }
        void Lay()
        {
            bool rare=Pet.Deluxe>=0 && Data.Bond>=35 && random.Next(100)<(Pet.Type==Family.Rabbit?17:Data.Bond*0.64);
            Drop=rare?Pet.Deluxe:Pet.Regular;
            if(Pet.Type==Family.Dog&&!rare&&Data.Count>0&&random.Next(4)==0)Drop=22;
            DropAge=DropMotion=0; PropX=X+Sign*(Pet.Small?17:24)*Z; PropY=Y;
            if(Pet.Lays&&S.Range!=0)PropX=StartX;
            if(Pet.Type==Family.Sheep)Data.CoatWait=78;
            Data.Full=Math.Max(0,Data.Full-5);
            Express(Mood.Music,1.5); Sound(Pet.Voice);
        }
        public void Collect(bool show)
        {
            if(Drop<0)return;
            S.Items[Drop]=Math.Min(S.Items[Drop]+1,9999999);
            Data.Count++; Reward(1);
            if(show)
            {
                var item=Breed.Items[Drop];
                Message(item.Zh+"  +1",item.En+"  +1",1.65);
                Express(Mood.Love,1.3);
            }
            Drop=-1; Notify();
        }
        void WalkTo(double x,double y,bool run)
        {
            targetX=Limit(x,Left,Right);targetY=Limit(y,Top,Bottom);
            Start(Activity.Walk,12);
            Playing=run;
        }
        double Pace
        {
            get
            {
                if(Pet.Type==Family.Turtle)return 10;
                if(Pet.Type==Family.Horse)return 38;
                if(Pet.Type==Family.Rabbit)return 29;
                return Baby?17:22;
            }
        }
        bool Step(double dt,double x,double y,double speed,double stopAt)
        {
            x=Limit(x,Left,Right); y=Limit(y,Top,Bottom);
            double dx=x-X,dy=y-Y,dist=Math.Sqrt(dx*dx+dy*dy);
            Moving=dist>stopAt*Z+.1;
            if(!Moving)return true;
            Facing=Math.Abs(dx)>=Math.Abs(dy)?(dx>0?1:3):(dy>0?0:2);
            double d=Math.Min(dist-stopAt*Z,speed*dt*Z);
            X+=d*dx/dist;Y+=d*dy/dist;Stride+=d/Z;
            return dist-d<=stopAt*Z+.1;
        }
        void Decide()
        {
            if(Follow){Start(Activity.Follow,Double.PositiveInfinity);return;}
            if(returnHome)
            {
                returnHome=false;
                if(Math.Abs(X-HomeX)+Math.Abs(Y-HomeY)>1){WalkTo(HomeX,HomeY,false);return;}
            }
            if(Data.Full<30){Feed(false);Express(Mood.Sweat,1.35);return;}
            if(Data.Energy<17){Start(Activity.Sleep,22);Express(Mood.Sleepy,2.3);return;}
            if(Pet.Type==Family.Duck && S.Range!=0 && Time>=nextSwim){Swim();return;}
            if(Pet.Regular>=0 && !Baby && Time>=nextHarvest && Sheared<=0){Produce();return;}
            if(Time>=nextTrick && (Pet.Companion||Pet.Type==Family.Rabbit) && (S.Range!=0||Pet.Type!=Family.Horse&&Pet.Type!=Family.Rabbit))
            {Talent(true);return;}
            int roll=random.Next(100);
            if(roll<(Night?26:Weather==Sky.Thunder?16:6))
            {Start(Activity.Sleep,Between(7,14));Express(Mood.Sleepy,2.3);return;}
            if(roll<39||S.Range==0&&roll<68){Feed(false);return;}
            if(S.Range==0||roll<47)
            {
                Finish();
                if(random.Next(3)==0){Express(Data.Bond>60?Mood.Love:Mood.Happy,1.3);Sound(Pet.Voice);}
                return;
            }
            double radius=S.Range==1?72:10000;
            double dx=Between(22,82)*(random.Next(2)==0?1:-1);
            if(X+dx*Z<Math.Max(Left,HomeX-radius*Z)||X+dx*Z>Math.Min(Right,HomeX+radius*Z))dx=-dx;
            double destY=random.Next(4)==0?Y+Between(-24,24)*Z:Y;
            WalkTo(Limit(X+dx*Z,HomeX-radius*Z,HomeX+radius*Z),
                Limit(destY,HomeY-radius*Z*.45,HomeY+radius*Z*.45),false);
        }
        static double SwimDistance(double t)
        {
            if(t<Landing)return 19*Ease((t-.52)/.7);
            if(t<3.65)return 19+46*Ease((t-Landing)/2.43);
            if(t<4.94)return 65;
            if(t<6.55)return 65-27*Ease((t-4.94)/1.61);
            if(t<7.45)return 38;
            if(t<Takeoff)return 38-19*Ease((t-7.45)/.77);
            return 19*(1-Ease((t-Takeoff)/.63));
        }
        double SwimX(double t)
        {
            return Limit(StartX+(PropX-StartX)*SwimDistance(t)/45,Left,Right);
        }
        Wave WaveAt(double at)
        {
            // An effect belongs to the water at the exact contact point, even
            // when a tick crosses it or a tap pauses the duck afterwards.
            return new Wave{X=SwimX(at),Born=WaterTime-(T-at),Still=DiveAt(at)};
        }
        void SwimStep(double dt)
        {
            Facing=(T<4.94?Sign:-Sign)>0?1:3;
            X=SwimX(T);
            Y=StartY+(PropY-StartY)*Math.Min(1,SwimDistance(T)/19);
            Moving=!Diving; Stride+=dt*(Diving?0:20);
            if(T>=Landing&&!triggered){triggered=true;Splash=WaveAt(Landing);Sound("splash");}
            while(IsSwimming&&Landing+stroke*.5<=T)
            {
                double at=Landing+stroke*.5;
                if(!DiveAt(at)||!DiveAt(at-.5))Ripples[stroke%Ripples.Length]=WaveAt(at);
                stroke++;
            }
            if(T>=Takeoff&&!landed)
            {
                landed=true;Splash=WaveAt(Takeoff);Sound("splash");
                Data.Full=Math.Min(100,Data.Full+12);Reward(2);
            }
            if(T>=Duration){X=StartX;Y=StartY;Finish();Express(Mood.Happy,1.45);}
        }
        void Chase(double dt)
        {
            bool ball=Act==Activity.Ball;
            double u=Limit(T/Duration,0,1);
            double travel=ball?75*Ease(T/1.25)-48*Ease((T-2)/1.34):60*Ease(T/2.3)+12*Math.Sin(T*3);
            if(Pet.Type==Family.Turtle)travel*=.58;
            PropX=Limit(StartX+Sign*(10+travel)*Z,Left,Right);
            PropY=StartY;
            PropHeight=ball?Math.Max(0,24-9*T)*Math.Abs(Math.Sin(Math.Min(3,T*1.4)*Math.PI)):
                (16+Math.Sin(T*6)*4)*(1-Ease((u-.82)/.18));
            Step(dt,PropX,PropY,Pace*2.5,Pet.Small?8:13);
            if(T>=Duration)
            {
                Reward(4);Data.Energy=Math.Max(0,Data.Energy-4);
                Finish(); Express(Mood.Love,1.75);Sound(Pet.Voice);Notify();
            }
        }
        public void Tick(double dt,Point cursor)
        {
            // Integrate motion separately so switching speeds never jumps to another pose.
            // Click streaks, care, reminders, weather and pickup deadlines use elapsed time.
            double motion=dt*ActionRate;
            Time+=dt;
            BubbleTime=Math.Max(0,BubbleTime-motion);
            ToastTime=Math.Max(0,ToastTime-dt);
            if(Data.CoatWait>0)Data.CoatWait=Math.Max(0,Data.CoatWait-dt);
            Reminder=Math.Max(0,Reminder-dt);
            if(S.BreakMinutes>0 && (breakTime-=dt)<=0){RestartTimer(); Reminder=10;}
            if(Dragging){T+=motion;return;}
            if(Drop>=0)
            {
                DropAge+=dt;
                DropMotion+=motion;
                if(DropAge>=10){Collect(true);Finish();}
                return;
            }
            if(Act==Activity.Pond)WaterTime+=motion;
            if(hold>0){hold-=motion;return;}
            T+=motion;
            Data.Full=Math.Max(0,Data.Full-dt*.068);
            Data.Energy=Limit(Data.Energy+dt*(Act==Activity.Sleep?3.5:Moving?-.14:-.046),0,100);
            switch(Act)
            {
                case Activity.Rest: if(T>=Duration)Decide();break;
                case Activity.Walk:
                    if(Step(motion,targetX,targetY,Pace*(Playing?1.75:1),0)||T>=Duration)Finish();
                    break;
                case Activity.Follow:
                    Step(motion,cursor.X,cursor.Y+Z*6,Pace*2,Pet.Small?14:22);break;
                case Activity.Eat:
                    Feeding=T>.25&&T<Duration-.3;
                    if(T>=Duration)
                    {
                        Data.Full=Math.Min(100,Data.Full+(foodGiven?34:15));
                        if(foodGiven){Reward(3);Express(Mood.Love,1.65);Notify();}
                        Finish();
                    }
                    break;
                case Activity.Sleep:
                    if(T>=Duration)Finish();
                    else if(BubbleTime<=0&&T%4.5<motion)Express(Mood.Sleepy,2.3);
                    break;
                case Activity.Pond:SwimStep(motion);break;
                case Activity.Produce:
                    Feeding=!triggered&&T>.3&&!Pet.Lays&&Pet.Type!=Family.Sheep;
                    if(!triggered&&Pet.Lays&&S.Range!=0)
                        X=Limit(StartX+Sign*Ease((T-1.02)/.63)*(Pet.Small?17:24)*Z,Left,Right);
                    if(!triggered && T>=1.65){triggered=true;Feeding=false;Lay();}
                    else if(T>=Duration)Finish();
                    break;
                case Activity.Ball:case Activity.Butterfly:Chase(motion);break;
                case Activity.Specialty:
                    if(T>=Duration){Finish();Express(Mood.Music,1.65);Sound(Pet.Voice);Reward(2);}
                    break;
            }
        }
    }
}
