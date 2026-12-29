using System;
using System.Collections.Generic;

namespace StardewAnimal
{
    enum Family { Hen, Duck, Rabbit, Dino, Cow, Goat, Sheep, Pig, Ostrich, Cat, Dog, Turtle, Horse }
    enum Sky { Auto, Clear, Breeze, Rain, Snow, Thunder }
    enum Activity { Rest, Walk, Eat, Sleep, Specialty, Produce, Pond, Ball, Butterfly, Follow, Held }
    enum Mood { Blank=0, Curious=2, Annoyed=3, Alert=4, Love=5, Sleepy=6, Sweat=7, Thinking=8, Music=14, Happy=15 }

    // Store pairs until display time so a language switch also updates live messages.
    struct Phrase
    {
        public readonly string Zh,En;
        public Phrase(string zh,string en){Zh=zh;En=en;}
    }

    sealed class Breed
    {
        public readonly string Art, Voice;
        public readonly Phrase Name;
        public readonly Family Type;
        public readonly int Group, Regular, Deluxe, Days;
        public Breed(string art,string name,string english,Family type,int group,string voice,int regular=-1,int deluxe=-1,int days=0)
        {
            Art=art; Name=new Phrase(name,english); Type=type; Group=group; Voice=voice;
            Regular=regular; Deluxe=deluxe; Days=days;
        }
        public bool Small { get {return Group==0;} }
        public bool Barn { get {return Group==1;} }
        public bool Companion { get {return Group>=2;} }
        public bool Lays { get {return Type==Family.Hen||Type==Family.Duck||Type==Family.Dino||Type==Family.Ostrich;} }
        public string Sheet(bool baby,bool sheared)
        {
            if (baby && Days>0) return Type==Family.Duck ? "BabyWhite Chicken" : "Baby"+Art;
            if (sheared && Type==Family.Sheep) return "ShearedSheep";
            return Art;
        }
        public bool ChasesButterflies { get {return Type==Family.Hen||Type==Family.Dino||Barn;} }
        public Phrase Talent
        {
            get
            {
                switch(Type)
                {
                    case Family.Duck:return new Phrase("去游泳","Go Swimming");
                    case Family.Cat:return new Phrase("舔爪子","Lick Paws");
                    case Family.Dog:return new Phrase("摇尾巴","Wag Tail");
                    case Family.Turtle:return new Phrase("缩进壳","Hide in Shell");
                    case Family.Horse:return new Phrase("小跑","Trot");
                    case Family.Rabbit:return new Phrase("蹦蹦跳","Hop");
                    default:return new Phrase("追蝴蝶","Chase Butterflies");
                }
            }
        }
        public Phrase Harvest
        {
            get
            {
                switch(Type)
                {
                    case Family.Goat:case Family.Cow:return new Phrase("挤奶","Milk");
                    case Family.Sheep:return new Phrase("剪羊毛","Shear");
                    case Family.Rabbit:return new Phrase("梳毛","Brush");
                    case Family.Pig:return new Phrase("找松露","Find Truffles");
                    case Family.Cat:case Family.Dog:case Family.Turtle:return new Phrase("找礼物","Find a Gift");
                    case Family.Horse:return new Phrase("追蝴蝶","Chase Butterflies");
                    default:return new Phrase("下蛋","Lay an Egg");
                }
            }
        }
        public static readonly Phrase[] Groups={
            new Phrase("鸡舍","Coop"),new Phrase("畜棚","Barn"),
            new Phrase("猫咪","Cats"),new Phrase("小狗","Dogs"),
            new Phrase("其他","Other")
        };
        public static readonly Phrase[] Weather={
            new Phrase("自动","Auto"),new Phrase("晴天","Sunny"),
            new Phrase("微风","Wind"),new Phrase("下雨","Rain"),
            new Phrase("飘雪","Snow"),new Phrase("雷雨","Storm")
        };
        // Indices match the ten-column item section of land.png.
        public static readonly Phrase[] Items={
            new Phrase("白鸡蛋","Egg"),new Phrase("大白鸡蛋","Large Egg"),
            new Phrase("褐鸡蛋","Egg"),new Phrase("大褐鸡蛋","Large Egg"),
            new Phrase("虚空蛋","Void Egg"),new Phrase("金蛋","Golden Egg"),
            new Phrase("鸭蛋","Duck Egg"),new Phrase("鸭毛","Duck Feather"),
            new Phrase("羊毛","Wool"),new Phrase("兔子的脚","Rabbit's Foot"),
            new Phrase("恐龙蛋","Dinosaur Egg"),new Phrase("牛奶","Milk"),
            new Phrase("大瓶牛奶","Large Milk"),new Phrase("羊奶","Goat Milk"),
            new Phrase("大瓶羊奶","L. Goat Milk"),new Phrase("松露","Truffle"),
            new Phrase("鸵鸟蛋","Ostrich Egg"),new Phrase("蛤","Clam"),
            new Phrase("奶酪","Cheese"),new Phrase("虾","Shrimp"),
            new Phrase("硬木","Hardwood"),new Phrase("骨头碎片","Bone Fragment"),
            new Phrase("石头","Stone"),new Phrase("鹦鹉螺","Nautilus Shell"),
            new Phrase("珊瑚","Coral")
        };
        public static readonly Breed[] All={
            new Breed("White Chicken","白鸡","White Chicken",Family.Hen,0,"cluck",0,1,3),
            new Breed("Brown Chicken","褐鸡","Brown Chicken",Family.Hen,0,"cluck",2,3,3),
            new Breed("Blue Chicken","蓝鸡","Blue Chicken",Family.Hen,0,"cluck",0,1,3),
            new Breed("Void Chicken","虚空鸡","Void Chicken",Family.Hen,0,"cluck",4,-1,3),
            new Breed("Golden Chicken","金鸡","Golden Chicken",Family.Hen,0,"cluck",5,-1,3),
            new Breed("Duck","鸭子","Duck",Family.Duck,0,"duck",6,7,5),
            new Breed("Rabbit","兔子","Rabbit",Family.Rabbit,0,"rabbit",8,9,6),
            new Breed("Dinosaur","恐龙","Dinosaur",Family.Dino,0,null,10),
            new Breed("White Cow","白奶牛","White Cow",Family.Cow,1,"cow",11,12,5),
            new Breed("Brown Cow","褐奶牛","Brown Cow",Family.Cow,1,"cow",11,12,5),
            new Breed("Goat","山羊","Goat",Family.Goat,1,"goat",13,14,5),
            new Breed("Sheep","绵羊","Sheep",Family.Sheep,1,"sheep",8,-1,4),
            new Breed("Pig","猪","Pig",Family.Pig,1,"pig",15,-1,10),
            new Breed("Ostrich","鸵鸟","Ostrich",Family.Ostrich,1,"ostrich",16,-1,7),
            new Breed("cat","橘猫","Orange Cat",Family.Cat,2,"cat",19,18),
            new Breed("cat1","灰猫","Gray Cat",Family.Cat,2,"cat",19,18),
            new Breed("cat2","黄猫","Yellow Cat",Family.Cat,2,"cat",19,18),
            new Breed("cat3","白猫","White Cat",Family.Cat,2,"cat",19,18),
            new Breed("cat4","黑猫","Black Cat",Family.Cat,2,"cat",19,18),
            new Breed("dog","黄狗","Yellow Dog",Family.Dog,3,"dog",21,20),
            new Breed("dog1","牧羊犬","Shepherd",Family.Dog,3,"dog",21,20),
            new Breed("dog2","垂耳犬","Floppy-Eared Dog",Family.Dog,3,"dog",21,20),
            new Breed("dog3","灰狗","Gray Dog",Family.Dog,3,"dog",21,20),
            new Breed("dog4","棕狗","Brown Dog",Family.Dog,3,"dog",21,20),
            new Breed("turtle","绿龟","Green Turtle",Family.Turtle,4,"turtle",17,24),
            new Breed("turtle1","紫龟","Iridium Turtle",Family.Turtle,4,"turtle",17,23),
            new Breed("horse","马","Horse",Family.Horse,4,null)
        };
    }
}
