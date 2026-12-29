using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace StardewAnimal
{
    sealed class Target
    {
        public readonly string Id;
        public readonly Rectangle Bounds;
        public Target(string id,Rectangle bounds){Id=id;Bounds=bounds;}
        public Point Center {get{return new Point(Bounds.Left+Bounds.Width/2,Bounds.Top+Bounds.Height/2);}}
    }

    sealed class Board : IDisposable
    {
        public const int W=432,H=476,NoticeHeight=248;
        static readonly Phrase[] noticeLines={
            new Phrase("StardewAnimal 为非官方同人作品，","StardewAnimal is an unofficial fan project"),
            new Phrase("本软件原创代码版权归开发者所有，","whose developer owns the copyright to its"),
            new Phrase("《星露谷物语》（Stardew Valley）","original code, while ConcernedApe and the"),
            new Phrase("及其相关游戏素材的版权归 ","respective rights holders own the copyright"),
            new Phrase("ConcernedApe 及相应权利人所有。","to Stardew Valley and its game assets.")
        };
        public int Page,Group,Sheet;
        public bool Through,SaveFailed;
        public StartupState Startup;
        public string Hover="",Key="";
        public readonly List<Target> Buttons=new List<Target>();
        readonly Life p;
        readonly Art art;
        readonly PrivateFontCollection fonts=new PrivateFontCollection();
        readonly Dictionary<int,Font> sizes=new Dictionary<int,Font>();
        readonly FontFamily family;
        readonly IntPtr data;
        const int Ink=0x572d20, Rust=0x854725, Gold=0xffcd74, Green=0x31572d;
        Graphics g;
        static readonly Phrase[] tabs={
            new Phrase("互动","Actions"),new Phrase("伙伴","Pets"),new Phrase("天气","Weather"),
            new Phrase("篮子","Basket"),new Phrase("设置","Options")
        };
        static readonly Phrase[] ranges={new Phrase("原地","Stay put"),new Phrase("附近","Nearby"),new Phrase("全屏","Full screen")};
        static readonly int[] minutes={0,25,45};
        static readonly int[] sizesList={3,4,5,6,7};
        public Board(Art atlas,Life life)
        {
            art=atlas;p=life;
            Group=p.Pet.Group;
            using(var stream=Art.Resource("ValleyText.ttf"))
            using(var mem=new MemoryStream())
            {
                stream.CopyTo(mem);
                byte[] bytes=mem.ToArray();
                data=Marshal.AllocCoTaskMem(bytes.Length);
                Marshal.Copy(bytes,0,data,bytes.Length);
                fonts.AddMemoryFont(data,bytes.Length);
            }
            family=fonts.Families[0];
        }
        public void Dispose()
        {
            foreach(var f in sizes.Values)f.Dispose();
            family.Dispose();fonts.Dispose();Marshal.FreeCoTaskMem(data);
        }
        void Fill(int rgb,int x,int y,int w,int h,int alpha=255){Art.Block(g,rgb,x,y,w,h,alpha);}
        Font FontAt(int size,bool system)
        {
            int k=system?-size:size;
            Font font;
            if(!sizes.TryGetValue(k,out font))
                sizes[k]=font=system?new Font("Microsoft YaHei UI",size-2,FontStyle.Bold,GraphicsUnit.Pixel)
                    :new Font(family,size,FontStyle.Regular,GraphicsUnit.Pixel);
            return font;
        }
        void Text(string str,int x,int y,int w,int h,int size,int rgb=Ink,bool left=false,bool system=false)
        {
            system=system || str.IndexOfAny(new[]{'龟','崽','鸵','憩'})>=0;
            using(var b=new SolidBrush(Art.ColorOf(rgb)))
            using(var f=new StringFormat(StringFormat.GenericTypographic))
            {
                f.Alignment=left?StringAlignment.Near:StringAlignment.Center;
                f.LineAlignment=StringAlignment.Center; f.FormatFlags=StringFormatFlags.NoWrap;
                f.Trimming=StringTrimming.EllipsisCharacter;
                var font=FontAt(size,system);
                while(size>12&&g.MeasureString(str,font,PointF.Empty,f).Width>w-2)
                    font=FontAt(--size,system);
                g.DrawString(str,font,b,new RectangleF(x,y+(system?0:-1),w,h+1),f);
            }
        }
        // Preserve full in-game names on small inventory and roster cards.
        void CardName(string name,int x,int y,int width)
        {
            int split=-1;
            using(var format=new StringFormat(StringFormat.GenericTypographic))
            {
                var font=FontAt(15,false);
                if(g.MeasureString(name,font,PointF.Empty,format).Width>width-2)
                {
                    float best=float.MaxValue;
                    for(int i=1;i<name.Length-1;i++)if(name[i]==' ')
                    {
                        float longest=Math.Max(g.MeasureString(name.Substring(0,i),font,PointF.Empty,format).Width,
                                               g.MeasureString(name.Substring(i+1),font,PointF.Empty,format).Width);
                        if(longest<best){best=longest;split=i;}
                    }
                }
            }
            if(split<0){Text(name,x,y,width,30,15);return;}
            Text(name.Substring(0,split),x,y,width,15,14);
            Text(name.Substring(split+1),x,y+15,width,15,14);
        }
        // Two-pixel steps keep the corners aligned to the native art.
        void Slab(int x,int y,int w,int h,int c,int step=2)
        {
            Fill(c,x+step,y,w-step*2,h);
            Fill(c,x,y+step,step,h-2*step); Fill(c,x+w-step,y+step,step,h-2*step);
        }
        void Wood(int x,int y,int w,int h,int face)
        {
            Slab(x,y,w,h,0x522819,4);
            Slab(x+2,y+2,w-4,h-4,0xb4622b,3);
            Slab(x+4,y+4,w-8,h-10,0xffbf5e);
            Slab(x+6,y+6,w-12,h-14,0x8c4020);
            Fill(face,x+8,y+8,w-16,h-18);
            Fill(0xffedbb,x+8,y+8,w-16,2);
            Fill(0x6d321b,x+3,y+3,3,3); Fill(0x6d321b,x+w-6,y+3,3,3);
            Fill(0x6d321b,x+3,y+h-7,3,3); Fill(0x6d321b,x+w-6,y+h-7,3,3);
        }
        bool Hot(string id,int x,int y,int w,int h)
        {
            Buttons.Add(new Target(id,new Rectangle(x,y,w,h)));
            return Hover==id||Key==id;
        }
        void Button(string id,string text,int x,int y,int w,int h,bool selected=false,int size=17)
        {
            bool hot=Hot(id,x,y,w,h);
            int edge=selected?0x40562a:hot?0x7e301a:0x965121;
            int inside=selected?hot?0xa6d95c:0x91bf50:hot?0xffe796:0xffdb96;
            Slab(x,y,w,h,edge,4);
            Slab(x+2,y+2,w-4,h-5,selected?0x629036:0xdf9246);
            Slab(x+3,y+3,w-6,h-9,inside);
            Fill(selected?0xd6f28d:0xffefbd,x+5,y+2,w-10,2);
            if(hot)
            {
                Fill(0xfffbcb,x+6,y+4,w-12,2);
                Fill(0xfffbcb,x+3,y+5,2,h-13);
                if(!selected)Fill(0xf2a346,x+6,y+h-8,w-12,2);
            }
            if(text.Length>0)Text(text,x+1,y,w-2,h-3,size,selected?0x233d20:Ink);
        }
        void Landscape()
        {
            var clip=g.Save();
            g.SetClip(new Rectangle(10,10,412,123));
            int blue=art.Get("land").GetPixel(1,56).ToArgb();
            Fill(blue,10,10,412,123);
            art.Tile(g,82,56,58,20,218,10,2);
            art.Tile(g,0,56,81,24,30,8,2);
            art.Tile(g,0,0,224,56,10,53,2);
            // Distant haze, fence and a strip of flowers in the foreground.
            Fill(0xcdfff8,10,52,412,50,54);
            for(int i=0;i<13;i++)art.Tile(g,192,80,16,16,10+32*i,104,2);
            art.Tile(g,128,112,48,32,170,69,2);
            art.Tile(g,128,112,48,32,72,69,2);
            art.Tile(g,208,149,48,90,332,-48,2);
            art.Tile(g,176,112,16,16,349,98,2);
            art.Tile(g,192,112,16,16,229,101,2);
            int x=296;
            Fill(0x283d24,x-24,111,48,6,133);Fill(0x283d24,x-18,117,36,2,119);
            art.Sprite(g,p.Pet,p.Sheet,p.Pet.Small?12:4,!p.Pet.Small,x,116,p.Pet.Small?4:3);
            if(p.Weather==Sky.Rain||p.Weather==Sky.Thunder||p.Weather==Sky.Snow)
            {
                Fill(0x263755,10,10,412,123,p.Weather==Sky.Thunder?94:50);
                for(int i=0;i<74;i++)
                {
                    int dx=10+(i*97)%412,dy=11+(i*17)%122;
                    if(p.Weather==Sky.Snow)Fill(0xf3ffff,dx,dy,3,3);
                    else{Fill(0xc1ebff,dx,dy,2,5,190);Fill(0xc1ebff,dx-2,dy+4,2,3,190);}
                }
            }
            else art.Tile(g,64,128,16,16,215,50,2);
            g.Restore(clip);
            Fill(0x783a1f,8,133,W-16,3);Fill(0xe9a448,8,136,W-16,3);
            Wood(22,22,185,99,0xffdf98);
            bool rename=Hot("rename",32,31,165,34);
            if(rename)Fill(0xffefbb,32,32,165,32);
            Text(p.Name,40,32,131,33,25,Ink,true,p.Data.Nick.Length>0);
            // Pencil
            for(int j=0;j<7;j++)
            {
                Fill(0x813f20,173+j*2,54-j*2,6,4);
                Fill(j<2?0xffedbe:j>5?0xf27a4a:0xeb9d24,175+j*2,54-j*2,3,2);
            }
            Text(p.Age+" · "+p.Status,39,61,155,24,16,Rust,true);
            for(int i=0;i<5;i++)
            {
                int u=39+i*28;
                DrawHeart(u,86,2,p.Data.Bond-i*20);
            }
            bool close=Hot("close",381,14,36,36);
            art.Tile(g,224,0,11,11,close?382:388,close?15:21,close?3:2);
        }
        void DrawHeart(int x,int y,int z,int fullness)
        {
            string[] shape={".xx...xx.","x##x.x##x","x#######x","x#######x",".x#####x.","..x###x..","...x#x...","....x...."};
            for(int v=0;v<8;v++)for(int u=0;u<9;u++)
            {
                char b=shape[v][u];if(b=='.')continue;
                bool live=fullness>0&&u*20<fullness*9;
                int c=b=='x'?0x793b24:live?v==1&&u==2?0xffceb0:v<4?0xf7524d:0xd92c36:0xe2aa62;
                Fill(c,x+u*z,y+v*z,z,z);
            }
        }
        void Bar(int x,int y,string name,double value,int color)
        {
            int offset=p.English?68:45,width=143-offset;
            Text(name,x,y,offset-5,28,p.English?16:17,Rust);
            Slab(x+offset,y+7,width,14,0x874722);
            Fill(0xdd9d52,x+offset+2,y+9,width-4,10);
            int w=(int)Math.Round(value*(width-4)/100);
            Fill(color,x+offset+2,y+9,w,10);Fill(0xfffdc5,x+offset+2,y+9,w,3,120);
            Text(((int)Math.Round(value)).ToString(),x+143,y,43,28,16);
        }
        void LargeButton(string id,string label,int index)
        {
            int x=21+(index%3)*132,y=226+index/3*94;
            Button(id,"",x,y,126,86,(id=="follow"&&p.Follow)||(id=="nap"&&p.Act==Activity.Sleep));
            int cx=x+63,cy=y+28-(Hover==id?2:0);
            Text(label,x+4,y+49,118,28,19);
            switch(id)
            {
                case "feed":art.Item(g,p.Pet.Type==Family.Cat?19:p.Pet.Type==Family.Dog?21:p.Pet.Companion?26:25,cx,cy,40);break;
                case "play":Art.Ball(g,cx,cy,4);break;
                case "follow":art.Tile(g,224,16,16,16,cx-16,cy-16,2);break;
                case "nap":art.Emotion(g,Mood.Sleepy,2,cx,cy+19,38);break;
                case "product":
                    if(p.Pet.Regular<0){art.Tile(g,16,128,16,16,cx-19,cy-19,3);break;}
                    art.Item(g,p.Drop>=0?p.Drop:p.Pet.Regular,cx,cy,46);break;
                case "trick":
                    if(p.Pet.Type==Family.Duck)art.Tile(g,128,96,16,16,cx-24,cy-24,3);
                    else if(p.Pet.ChasesButterflies)art.Tile(g,0,128,16,16,cx-22,cy-21,3);
                    else art.Emotion(g,Mood.Music,1,cx,cy+19,38);
                    break;
            }
        }
        void Actions()
        {
            Bar(24,189,p.Local("饱食","Fullness"),p.Data.Full,0x88b539);
            Bar(222,189,p.Local("活力","Energy"),p.Data.Energy,0x4ab3c3);
            LargeButton("feed",p.Local("喂食","Feed"),0);
            LargeButton("play",p.Local("抛球","Throw Ball"),1);
            LargeButton("follow",p.Follow?p.Local("停止跟随","Stop Following"):p.Local("跟随鼠标","Follow Cursor"),2);
            LargeButton("nap",p.Act==Activity.Sleep?p.Local("叫醒","Wake Up"):p.Local("睡觉","Sleep"),3);
            LargeButton("product",p.Drop>=0?p.Local("捡起来","Pick Up"):p.Baby?p.Local("快快长大","Grow Up"):p.Local(p.Pet.Harvest),4);
            LargeButton("trick",p.Local(p.Pet.Talent),5);
        }
        void Pets()
        {
            for(int j=0;j<5;j++)Button("group"+j,p.Local(Breed.Groups[j]),21+79*j,189,74,32,j==Group,16);
            int index=0;
            for(int i=0;i<Breed.All.Length;i++)
            {
                Breed a=Breed.All[i];
                if(a.Group!=Group)continue;
                int x=21+(index%4)*99,y=227+(index/4)*77;
                Button("animal"+i,"",x,y,93,72,i==p.S.Pet);
                int scale=a.Small?2:a.Type==Family.Ostrich||a.Type==Family.Horse?1:2;
                int pic=a.Small||a.Barn?0:4;
                var clip=g.Save();
                g.SetClip(new Rectangle(x+3,y+3,87,41));
                int side=p.English?36:42;
                if(a.Small)art.Sprite(g,a,a.Art,pic,false,x+46,y+side-1,scale);
                else art.Blit(g,a.Art,pic%4*32,pic/4*32,32,32,x+46-side/2,y+2,side,side);
                g.Restore(clip);
                if(p.English)CardName(a.Name.En,x+3,y+36,87);
                else Text(a.Name.Zh,x+3,y+42,87,23,16);
                ++index;
            }
            string details=p.Age+p.Local(""," ")+p.Local(p.Pet.Name)+p.Local("  ·  亲密 "," · Friendship ")+p.Data.Bond;
            Text(details,24,381,246,34,16,Rust,true);
            if(p.Pet.Days>0)Button("age",p.Baby?p.Local("变为成年","Set to Adult"):p.Local("变为幼年","Set to Baby"),276,382,135,33,false,16);
        }
        void Skies()
        {
            Text(p.Local("现在是","Now · ")+p.Local(Breed.Weather[(int)p.Weather]),24,189,155,30,18,Ink,true);
            Text(p.Local("自动模式每三小时换一次","Auto updates every 3 hours"),181,190,230,28,16,Rust);
            for(int i=0;i<6;i++)
            {
                int x=21+(i%3)*132,y=226+(i/3)*94;
                Button("sky"+i,"",x,y,126,86,i==p.S.Weather);
                Text(p.Local(Breed.Weather[i]),x+3,y+49,120,28,19);
                int cx=x+63,cy=y+28;
                if(i==0)art.Tile(g,240,16,16,16,cx-16,cy-16,2);
                else if(i==3)
                {
                    Slab(cx-33,cy-7,66,16,0x3f6b97,4);
                    Slab(cx-20,cy-17,32,21,0x3f6b97,4);
                    Slab(cx-30,cy-6,60,12,0xa4d4ee,3);
                    Slab(cx-17,cy-14,26,19,0xd9f0f4,4);
                    for(int j=-2;j<=2;j++)
                    {
                        Fill(0x3e87ba,cx+12*j,cy+10,3,4);
                        Fill(0x3e87ba,cx+12*j-2,cy+14,3,3);
                    }
                }
                else art.Tile(g,228,80+(i==1?0:i==2?3:i==4?4:2)*12,26,12,cx-39,cy-18,3);
            }
        }
        void Basket()
        {
            int[] order=Enumerable.Range(0,Breed.Items.Length).OrderByDescending(i=>p.S.Items[i]>0).ToArray();
            int count=p.S.Items.Sum();
            Text(p.Local("收获 "+count+" 件",count+(count==1?" item collected":" items collected")),24,189,250,32,18,Ink,true);
            Button("prev","<",282,189,38,32);
            Text((Sheet+1)+" / 3",319,188,56,32,16);
            Button("next",">",374,189,37,32);
            for(int j=0;j<10;j++)
            {
                int pos=Sheet*10+j;
                if(pos>=order.Length)break;
                int id=order[pos],n=p.S.Items[id],x=21+j%5*79,y=228+j/5*93;
                Slab(x,y,74,86,0xba7237);
                Slab(x+2,y+2,70,82,n>0?0xffedbb:0xedbb78);
                art.Item(g,id,x+37,y+(p.English?19:22),p.English?32:36);
                if(n==0)Fill(0xedbb78,x+3,y+3,68,p.English?32:39,140);
                if(p.English)CardName(Breed.Items[id].En,x+2,y+35,70);
                else Text(Breed.Items[id].Zh,x+1,y+41,72,21,15);
                Text(n>0?"x "+n:p.Local("未收集","Missing"),x+1,y+(p.English?63:60),72,21,14,n>0?Green:Rust);
            }
        }
        void Options()
        {
            // Show both language names in their own script in either locale.
            const int first=185,step=29,h=27;
            int y=first;
            Text(p.Local("语言","Language"),23,y,85,h,17,Ink,true);
            Button("lang-zh","简体中文",110,y,148,h,!p.English,16);
            Button("lang-en","English",263,y,148,h,p.English,16);
            y+=step;
            Text(p.Local("大小","Size"),23,y,85,h,17,Ink,true);
            for(int i=0;i<sizesList.Length;i++)
                Button("zoom"+sizesList[i],sizesList[i]+"x",110+i*61,y,56,h,p.Z==sizesList[i],16);
            y+=step;
            Text(p.Local("动作速度","Speed"),23,y,85,h,17,Ink,true);
            for(int i=0;i<Settings.Speeds.Length;i++)
            {
                int speed=Settings.Speeds[i];
                Button("speed"+speed,speed+"%",110+102*i,y,97,h,p.S.SpeedPercent==speed,16);
            }
            y+=step;
            Text(p.Local("散步范围","Roaming"),23,y,85,h,17,Ink,true);
            for(int i=0;i<3;i++)Button("range"+i,p.Local(ranges[i]),110+102*i,y,97,h,p.S.Range==i,16);
            y+=step;
            Text(p.Local("休息提醒","Breaks"),23,y,85,h,17,Ink,true);
            for(int i=0;i<3;i++)Button("timer"+minutes[i],i==0?p.Local("关闭","Off"):minutes[i]+p.Local(" 分钟"," min"),
                110+102*i,y,97,h,p.S.BreakMinutes==minutes[i],16);
            Fill(0xc78741,23,330,386,2);Fill(0xffedb3,23,332,386,1);
            Toggle("top",p.Local("置顶显示","Always on top"),p.S.Top,21,334);
            Toggle("sound",p.Local("动物声音","Animal sounds"),p.S.Sound,219,334);
            Toggle("through",p.Local("鼠标穿透","Click-through"),Through,21,363);
            Toggle("auto",p.Local("全屏隐藏","Hide in full screen"),p.S.AutoHide,219,363);
            Toggle("startup",p.Local("开机自启动","Start with Windows"),Startup==StartupState.On,21,392,390);
            string scope=Startup==StartupState.OtherCopy?p.Local("指向其他副本","Another copy"):p.Local("仅当前用户","Current user only");
            Text(scope,211,392,136,24,14,Rust);
        }
        void Toggle(string id,string text,bool on,int x,int y,int width=192)
        {
            Button(id,"",x,y,width,27);
            Text(text,x+10,y,Math.Min(width-69,176),24,16,Ink,true);
            int track=x+width-56;
            if(id=="startup"&&(Startup==StartupState.Conflict||Startup==StartupState.Unavailable))
            {
                Text(p.Local("不可用","N/A"),track-4,y,52,24,15,Rust);
                return;
            }
            Slab(track,y+4,44,17,on?0x4c7128:0xaa6a38);
            Slab(track+2,y+6,40,13,on?0x9bc450:0xd69654);
            Slab(track+(on?24:3),y+6,17,13,0xfff1c5);
        }
        string Foot()
        {
            if(SaveFailed)return p.Local("目录不可写，无法保存","Can't save in this folder.");
            if(Page==4&&(Hover.StartsWith("speed")||Key.StartsWith("speed")))
                return p.Local("移动和动画一起变速","Affects movement and animation");
            if(Page==4&&(Hover.StartsWith("lang-")||Key.StartsWith("lang-")))
                return p.Local("切换语言后立即生效","Language changes instantly");
            if(p.ToastTime>0)return p.Toast;
            if(Page==4&&(Hover=="startup"||Key=="startup"))
            {
                if(Startup==StartupState.Conflict)return p.Local("存在同名快捷方式，已保留","Shortcut name already in use");
                if(Startup==StartupState.Unavailable)return p.Local("无法读取启动项","Can't read startup shortcut");
                if(Startup==StartupState.OtherCopy)return p.Local("开启后改用当前程序启动","Use this copy at sign-in");
                return p.Local("登录 Windows 时自动打开","Launch when you sign in");
            }
            if(Hover=="rename")return p.Local("点名字可以改名","Click the name to rename");
            if(Page==1)return p.Local("点头像就能换伙伴","Choose an animal to switch pets");
            if(Page==2)return p.Local("离线模拟天气","Weather is simulated offline");
            if(Page==3)return p.Local("十秒后自动拾取","Auto-pickup after 10 seconds");
            if(Page==4)return p.S.BreakMinutes==0?p.Local("托盘可恢复鼠标操作","Click the tray icon to interact"):
                p.Local("下次提醒约 "+p.TimerMinutes+" 分钟后","Next break in "+p.TimerMinutes+" min");
            if(p.Drop>=0)return p.Local("点地上的"+Breed.Items[p.Drop].Zh+"收进篮子","Click to collect "+Breed.Items[p.Drop].En);
            return p.Local("轻点摸头，拖动搬家","Click to pet, drag to move");
        }
        public string NoticeTitle {get{return p.Local("版权声明","Copyright Notice");}}
        public string NoticeText {get{return String.Join(p.English?" ":"",noticeLines.Select(line=>p.Local(line)));}}
        void DrawNotice()
        {
            var hen=Breed.All[0];
            art.Sprite(g,hen,hen.Art,4,false,68,50,2);
            art.Sprite(g,hen,hen.Art,4,true,W-68,50,2);
            Text(NoticeTitle,93,14,W-186,42,24);
            Fill(0xc88242,23,59,W-46,2);Fill(0xfff2bc,23,61,W-46,2);
            for(int i=0;i<noticeLines.Length;i++)
                Text(p.Local(noticeLines[i]),21,71+23*i,W-42,23,p.English?17:18,Ink,false,!p.English);
            Button("close",p.Local("知道了","OK"),(W-132)/2,196,132,35,true,18);
        }
        public void Draw(Graphics graphics,bool notice=false)
        {
            g=graphics;Buttons.Clear(); Art.Pixels(g);g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            int height=notice?NoticeHeight:H;
            Fill(0x542a1c,0,0,W,height);Wood(0,0,W,height,0xffdf9a);
            if(notice){DrawNotice();return;}
            Landscape();
            for(int i=0;i<tabs.Length;i++)Button("tab"+i,p.Local(tabs[i]),21+i*79,145,74,37,Page==i,p.English?16:18);
            switch(Page)
            {
                case 0:Actions();break;
                case 1:Pets();break;
                case 2:Skies();break;
                case 3:Basket();break;
                case 4:Options();break;
            }
            Fill(0xc88242,18,422,396,2);Fill(0xfff2bc,18,424,396,2);
            Text(Foot(),23,429,238,32,15,Rust,true);
            Button("hide",p.Local("隐藏","Hide"),268,431,68,30,false,15);
            Button("quit",p.Local("退出","Exit"),343,431,68,30,false,15);
            if(Key!="")
            {
                Target found=Buttons.Find(t=>t.Id==Key);
                if(found!=null)
                {
                    var r=found.Bounds;
                    using(var pen=new Pen(Art.ColorOf(0x155644),2)){pen.DashStyle=DashStyle.Dot;g.DrawRectangle(pen,r.X+4,r.Y+4,r.Width-8,r.Height-8);}
                }
            }
        }
        public string At(Point pt)
        {
            Target hit=Buttons.Find(t=>t.Bounds.Contains(pt));
            return hit==null?"":hit.Id;
        }
        public void Navigate(int dx,int dy,bool tab)
        {
            if(Buttons.Count==0)return;
            Hover="";
            int i=Buttons.FindIndex(t=>t.Id==Key);
            if(i<0){Key="tab"+Page;return;}
            if(tab){Key=Buttons[(i+dx+Buttons.Count)%Buttons.Count].Id;return;}
            Point from=Buttons[i].Center;
            double min=double.MaxValue;
            foreach(Target t in Buttons)
            {
                int x=t.Center.X-from.X,y=t.Center.Y-from.Y;
                int along=x*dx+y*dy,off=Math.Abs(x*dy-y*dx);
                if(along<5)continue;
                // A full-width row can be reached from either column above it.
                if(dy!=0)off=Math.Max(0,off-t.Bounds.Width/2);
                // A wide language button should navigate to its neighbor before
                // a narrow button that happens to be closer in the next row.
                double score=along+off*2+(dy==0&&off!=0?H:0);
                if(score<min){min=score;Key=t.Id;}
            }
        }
        public bool Hit(string id)
        {
            // true dismisses the panel and returns the action to the pet.
            if(id.StartsWith("tab")){Page=int.Parse(id.Substring(3));if(Page==1)Group=p.Pet.Group;}
            else if(id.StartsWith("group"))Group=int.Parse(id.Substring(5));
            else if(id.StartsWith("animal"))p.SetPet(int.Parse(id.Substring(6)));
            else if(id.StartsWith("zoom"))p.Resize(int.Parse(id.Substring(4)));
            else if(id.StartsWith("speed"))p.S.SpeedPercent=int.Parse(id.Substring(5));
            else if(id.StartsWith("range")){p.Stop();p.S.Range=int.Parse(id.Substring(5));p.Anchor();}
            else if(id.StartsWith("timer")){p.S.BreakMinutes=int.Parse(id.Substring(5));p.RestartTimer();}
            else if(id.StartsWith("sky"))p.WeatherTo(int.Parse(id.Substring(3)));
            else switch(id)
            {
                case "lang-zh":p.S.Language="zh";break;
                case "lang-en":p.S.Language="en";break;
                case "prev":Sheet=(Sheet+2)%3;break;
                case "next":Sheet=(Sheet+1)%3;break;
                case "top":p.S.Top=!p.S.Top;break;
                case "through":Through=!Through;break;
                case "sound":p.S.Sound=!p.S.Sound;break;
                case "auto":p.S.AutoHide=!p.S.AutoHide;break;
                case "age":p.ToggleAge();break;
                case "feed":p.Feed(true);return true;
                case "play":p.Play(true);return true;
                case "follow":p.Track();return true;
                case "nap":p.Sleep();return true;
                case "product":
                    if(p.Drop>=0)p.Collect(true);
                    else if(p.Baby)p.ToggleAge();
                    else if(!p.Produce())return false;
                    return true;
                case "trick":p.Talent();return true;
                case "close":return true;
            }
            return false;
        }
    }
}
