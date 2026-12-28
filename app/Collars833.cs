using System;
using System.Windows.Media;

namespace LaoWuCat
{
    internal static partial class Art
    {
        // n70 through n129. Coordinates use the same 100-unit tile as the older collars.
        internal static class CollarDrop833
        {
            // Pivot on the fabric or cord under the jaw. Pendant lengths vary independently.
            static readonly byte[] seam = {
                26, 27, 30, 27, 28, 29, 26, 26, 24, 30,
                27, 23, 26, 24, 27, 28, 26, 24, 26, 25,
                27, 23, 30, 27, 24, 25, 28, 35, 26, 24,
                26, 25, 30, 25, 30, 25, 25, 29, 25, 26,
                26, 28, 26, 25, 25, 28, 28, 26, 24, 25,
                24, 25, 27, 26, 24, 29, 25, 24, 27, 24,
            };
            internal static double Drop(int i) { return (50 - seam[i]) * .01; }

            // Body, trim and highlight of each set. The catalog owns the corresponding names.
            static readonly string[,] dyes = {
                { "#F9B733", "#AF5025", "#FFF0BC" }, // 0 蜂巢小披肩
                { "#F3B15E", "#AD5131", "#FFE1BE" }, // 1 竹编蒸笼扣
                { "#FA5368", "#228168", "#D3F5DD" }, // 2 冰瓜三角巾
                { "#FFC836", "#479658", "#FFF0AE" }, // 3 柚皮糖领巾
                { "#5BE2BB", "#603B36", "#C9F6E6" }, // 4 冰蓝奶油结
                { "#FD6783", "#A73747", "#FFD9E6" }, // 5 草莓夹心结
                { "#FFB039", "#DE4D36", "#FFE6CA" }, // 6 旋纹鱼板扣
                { "#CB794B", "#653847", "#F9DDC5" }, // 7 咖啡豆领夹
                { "#F95299", "#5C9F43", "#FCD7EB" }, // 8 果粒流苏领
                { "#FC92C8", "#9264D2", "#FFDBF1" }, // 9 彩糖华尔兹
                { "#F65450", "#338B57", "#D7F2DC" }, // 10 豆苗披巾
                { "#FFD245", "#448652", "#FEF0BB" }, // 11 雏菊蝴蝶结
                { "#C68C4F", "#84402D", "#F4DEC5" }, // 12 橡木叶结
                { "#8CC961", "#334640", "#DBEDCD" }, // 13 熊猫竹围脖
                { "#FFBA23", "#B66724", "#FFECBA" }, // 14 银杏叶围领
                { "#65CB85", "#196E65", "#D5F8DD" }, // 15 露珠苔藓结
                { "#F67E3B", "#893D37", "#FFE2C8" }, // 16 狐狸尾巾
                { "#F99C6F", "#637DAD", "#FCE0D4" }, // 17 卷壳水滴坠
                { "#CC8C4D", "#557043", "#E7EBC9" }, // 18 鹿铃护颈
                { "#F05645", "#35556E", "#FCE3DB" }, // 19 仙鹤羽披
                { "#60BEE9", "#2D609B", "#D7F0FF" }, // 20 蓝白漂流巾
                { "#F3634E", "#3975A3", "#D7EBFF" }, // 21 海浪船锚扣
                { "#FF8950", "#B13448", "#FFE4D6" }, // 22 螃蟹绳结
                { "#B77D5E", "#337C92", "#DBF3F2" }, // 23 贝壳抱枕结
                { "#AF89ED", "#347CCD", "#E8DEFF" }, // 24 水母触须领
                { "#57C0EB", "#233D65", "#D4F1FE" }, // 25 极地围脖
                { "#FF806E", "#388FAB", "#FFE1DA" }, // 26 珊瑚花领
                { "#4584DC", "#273784", "#DCE6FF" }, // 27 鲸尾领结
                { "#E79ADA", "#7667B9", "#F5E2FF" }, // 28 虹贝珠链
                { "#AF62DD", "#443D9A", "#EAD5FF" }, // 29 触手小披风
                { "#44B89A", "#29605F", "#CDEFE7" }, // 30 信封红蜡扣
                { "#FF9F59", "#A4474D", "#FFE8CE" }, // 31 时针圆领
                { "#669AE6", "#50468F", "#DBE9FF" }, // 32 纸页小领结
                { "#FF88A1", "#4364A0", "#FFE0E7" }, // 33 胶片围巾
                { "#835CEE", "#31346D", "#E4DAFF" }, // 34 十字按键结
                { "#ED595E", "#344976", "#FFDDDC" }, // 35 本垒勋章
                { "#D08A44", "#7A344D", "#FADBC5" }, // 36 琴弦领花
                { "#37B7AA", "#344866", "#D9F1EC" }, // 37 怀表乘车牌
                { "#35D9DA", "#8240A1", "#DAF3FF" }, // 38 极速轮胎领
                { "#F65571", "#753A91", "#FFDFE5" }, // 39 天鹅绒幕结
                { "#56C9C0", "#B64856", "#D6F2EA" }, // 40 纸鸢彩带结
                { "#79B843", "#377344", "#DDF2CD" }, // 41 红绳粽子坠
                { "#F4AC2B", "#75813B", "#FFEFC5" }, // 42 桂花玉锁
                { "#EA6657", "#723D45", "#FFE3D9" }, // 43 格子羊绒巾
                { "#F1483F", "#AE282E", "#FFE3C5" }, // 44 灯穗如意结
                { "#56BCAB", "#2D737B", "#D7F3EF" }, // 45 茶叶双鱼坠
                { "#8CAEB0", "#2E4359", "#DBE6E4" }, // 46 墨玉书卷绳
                { "#EB6648", "#30699C", "#F8E7CF" }, // 47 鱼鳞绸领
                { "#F8C553", "#6963BD", "#F6E5C9" }, // 48 月牙玉兔坠
                { "#E2B343", "#1D887C", "#FFF0C1" }, // 49 瑞兽金鳞甲
                { "#FF855E", "#447DC1", "#FFE4CF" }, // 50 缆绳小围领
                { "#F05D6D", "#2766BF", "#DCE4FF" }, // 51 双极磁力扣
                { "#8397E8", "#384984", "#DDE6FF" }, // 52 太阳能领片
                { "#EC644F", "#53749D", "#DAF0FF" }, // 53 云朵邮票结
                { "#56BFEF", "#3A418A", "#D9E5FF" }, // 54 火箭推进领
                { "#FF6935", "#97264F", "#FFDBBA" }, // 55 熔岩护心石
                { "#8FE3FF", "#3E76CA", "#D9F6FF" }, // 56 霜花披肩
                { "#AC78FF", "#5335B5", "#EBDAFF" }, // 57 雷电能量扣
                { "#44E2D9", "#354E83", "#C8F7F4" }, // 58 电路芯片领
                { "#AE87FF", "#51369D", "#EAE2FF" }, // 59 时空宝石环
            };

            internal static void Paint(DrawingContext d, int i)
            {
                if (i < 0 || i >= seam.Length) throw new ArgumentOutOfRangeException("i");
                new Tile(d, i).Draw(i);
            }

            // Art.Decoration freezes the result after the first paint.
            sealed class Tile
            {
                const string Edge = "#432D3A", Ivory = "#FFF8DE", Gold = "#FFCB48",
                    CoralRed = "#F24955", Navy = "#28385E", Pink = "#FF94AD";
                readonly DrawingContext d;
                readonly string body, trim, pale;
                internal Tile(DrawingContext dc, int i)
                {
                    d = dc;
                    body = dyes[i,0]; trim = dyes[i,1]; pale = dyes[i,2];
                }

                internal void Draw(int i)
                {
                    switch (i)
                    {
                        case 0: Honeycomb(); break;
                        case 1: Steamer(); break;
                        case 2: Melon(); break;
                        case 3: Pomelo(); break;
                        case 4: MintCream(); break;
                        case 5: Shortcake(); break;
                        case 6: Naruto(); break;
                        case 7: Coffee(); break;
                        case 8: Pitaya(); break;
                        case 9: Candy(); break;
                        case 10: Sprout(); break;
                        case 11: Daisy(); break;
                        case 12: Oak(); break;
                        case 13: Bamboo(); break;
                        case 14: Ginkgo(); break;
                        case 15: Dewdrop(); break;
                        case 16: Fox(); break;
                        case 17: Snail(); break;
                        case 18: Deer(); break;
                        case 19: Crane(); break;
                        case 20: Sailor(); break;
                        case 21: Anchor(); break;
                        case 22: Crab(); break;
                        case 23: Shell(); break;
                        case 24: Jellyfish(); break;
                        case 25: Penguin(); break;
                        case 26: Coral(); break;
                        case 27: Fluke(); break;
                        case 28: Pearl(); break;
                        case 29: Kraken(); break;
                        case 30: Letter(); break;
                        case 31: Clock(); break;
                        case 32: Book(); break;
                        case 33: Photo(); break;
                        case 34: Buttons(); break;
                        case 35: Baseball(); break;
                        case 36: Violin(); break;
                        case 37: Ticket(); break;
                        case 38: Tire(); break;
                        case 39: Curtain(); break;
                        case 40: Kite(); break;
                        case 41: Rice(); break;
                        case 42: JadeLock(); break;
                        case 43: Tartan(); break;
                        case 44: Lantern(); break;
                        case 45: Koi(); break;
                        case 46: Scroll(); break;
                        case 47: Carp(); break;
                        case 48: Rabbit(); break;
                        case 49: Qilin(); break;
                        case 50: Balloon(); break;
                        case 51: Magnet(); break;
                        case 52: Solar(); break;
                        case 53: Stamp(); break;
                        case 54: Rocket(); break;
                        case 55: Lava(); break;
                        case 56: Frost(); break;
                        case 57: Bolt(); break;
                        case 58: Chip(); break;
                        case 59: Portal(); break;
                    }
                }

                void Fill(string path, string color) { Shape(d, path, color); }
                void Line(string path, string color = Edge, double width = 3.1) { Shape(d, path, null, color, width); }
                void Cut(string path, string color, double width = 3.5) { Shape(d, path, color, Edge, width); }
                void Silk(string path, string light, string dark, double angle = 90, double width = 3.5)
                {
                    d.DrawGeometry(Fade(light, dark, angle), Pen(Edge, width), G(path));
                }
                void Bead(double x, double y, double radius, string color, double edge = 2.8)
                {
                    Dot(d, x, y, radius, radius, color, Edge, edge);
                    Dot(d, x - radius*.3, y - radius*.35, radius*.31, radius*.23, White);
                }
                void Disc(double x, double y, double r, string color, double edge = 3.4)
                {
                    Dot(d, x, y, r, r, color, Edge, edge);
                }
                void Star(double x, double y, double r, string color = White)
                {
                    Place(d, x, y, r);
                    Fill("M0 -1 Q.15 -.16 .9 0 Q.15 .16 0 1 Q-.15 .16 -.9 0 Q-.15 -.16 0 -1Z", color);
                    d.Pop();
                }
                void Both(Action paint)
                {
                    paint();
                    d.PushTransform(new ScaleTransform(-1, 1, 50, 50));
                    paint();
                    d.Pop();
                }
                void Wheel(int count, double x, double y, Action paint)
                {
                    for (int n = 0; n < count; n++)
                    {
                        d.PushTransform(new RotateTransform(n*360.0/count, x, y));
                        paint();
                        d.Pop();
                    }
                }
                void Rope(string path, string color, double width = 7)
                {
                    Line(path, Edge, width+5.8);
                    Line(path, color, width);
                }
                void Cord(string color, string glint)
                {
                    Rope("M12 17 Q50 49 88 17", color, 8);
                    Line("M13 15 Q50 46 87 15", glint, 2.5);
                }
                void Band(string color, string glint)
                {
                    Silk("M10 15 Q50 30 90 15 L94 35 Q50 57 6 35Z", glint, color);
                    Line("M12 30 Q50 48 88 30", color, 3.6);
                }
                void Gem(double x, double y, double r, string color, string glint)
                {
                    Place(d, x, y, r/10);
                    Cut("M0 -11 L9 -3 7 6 0 11 -7 6 -9 -3Z", color, 2.5);
                    Fill("M-8 -3 L0 -9 3 -3 0 5Z", glint);
                    Fill("M0 5 L3 -3 8 -3 6 5 0 9Z", "#440F245C");
                    Star(-3, -4, 3.5);
                    d.Pop();
                }
                void Blossom(double x, double y, double r, string petals, string center)
                {
                    Place(d, x, y, r/15);
                    Wheel(5, 0, 0, delegate { Dot(d, 0, -8, 5.9, 7, petals, Edge, 1.7); });
                    Bead(0, 0, 6, center, 1.8);
                    d.Pop();
                }

                // Breakfast and sweets.
                void Honeycomb()
                {
                    Silk("M16 19 Q50 37 84 19 L94 58 Q89 68 78 65 Q71 78 59 72 Q50 83 41 72 Q29 78 22 65 Q11 68 6 58Z", pale, body);
                    Both(delegate {
                        Line("M13 54 Q20 62 27 56 Q32 66 40 62", Ivory, 4);
                        Cut("M26 66 C22 72 15 80 26 83 C37 80 30 72 26 66Z", body, 3);
                    });
                    Band(trim, body);
                    for (int n = 0; n < 3; n++)
                    {
                        Place(d, 50 + (n-1)*13, n==1 ? 63 : 41, 1);
                        Cut("M0 -15 L13 -7 V7 L0 15 -13 7 V-7Z", Gold, 3);
                        Fill("M0 -10 L8 -5 V5 L0 10 -8 5 V-5Z", "#E57F1D");
                        Line("M-5 -3 L0 -6 4 -4", Ivory, 3);
                        d.Pop();
                    }
                }

                void Steamer()
                {
                    Both(delegate {
                        Cut("M9 14 Q32 19 47 38 L37 55 6 35Z", trim);
                        Line("M14 24 L27 31 M13 32 L23 37", body, 4);
                    });
                    Silk("M17 46 H83 V70 Q80 84 50 84 Q20 84 17 70Z", pale, "#DD813B");
                    Line("M18 60 Q50 74 82 60 M33 66 V78 M66 67 V78", trim, 3.5);
                    Dot(d, 50, 46, 34, 14, body, Edge, 3.5);
                    Dot(d, 50, 46, 27, 9, trim);
                    Silk("M28 43 Q28 34 41 28 L46 22 53 24 58 22 63 31 Q76 42 67 48 Q49 57 31 48Z", White, pale);
                    Line("M40 39 Q41 32 47 29 M55 29 Q61 35 60 40", "#CF9568", 3);
                    Line("M27 54 Q50 62 73 54", Ivory, 3.5);
                }

                void Melon()
                {
                    Cut("M7 22 Q50 38 93 22 C83 47 66 78 50 90 C34 78 17 47 7 22Z", trim);
                    Fill("M14 29 Q50 42 86 29 Q70 62 50 83 Q30 62 14 29Z", pale);
                    Silk("M10 22 Q50 35 90 22 Q74 57 50 77 Q26 57 10 22Z", "#FF96A2", body, 90, 2.9);
                    Both(delegate {
                        Fill("M30 37 Q39 39 36 46 Q29 49 30 37Z", Edge);
                        Line("M21 31 L26 33", "#FFD5C8", 3.2);
                    });
                    Fill("M50 48 Q59 60 50 61 Q41 60 50 48Z", Edge);
                    Cut("M68 17 L84 12 89 27 74 33Z", "#91EEFA", 2.8);
                    Line("M74 21 L80 19", White, 4);
                }

                void Pomelo()
                {
                    Silk("M45 42 Q71 30 92 69 L77 68 79 84 Q47 76 45 42Z", body, "#F08C31");
                    Line("M57 52 Q71 59 74 73", pale, 4);
                    Silk("M10 15 Q41 31 86 15 Q100 27 87 46 Q52 74 12 55 Q1 45 10 15Z", pale, body);
                    Line("M11 33 Q34 47 65 35", "#EE8D34", 5);
                    Line("M13 23 Q31 31 46 30", White, 3.5);
                    Cut("M44 44 Q48 19 79 20 Q70 43 44 44Z", trim);
                    Line("M52 39 L68 26", "#ADDF72", 3);
                    Cut("M18 53 L63 35 C84 78 39 105 18 53Z", trim);
                    Cut("M21 53 L61 37 C76 68 40 92 21 53Z", "#FFFBD0", 2.4);
                    Fill("M27 54 L58 42 Q67 61 51 68 Q38 73 27 54Z", "#FFA03E");
                    Line("M42 48 L39 67 M43 47 L59 59", Ivory, 3.3);
                }

                void MintCream()
                {
                    Both(delegate {
                        Cut("M44 41 Q15 57 23 85 L35 74 44 82 51 48Z", "#3CBBBF");
                        Silk("M45 35 C32 14 7 7 8 27 C1 48 13 69 28 63 L46 51Z", "#B6F8FF", body);
                        Cut("M9 31 Q12 10 30 22 L44 35 Q27 29 24 41 Q14 49 9 31Z", White, 2.8);
                        Line("M16 51 Q25 49 34 43", "#168B8B", 3.6);
                        Dot(d, 19, 27, 3.2, 3.4, trim);
                        Dot(d, 31, 33, 2.4, 2.5, trim);
                    });
                    Silk("M33 43 Q33 32 44 29 Q52 26 50 16 Q63 22 61 32 Q74 48 60 57 Q51 63 39 56Z", White, pale);
                    Line("M38 40 Q52 41 59 33 M42 51 Q55 51 62 44", "#44B9BD", 3.4);
                    Star(49, 33, 6);
                }

                void Shortcake()
                {
                    Both(delegate {
                        Silk("M45 41 L23 79 36 76 42 86 51 53Z", body, trim);
                        Cut("M47 34 Q17 9 9 23 L7 63 Q8 73 21 70 L47 55Z", body);
                        Cut("M46 39 L9 29 8 52 43 49Z", Ivory, 2.9);
                        Line("M14 40 L38 44", trim, 5);
                        Line("M17 61 L32 56", pale, 3.3);
                    });
                    Silk("M30 43 Q32 25 50 32 Q69 25 70 43 Q66 61 50 70 Q34 61 30 43Z", "#FF7A89", "#DE2543");
                    Cut("M49 36 Q36 40 32 31 L43 29 41 21 50 26 60 21 58 29 69 31 Q62 40 49 36Z", "#67BC62", 2.9);
                    Line("M41 44 L42 47 M57 43 L56 46 M50 55 V58", Ivory, 3.4);
                }

                void Naruto()
                {
                    Both(delegate {
                        Silk("M13 16 L54 31 45 53 7 36Z", body, trim);
                        Line("M14 25 L32 33", Ivory, 4);
                    });
                    Silk("M50 24 Q57 18 62 28 Q73 25 74 37 Q86 39 81 50 Q90 57 80 64 Q82 74 71 75 Q68 87 59 82 Q50 94 42 83 Q32 87 29 77 Q17 77 19 66 Q8 61 18 52 Q12 42 25 39 Q24 27 36 29 Q41 18 50 24Z", White, pale);
                    Line("M32 68 C15 42 47 25 64 40 C85 58 58 84 43 69 C28 54 50 42 56 53 Q60 62 49 60", "#FC6D93", 6.9);
                    Line("M33 40 Q42 33 50 34", White, 4);
                }

                void Coffee()
                {
                    Band(trim, body);
                    Silk("M34 38 L64 37 72 72 51 90 28 72Z", body, trim);
                    Line("M35 72 L62 55 M45 79 L64 67", pale, 4);
                    Both(delegate {
                        Cut("M9 16 L51 36 32 55 8 40Z", Ivory, 3.1);
                        Line("M15 31 L33 40", body, 3);
                    });
                    d.PushTransform(new RotateTransform(31,50,44));
                    Dot(d, 50, 44, 18, 23, trim, Edge, 3.5);
                    Line("M51 24 C36 35 66 49 49 64", "#FFBF75", 4.6);
                    Line("M39 37 Q35 44 39 51", "#E98D5C", 3);
                    d.Pop();
                }

                void Pitaya()
                {
                    Both(delegate {
                        Rope("M17 28 Q13 49 19 61 M34 39 V70", trim, 4);
                        Bead(19, 62, 7.1, body);
                        Bead(34, 73, 7.6, pale);
                        Line("M18 40 V43 M33 53 V58", Gold, 4.5);
                    });
                    Rope("M13 19 Q50 45 87 19", body, 10);
                    Silk("M44 35 L39 22 51 27 64 18 62 37 L77 35 69 50 67 70 Q53 90 36 72 L25 57 32 56 24 40Z", body, "#D52B62");
                    Cut("M49 35 L37 22 47 23 49 14 55 23 65 19 58 35Z", trim, 2.8);
                    Dot(d, 50, 55, 16, 19, White, Edge, 2.8);
                    Line("M50 44 V46 M42 53 V55 M56 55 V57 M48 63 V65", Edge, 3.7);
                }

                void Candy()
                {
                    Both(delegate {
                        Rope("M37 56 Q24 61 19 73 L34 80 H50 V62", trim, 3);
                        Bead(19, 74, 6.5, "#61E1D8");
                        Bead(34, 80, 5, Gold);
                        Cut("M36 35 L10 18 13 32 6 42 14 51 11 63 37 52Z", "#92EBEF");
                        Line("M17 34 L31 42 M18 48 L28 45", trim, 3.4);
                        Box(d, 23, 31, 10, 25, 4, Gold, Edge, 2.9);
                    });
                    Disc(50, 44, 24, body);
                    Wheel(6, 50, 44, delegate {
                        Fill("M50 44 Q40 33 48 22 Q55 22 59 24 Q45 32 50 44Z", Ivory);
                    });
                    Bead(50, 44, 6, trim, 2.3);
                    Line("M38 33 Q44 26 51 27", White, 3.8);
                    Gem(50, 80, 9, trim, pale);
                }

                // Woodland and garden.
                void Sprout()
                {
                    Silk("M12 17 Q48 36 88 17 L93 61 Q78 69 63 67 L50 84 37 67 Q24 71 7 61Z", "#8CDD7D", trim);
                    Both(delegate {
                        Cut("M50 38 Q29 46 8 25 L13 14 Q35 16 50 38Z", pale, 3);
                        Line("M18 48 Q33 42 48 67 M18 55 L28 50 26 42", "#ADDC70", 3.8);
                        Line("M19 26 L36 32", trim, 3);
                    });
                    Disc(50, 45, 13, Edge, 3);
                    Disc(50, 58, 17, body);
                    Line("M50 43 V73", Edge, 3);
                    Both(delegate { Dot(d, 42, 54, 3.5, 3.5, Edge); Dot(d, 44, 65, 2.5, 2.5, Edge); });
                    Dot(d, 43, 46, 3, 2.2, White);
                }

                void Daisy()
                {
                    Both(delegate {
                        Cut("M45 42 Q25 52 18 79 L30 75 41 87 50 57Z", trim);
                        Line("M38 58 L31 69", "#A7DC75", 3.3);
                        Silk("M48 39 Q28 11 11 16 Q1 37 12 64 Q28 67 48 50Z", pale, body);
                        Line("M14 29 Q28 30 42 43 L18 51", "#C37F29", 3.6);
                    });
                    Wheel(8, 50, 45, delegate { Dot(d, 50, 27, 7.2, 12, White, Edge, 2.8); });
                    Bead(50, 45, 12, body, 3.2);
                    Dot(d, 55, 48, 2, 2, "#CB7026");
                }

                void Oak()
                {
                    Rope("M28 21 Q50 31 72 21", trim, 6);
                    Both(delegate {
                        Silk("M46 35 Q32 19 23 23 Q16 9 9 17 Q5 23 11 31 Q1 39 17 45 Q16 58 35 51 L48 48Z", "#FFCF58", body);
                        Line("M16 25 L43 44 M27 36 L27 29 M34 40 L23 41", trim, 3);
                        Cut("M49 42 Q22 39 9 67 Q14 66 20 64 Q19 70 19 79 Q40 75 49 42Z", "#689743");
                        Line("M22 64 L39 49", "#D6E982", 3);
                    });
                    Line("M50 37 Q50 25 60 21", Edge, 6);
                    Silk("M33 49 L68 49 Q72 79 50 87 Q28 79 33 49Z", "#FBC473", trim);
                    Silk("M29 51 Q31 30 50 30 Q69 30 71 51 Q50 62 29 51Z", body, trim);
                    Line("M38 42 L45 49 51 42 58 49 63 43", pale, 3.4);
                    Line("M40 62 L43 71", pale, 4);
                }

                void Bamboo()
                {
                    Line("M59 65 L69 84 M66 62 L80 80 M72 60 L88 75", trim, 4.5);
                    Silk("M45 50 L63 36 87 71 62 80Z", pale, body);
                    Silk("M12 16 Q50 31 88 16 Q98 31 89 60 Q54 74 11 60 Q2 31 12 16Z", "#CEE99C", body);
                    Both(delegate {
                        Line("M11 31 L31 35 M10 46 L29 50", "#467853", 4);
                        Line("M19 24 L15 54", Ivory, 3.2);
                        Disc(33, 31, 9, trim);
                    });
                    Dot(d, 50, 49, 25, 22, Ivory, Edge, 3.5);
                    Both(delegate {
                        d.PushTransform(new RotateTransform(30, 39, 48));
                        Dot(d, 39, 48, 7.5, 9, trim);
                        Dot(d, 40, 46, 2, 2, White);
                        d.Pop();
                    });
                    Line("M47 57 H53 L50 59Z", trim, 3.2);
                }

                void Ginkgo()
                {
                    Cord(trim, body);
                    Both(delegate {
                        Silk("M49 38 Q24 14 11 30 Q3 35 12 45 Q4 62 21 63 L22 51 Q30 65 38 55Z", "#FEEDA2", body);
                        Line("M40 39 Q22 35 15 40 M39 41 Q30 46 31 53", trim, 2.8);
                    });
                    Silk("M50 26 Q37 50 17 62 Q14 77 30 77 Q38 94 46 81 L50 68 53 82 Q67 94 72 78 Q91 75 82 61 Q61 47 50 26Z", pale, body);
                    Both(delegate {
                        Line("M50 38 Q41 62 30 68 M49 45 Q43 72 39 78", "#D37A16", 3);
                    });
                    Bead(50, 34, 8.4, CoralRed);
                }

                void Dewdrop()
                {
                    Both(delegate {
                        Silk("M52 40 Q40 20 28 24 Q18 13 10 26 Q4 33 11 43 Q4 58 16 61 Q22 76 35 62 Q52 64 52 40Z", "#A6EB79", body);
                        Line("M43 47 C22 58 11 34 25 31 Q36 29 32 41 Q27 45 25 39", trim, 4);
                        Dot(d, 17, 52, 3, 3, pale);
                        Dot(d, 23, 58, 2, 2, pale);
                    });
                    Silk("M50 22 C46 38 24 54 31 70 Q50 99 69 70 C76 54 54 38 50 22Z", "#D0FFFF", "#399BD7");
                    Fill("M34 64 Q48 72 67 60 Q68 77 50 80 Q35 76 34 64Z", "#52DFDC");
                    Line("M40 60 L46 49", White, 5.5);
                    Star(56, 69, 7);
                }

                void Fox()
                {
                    Silk("M46 46 Q79 31 93 64 L80 60 Q85 72 82 79 Q60 75 46 46Z", pale, body);
                    Silk("M10 14 Q46 37 89 14 L93 40 Q56 64 8 47Z", "#FFA85F", body);
                    Line("M16 25 Q35 42 64 31", pale, 4);
                    Silk("M77 27 Q76 55 53 62 L60 68 Q44 86 13 81 Q13 54 34 44 L33 52 Q64 46 77 27Z", body, "#DD5432");
                    Cut("M13 81 Q14 62 30 49 L30 60 40 55 36 68 47 67 Q37 82 13 81Z", Ivory, 2.8);
                    Both(delegate { Cut("M35 38 L35 17 48 28Z", body, 3); });
                    Cut("M33 34 Q49 19 67 34 L64 48 50 58 36 48Z", body);
                    Fill("M35 40 Q44 39 50 49 Q56 39 65 40 L62 48 50 55 38 48Z", Ivory);
                    Dot(d, 42, 37, 2.4, 3, Edge);
                    Dot(d, 58, 37, 2.4, 3, Edge);
                    Dot(d, 50, 51, 4, 3, trim);
                }

                void Snail()
                {
                    Cord(trim, pale);
                    Both(delegate {
                        Bead(18, 22, 6, "#BBEDFF");
                        Bead(30, 29, 5, Gold);
                    });
                    Silk("M50 57 Q25 88 50 92 Q75 88 50 57Z", "#E3FFFF", "#42BDED");
                    Line("M45 77 L46 74", White, 4);
                    Silk("M31 61 Q18 39 32 25 Q55 9 71 32 Q85 61 56 69 Q42 73 31 61Z", pale, body);
                    Line("M36 62 C21 47 39 27 54 32 C75 38 65 61 51 57 Q40 53 46 44 Q52 39 55 46", "#B55855", 5);
                    Star(66, 32, 7);
                }

                void Deer()
                {
                    Silk("M10 16 Q50 34 90 16 L94 42 Q50 68 6 42Z", "#9FBC69", trim);
                    Both(delegate {
                        Rope("M39 47 Q18 37 24 13 M24 28 L13 23 M31 40 Q40 34 37 23", body, 5.5);
                        Dot(d, 14, 40, 3, 3, Ivory);
                        Dot(d, 22, 45, 2.6, 2.6, Ivory);
                    });
                    Disc(50, 36, 10, Gold);
                    Disc(50, 36, 4.2, trim, 2.4);
                    Disc(50, 80, 8.4, "#F37232");
                    Silk("M22 72 L30 61 Q29 42 50 40 Q71 42 70 61 L78 72 Q50 85 22 72Z", "#FFF4A4", "#F4A321");
                    Line("M35 62 Q50 67 65 62", "#D27225", 4);
                    Line("M41 56 L44 51", White, 4.3);
                    Blossom(68, 44, 12, CoralRed, Gold);
                }

                void Crane()
                {
                    Both(delegate {
                        Silk("M49 35 L14 16 7 55 15 52 12 67 24 62 21 74 38 66Z", trim, Navy);
                        Silk("M50 30 Q25 24 11 13 Q5 36 14 45 L17 36 Q21 53 32 55 L34 48 47 63Z", White, "#D4E6EF");
                        Line("M13 22 Q22 36 34 39 M23 24 L38 33", "#82A9BF", 3.3);
                    });
                    Disc(50, 47, 23, body);
                    Line("M35 53 Q32 37 48 31", "#FFAD6D", 4);
                    Cut("M32 82 C63 66 55 57 50 51 C38 39 51 19 65 30 L68 36 Q55 33 58 44 C74 66 62 84 32 82Z", White);
                    Fill("M49 36 Q54 24 64 31 L65 34 Q57 31 49 36Z", body);
                    Cut("M67 34 L87 43 66 41Z", Gold, 2.7);
                    Dot(d, 61, 36, 2.3, 2.1, Edge);
                    Star(26, 53, 6, Gold); Star(74, 57, 5, Gold);
                }

                // Harbour, polar sea and the deep ocean.
                void Sailor()
                {
                    Silk("M10 15 L50 29 90 15 94 46 50 79 6 46Z", body, trim);
                    Line("M14 24 L14 41 50 67 86 41 86 24", White, 4.5);
                    Cut("M50 50 L42 88 30 80 35 59Z M50 50 L58 88 70 80 65 59Z", CoralRed, 3.1);
                    Cut("M29 48 L50 23 70 48Z", Ivory, 3);
                    Line("M50 26 V48", trim, 3.1);
                    Cut("M17 39 L50 51 83 39 66 62 34 62Z", White);
                    Fill("M50 53 L77 44 65 60 50 60Z", "#9DDCF7");
                    Line("M41 57 H58", body, 3);
                }

                void Anchor()
                {
                    Band(body, Ivory);
                    Both(delegate {
                        Line("M16 22 L13 34 M27 25 L24 38", trim, 5);
                        Fill("M16 26 L23 28 22 31 15 29Z", White);
                    });
                    Disc(50, 31, 13, Gold);
                    Disc(50, 31, 6, Navy, 2.6);
                    Silk("M45 42 H55 V76 Q68 73 73 64 L65 62 83 50 86 72 80 69 Q72 81 50 90 Q28 81 20 69 L14 72 17 50 35 62 27 64 Q32 73 45 76Z", "#61CDF2", trim);
                    Box(d, 29, 43, 42, 10, 4, Gold, Edge, 3.2);
                    Line("M49 59 V69 M57 80 Q67 76 70 73", Ivory, 3.2);
                }

                void Crab()
                {
                    Cord("#E29A58", pale);
                    Both(delegate {
                        Rope("M36 62 L19 47 M37 64 L23 68 18 75 M40 70 L31 77 28 84", body, 4.2);
                        Silk("M27 47 Q12 56 7 41 Q4 30 14 25 L19 34 24 23 Q37 32 27 47Z", body, trim);
                        Line("M12 38 L15 43", Ivory, 3);
                    });
                    Silk("M21 60 Q20 37 50 39 Q80 37 79 60 Q78 77 50 77 Q22 77 21 60Z", body, "#EE4941");
                    Both(delegate {
                        Disc(38, 40, 8, White, 3);
                        Dot(d, 39, 40, 3, 4, Edge);
                        Dot(d, 33, 58, 4.4, 2.9, "#FFA38D");
                    });
                    Line("M44 57 Q50 64 56 57", Edge, 3.2);
                    Line("M39 70 Q50 73 61 70", pale, 3);
                }

                void Shell()
                {
                    Both(delegate {
                        Silk("M48 37 Q22 5 8 29 Q15 45 7 62 Q13 77 42 62Z", "#7FE5DE", trim);
                        Line("M14 32 L33 39 M14 56 L29 53", pale, 3.6);
                        Bead(19, 65, 5.4, body, 2.6);
                    });
                    Silk("M50 76 L24 55 Q13 38 27 32 Q29 20 41 24 Q50 11 59 24 Q71 20 73 32 Q87 38 76 55Z", Ivory, "#EEAC80");
                    Both(delegate {
                        Line("M44 61 Q34 45 28 40 M48 62 L40 30", body, 3);
                    });
                    Dot(d, 50, 73, 17, 8, body, Edge, 3.1);
                    Bead(50, 65, 11, pale, 3.1);
                    Star(55, 61, 5);
                }

                void Jellyfish()
                {
                    Cord(trim, "#91EEFF");
                    Both(delegate {
                        Rope("M29 44 C8 60 38 61 18 78", body, 5.4);
                        Rope("M43 44 C52 60 22 73 41 87", "#73E8EB", 6.1);
                        Bead(16, 25, 6, pale);
                    });
                    Silk("M18 49 Q19 16 50 16 Q81 16 82 49 Q76 61 66 53 Q57 63 50 53 Q42 63 34 53 Q22 61 18 49Z", "#FBDDFE", body);
                    Fill("M23 44 Q49 31 77 44 Q78 51 73 52 Q67 47 60 52 Q55 53 50 49 Q42 54 36 50 Q23 54 23 44Z", "#7EBFE7");
                    Line("M30 33 Q35 25 44 24", White, 4.2);
                    Dot(d, 42, 43, 3, 3.6, Edge);
                    Dot(d, 58, 43, 3, 3.6, Edge);
                    Dot(d, 32, 47, 4, 2.1, Pink);
                    Dot(d, 68, 47, 4, 2.1, Pink);
                    Star(66, 31, 6);
                }

                void Penguin()
                {
                    Line("M58 68 L62 85 M65 66 L71 84 M73 63 L81 79 M79 58 L89 73", trim, 4);
                    Silk("M45 45 L69 33 90 68 59 80Z", body, trim);
                    Line("M59 70 L82 60", White, 4);
                    Silk("M10 19 Q50 30 90 19 Q97 24 92 39 Q97 55 86 60 Q50 73 14 60 Q3 55 8 39 Q3 24 10 19Z", White, body);
                    Line("M11 38 Q50 51 89 38", trim, 3.8);
                    Both(delegate {
                        Dot(d, 17, 49, 4, 3.8, White);
                        Dot(d, 24, 55, 2.5, 2.5, White);
                    });
                    Dot(d, 50, 44, 24, 26, trim, Edge, 3.2);
                    Cut("M50 39 Q40 23 34 45 Q28 64 50 66 Q72 64 66 45 Q60 23 50 39Z", White, 2.5);
                    Dot(d, 42, 45, 2.8, 3.4, Edge);
                    Dot(d, 58, 45, 2.8, 3.4, Edge);
                    Cut("M42 52 L50 49 58 52 50 59Z", Gold, 2.5);
                }

                void Coral()
                {
                    Band(trim, "#66DDD6");
                    Both(delegate {
                        const string branch = "M48 62 Q25 59 19 33 M25 49 L13 51 M32 54 Q41 40 34 20 M35 38 L45 29";
                        Rope(branch, body, 8);
                        Line("M18 32 L20 40 M31 51 L30 52 M33 23 L35 31", pale, 2.7);
                        Bead(21, 64, 5, pale);
                        Bead(32, 70, 6, "#9CEBD8");
                    });
                    Blossom(50, 55, 23, "#F85565", Gold);
                    Gem(50, 80, 8.4, "#68E3F2", White);
                }

                void Fluke()
                {
                    Silk("M46 51 Q20 45 9 64 Q36 67 42 81 Q58 88 79 71 L91 61 Q72 48 57 53Z", body, trim);
                    Line("M21 60 Q37 58 42 69 M79 61 Q66 60 58 72", "#6ADEEB", 4);
                    Silk("M50 38 Q34 11 8 19 Q9 47 32 50 Q48 53 42 70 L58 70 Q52 53 68 50 Q91 47 92 19 Q66 11 50 38Z", "#6DBFFA", body);
                    Both(delegate {
                        Fill("M12 28 Q29 42 43 39 L48 50 Q20 48 12 28Z", pale);
                        Line("M19 24 L29 26", White, 3);
                    });
                    Silk("M50 49 C48 58 29 71 40 82 Q50 91 60 82 C71 71 52 58 50 49Z", pale, "#38C6D4");
                    Dot(d, 45, 72, 3, 4.5, White);
                }

                void Pearl()
                {
                    Cord(trim, "#DFB3FF");
                    Both(delegate {
                        Bead(15, 20, 8, pale);
                        Bead(28, 28, 7.5, "#9EDEFA");
                        Bead(39, 32, 6.5, Ivory);
                    });
                    Silk("M50 72 Q20 64 20 43 Q20 32 30 32 Q37 18 50 25 Q63 18 70 32 Q80 32 80 43 Q80 64 50 72Z", pale, trim);
                    Line("M28 40 L44 63 M39 31 L47 57 M62 31 L54 57 M71 40 L57 63", White, 3);
                    Silk("M13 60 Q50 47 87 60 Q81 81 60 82 Q50 92 40 82 Q19 81 13 60Z", "#FEBFE2", trim);
                    Bead(50, 57, 17, "#FFF5E3", 3.1);
                    Silk("M14 60 Q50 73 86 60 Q80 75 67 73 Q58 84 50 76 Q42 84 33 73 Q20 75 14 60Z", "#9BEFE6", body, 90, 2.8);
                    Star(59, 44, 8);
                    Star(26, 53, 6, Gold);
                }

                void Kraken()
                {
                    Both(delegate {
                        Silk("M47 36 Q26 22 14 17 Q20 48 10 53 Q0 68 22 69 Q37 64 33 46 L45 56Z", body, trim);
                        Silk("M49 46 Q18 60 28 80 Q40 99 47 77 Q39 81 38 74 Q39 64 53 66Z", body, trim, 55);
                        Line("M22 52 Q18 62 13 60 M34 68 Q31 77 37 81", Pink, 4.3);
                        Dot(d, 24, 45, 2.8, 2.8, Ivory);
                        Dot(d, 39, 62, 2.5, 2.5, Ivory);
                    });
                    Silk("M23 41 Q25 16 50 16 Q75 16 77 41 L69 60 50 70 31 60Z", "#DB8BFF", trim);
                    Both(delegate {
                        Cut("M28 36 L47 44 Q29 62 28 36Z", "#6DFFE1", 2.9);
                        Fill("M35 39 L41 42 37 49Z", Navy);
                    });
                    Gem(50, 30, 7, Gold, Ivory);
                    Cut("M43 55 L50 51 57 55 50 67Z", Gold, 2.7);
                }

                // Keepsakes, games and the theatre.
                void Letter()
                {
                    Band(trim, body);
                    Both(delegate {
                        Line("M14 25 L26 29", Gold, 3.5);
                        Bead(16, 34, 4, Gold, 2.2);
                    });
                    d.PushTransform(new RotateTransform(-9, 50, 52));
                    Box(d, 15, 30, 70, 48, 6, Ivory, Edge, 3.6);
                    Line("M19 74 L46 50 M81 74 L54 50", "#C79862", 2.8);
                    Cut("M16 35 Q17 29 23 29 H77 Q82 29 84 35 L50 60Z", White, 3.1);
                    Cut("M36 69 L31 88 43 83 48 91 54 69Z", "#AB2A47", 2.9);
                    Disc(49, 59, 14.6, CoralRed);
                    Disc(49, 59, 10, "#D93449", 2);
                    Fill("M49 66 C27 50 48 49 49 56 C58 46 63 56 49 66Z", Gold);
                    d.Pop();
                }

                void Clock()
                {
                    Band(body, pale);
                    Both(delegate {
                        Line("M13 23 L22 27", trim, 4);
                        Box(d, 15, 32, 11, 20, 3, trim, Edge, 3);
                    });
                    Disc(50, 50, 32.5, body);
                    Disc(50, 50, 25.5, Ivory, 3);
                    Wheel(4, 50, 50, delegate { Line("M50 30 V34", trim, 3.7); });
                    Line("M39 42 L50 50 62 40", Edge, 5);
                    Line("M48 49 L59 63", CoralRed, 3.1);
                    Bead(50, 50, 5, body, 2.4);
                    Both(delegate {
                        Line("M29 74 L23 81", Edge, 6);
                        Cut("M16 29 Q17 12 37 16Z", body, 3.3);
                    });
                }

                void Book()
                {
                    Both(delegate {
                        Cut("M50 36 L9 22 7 65 44 78 50 77Z", trim);
                        Silk("M50 34 Q35 19 15 22 L15 61 Q32 59 50 72Z", White, pale, 45);
                        Line("M21 34 Q32 32 42 39 M21 43 L38 48 M21 52 L31 54", "#7897C8", 3);
                        Line("M50 34 Q41 14 24 17", body, 4);
                    });
                    Cut("M56 34 Q60 28 67 28 V82 L61 76 55 83Z", CoralRed, 2.6);
                    Line("M61 38 V64", "#FFB67D", 2.6);
                    Gem(50, 46, 11, body, pale);
                }

                void Photo()
                {
                    Cut("M48 43 L88 33 91 76 70 72 60 86Z", trim);
                    Line("M64 56 L74 73 M71 49 L84 67", White, 3.1);
                    Silk("M10 15 Q50 29 89 15 Q96 31 91 50 Q51 65 8 48Z", trim, Navy);
                    Both(delegate {
                        Line("M16 24 L20 25 M16 43 L20 44 M27 27 L31 28 M27 46 L31 47", pale, 3.4);
                        Cut("M14 29 L23 31 23 40 14 38Z", body, 1.5);
                    });
                    d.PushTransform(new RotateTransform(-11, 46, 52));
                    Box(d, 22, 23, 48, 59, 4, White, Edge, 3.4);
                    Box(d, 28, 30, 36, 37, 2, "#80DCE9", trim, 2.5);
                    Dot(d, 54, 39, 6.5, 6.5, Ivory);
                    Fill("M29 58 L39 43 51 55 56 48 63 59 63 66 29 66Z", "#35847E");
                    Line("M39 74 H53", body, 3.5);
                    d.Pop();
                }

                void Buttons()
                {
                    Silk("M12 24 H33 L39 29 H61 L67 24 H88 L94 62 Q91 84 76 73 L66 63 H34 L24 73 Q9 84 6 62Z", body, trim);
                    Cut("M10 21 H33 V28 H41 V51 H33 V59 H10Z", pale);
                    Cut("M18 28 H26 V35 H33 V44 H26 V51 H18 V44 H11 V35 H18Z", trim, 2.3);
                    Bead(72, 46, 6.8, Gold, 2.6);
                    Bead(84, 34, 6.8, CoralRed, 2.6);
                    Box(d, 35, 28, 30, 31, 5, Navy, Edge, 3);
                    Fill("M40 37 H44 V34 H48 V38 H52 V34 H57 V38 H60 V45 H57 V49 H53 V53 H47 V49 H43 V45 H40Z", "#FF719B");
                    Box(d, 42, 38, 4, 3, 0, White);
                    Line("M16 66 L19 65 M84 66 L81 65", "#9CA2F8", 3);
                }

                void Baseball()
                {
                    Both(delegate {
                        Silk("M11 23 Q6 17 15 13 Q21 10 26 18 L49 47 85 78 81 82 44 53Z", "#FFDB88", "#C3894B", 0);
                        Line("M15 20 L31 36", Ivory, 3);
                        Line("M78 84 L87 75", Edge, 4.6);
                    });
                    Cut("M15 23 H85 V59 L50 88 15 59Z", trim);
                    Line("M21 31 H79 V56 L50 79 21 56Z", body, 4);
                    Disc(50, 44, 24.5, White);
                    Both(delegate {
                        Line("M34 27 Q48 44 34 61", body, 3);
                        Line("M35 36 L41 33 M37 44 H44 M35 52 L41 55", body, 2.7);
                    });
                    Star(50, 72, 4.5, Gold);
                }

                void Violin()
                {
                    Both(delegate {
                        Silk("M46 33 Q21 14 10 22 L6 54 Q22 65 46 56Z", "#FBBD74", trim, 45);
                        Line("M15 29 L36 39 M14 38 L35 45 M13 47 L35 51", Ivory, 2.4);
                    });
                    Box(d, 44, 12, 12, 46, 4, trim, Edge, 3);
                    Line("M40 17 H60 M40 25 H60", Edge, 4.6);
                    Silk("M50 39 C32 20 21 48 35 54 Q39 57 31 63 Q15 86 50 88 Q85 86 69 63 Q61 57 65 54 C79 48 68 20 50 39Z", "#FDB857", "#AC4937");
                    Fill("M44 28 H56 L58 53 H42Z", trim);
                    Line("M48 28 V77 M52 28 V77", Ivory, 1.9);
                    Both(delegate { Line("M40 58 C34 58 42 68 36 68", Edge, 3); });
                    Cut("M42 72 H58 L54 86 H46Z", trim, 2.5);
                    Line("M42 64 H58", Gold, 3.7);
                }

                void Ticket()
                {
                    Cord(trim, body);
                    d.PushTransform(new RotateTransform(12, 59, 49));
                    Silk("M25 25 H87 V38 Q73 46 87 54 V67 H25 V54 Q38 46 25 38Z", pale, body);
                    Line("M71 29 V33 M71 39 V43 M71 49 V53 M71 59 V63", trim, 2.9);
                    Line("M50 36 H63 M51 44 H61 M47 53 H63", Navy, 3.2);
                    d.Pop();
                    Rope("M14 21 Q8 44 30 41", Gold, 5.2);
                    Disc(40, 36, 8.7, Gold, 3.2);
                    Disc(40, 36, 4.1, trim, 2);
                    Box(d, 34, 39, 13, 10, 2, Gold, Edge, 2.5);
                    Disc(40, 65, 24, "#DD934B");
                    Disc(40, 65, 18, Ivory, 3);
                    Line("M39 53 L40 65 51 69", trim, 3.7);
                    Bead(40, 65, 3.8, body, 1.9);
                    Star(65, 61, 7, Gold);
                }

                void Tire()
                {
                    Both(delegate {
                        Cut("M47 37 L11 17 16 35 7 32 13 49 45 62Z", trim);
                        Line("M16 41 L33 49 M22 30 L36 38", body, 4.5);
                    });
                    Disc(50, 51, 33, Navy);
                    Wheel(12, 50, 51, delegate {
                        Line("M50 22 L45 27", "#776EA9", 3.4);
                    });
                    Disc(50, 51, 21.4, body, 2.6);
                    Disc(50, 51, 16.6, trim, 2.5);
                    Wheel(5, 50, 51, delegate { Line("M50 50 L46 36", pale, 4.4); });
                    Bead(50, 51, 6.5, "#FF7DB7", 2.7);
                    Star(67, 35, 8);
                }

                void Curtain()
                {
                    Both(delegate {
                        Cut("M38 43 Q29 67 6 77 L20 79 20 88 Q46 74 49 48Z", trim);
                        Line("M22 73 L37 58", "#B66BB7", 4.5);
                        Silk("M50 26 Q23 19 9 13 Q5 44 18 61 Q38 70 49 49Z", body, "#AD265F", 35);
                        Line("M12 24 Q26 45 40 40 M13 39 Q25 58 39 49", "#FF9C8D", 3.7);
                        Line("M14 18 L38 26", Gold, 3);
                        Bead(17, 59, 5, Gold);
                    });
                    Silk("M24 30 L50 36 76 30 Q78 73 50 74 Q22 73 24 30Z", "#FFF3B8", Gold);
                    Both(delegate { Cut("M31 43 L46 47 Q38 55 31 43Z", trim, 2.6); });
                    Line("M40 58 Q50 68 60 58", "#AB2E56", 4);
                    Gem(50, 30, 9.3, body, pale);
                    Star(71, 25, 7);
                }

                // Seasonal festivals and traditional ornaments.
                void Kite()
                {
                    Both(delegate {
                        Silk("M44 34 L8 19 17 33 7 49 37 47Z", "#A4E9DA", body);
                        Line("M18 27 L33 36 M16 41 L28 40", trim, 2.8);
                        Line("M41 47 Q25 58 19 74", trim, 4);
                        Cut("M12 51 L26 61 36 60 26 74 23 64 12 64Z", Gold, 2.4);
                    });
                    Line("M50 64 Q53 83 37 87", Edge, 3.4);
                    Cut("M34 77 L45 83 56 80 53 91 45 86 36 90Z", body, 2.6);
                    Cut("M50 14 L75 36 50 72 25 36Z", trim);
                    Fill("M49 17 L28 36 49 36Z M52 37 L72 37 52 67Z", pale);
                    Fill("M51 17 L72 36 51 36Z M49 37 L29 37 49 67Z", body);
                    Line("M50 17 V68 M29 36 H71", Edge, 2.8);
                    Bead(50, 36, 5.4, Gold, 2);
                }

                void Rice()
                {
                    Cord("#D12D41", "#FF956F");
                    Both(delegate {
                        Bead(19, 23, 6.3, Gold);
                        Cut("M49 32 Q13 19 25 40 Q34 50 49 32Z", CoralRed, 2.8);
                    });
                    Silk("M46 30 Q51 22 58 34 L81 70 Q86 81 75 84 Q49 90 23 83 Q14 79 21 66Z", pale, body);
                    Silk("M20 65 L30 50 Q64 72 81 72 Q83 92 23 83 Q14 80 20 65Z", body, trim, 130);
                    Cut("M65 43 L80 67 Q64 79 33 84 Q56 69 65 43Z", trim, 3);
                    Line("M24 67 L40 74 M70 55 L63 68", "#B5DA68", 3.2);
                    Line("M27 58 Q50 69 75 58 M51 64 L48 85", "#FFC458", 4.3);
                    Bead(49, 63, 6, CoralRed);
                    Line("M45 45 L48 41 M54 47 L55 49", Ivory, 3);
                }

                void JadeLock()
                {
                    Cord(trim, pale);
                    Both(delegate {
                        Bead(15, 20, 6.8, "#62C29C");
                        Bead(27, 27, 5.3, Gold);
                    });
                    Disc(50, 35, 15, body);
                    Disc(50, 35, 8, trim, 2.7);
                    Silk("M33 42 Q37 31 50 37 Q65 32 68 42 C97 34 96 76 72 72 Q68 83 59 78 L50 86 41 78 Q31 83 27 72 C4 76 5 34 33 42Z", "#B8F3CA", "#45AB91");
                    Both(delegate {
                        Line("M31 50 Q19 47 20 59 Q22 67 29 61", Ivory, 3.2);
                        Line("M32 70 L44 72", "#2D836B", 3);
                    });
                    Blossom(50, 56, 16.5, body, Ivory);
                    Star(72, 50, 5.5);
                }

                void Tartan()
                {
                    Line("M57 75 L58 89 M66 71 L71 87 M77 67 L83 83", trim, 5.2);
                    const string scarf = "F1 M40 41 L70 32 87 74 54 83Z M12 14 Q52 31 88 14 Q96 24 91 45 Q60 72 10 56 Q4 37 12 14Z";
                    Silk("M40 41 L70 32 87 74 54 83Z", body, trim);
                    Silk("M12 14 Q52 31 88 14 Q96 24 91 45 Q60 72 10 56 Q4 37 12 14Z", "#FF9879", body);
                    d.PushClip(G(scarf));
                    Line("M9 40 L94 26 M3 74 L97 57 M17 5 L44 88 M49 7 L77 92", "#9F3546", 8);
                    Line("M7 48 L99 33 M6 84 L91 68 M27 8 L52 82 M59 12 L86 91", pale, 3.4);
                    d.Pop();
                    Line("M10 56 Q60 72 91 45", Edge, 3.7);
                    Bead(72, 30, 11, Ivory, 3.1);
                    Line("M68 26 L76 34 M68 34 L76 26", trim, 3.4);
                }

                void Lantern()
                {
                    Cord(trim, Gold);
                    Both(delegate {
                        Rope("M48 33 C34 8 14 31 31 43 Q41 49 50 38", body, 6);
                        Line("M32 50 Q14 54 14 67 L21 63 24 73 38 56Z", trim, 3.4);
                        Fill("M30 50 Q15 57 15 65 L22 62 25 70 37 55Z", body);
                    });
                    Rope("M50 15 L68 34 50 52 32 34Z", Gold, 6);
                    Gem(50, 34, 10, body, pale);
                    Line("M50 70 V91 M46 75 L41 90 M54 75 L59 90", trim, 4.8);
                    Silk("M35 49 Q21 60 36 73 H64 Q79 60 65 49Z", "#FF8057", body);
                    Box(d, 36, 44, 28, 8, 3, Gold, Edge, 2.6);
                    Box(d, 39, 71, 22, 8, 3, Gold, Edge, 2.6);
                    Line("M44 53 Q38 61 44 70 M56 53 Q62 61 56 70", trim, 2.8);
                    Star(50, 61, 6, pale);
                }

                void Koi()
                {
                    Cord(trim, body);
                    Both(delegate {
                        Cut("M44 32 Q27 10 15 13 Q18 30 44 32Z", "#7BC880", 3);
                        Line("M23 17 L34 26", pale, 2.8);
                    });
                    Disc(50, 56, 31, "#FFDC9E");
                    Disc(50, 56, 26, pale, 2.4);
                    for (int n = 0; n < 2; n++)
                    {
                        d.PushTransform(new RotateTransform(180*n,50,56));
                        Silk("M38 65 C15 47 53 15 71 46 L60 44 56 53 Q48 41 43 51 Q62 63 47 69 Q43 70 38 65Z",
                            n == 0 ? "#8BE5BD" : "#FDF0D3", n == 0 ? trim : "#ED854F", 50, 2.6);
                        Dot(d, 42, 59, 2.4, 2.4, Edge);
                        d.Pop();
                    }
                    Bead(50, 29, 5, Gold, 2.3);
                    Star(29, 39, 5.8);
                }

                void Scroll()
                {
                    Band(trim, body);
                    Both(delegate {
                        Rope("M18 28 Q8 70 42 70", trim, 6);
                        Bead(16, 48, 6, Gold);
                    });
                    Silk("M24 25 H76 V65 H24Z", pale, Ivory);
                    Both(delegate {
                        Box(d, 18, 19, 12, 51, 5, trim, Edge, 3);
                        Line("M24 26 V59", body, 3);
                    });
                    Fill("M32 59 L39 44 45 48 54 34 68 58Z", body);
                    Fill("M32 60 L40 50 48 54 58 43 69 59Z", trim);
                    Dot(d, 41, 35, 5, 5, CoralRed);
                    Line("M28 64 H72", "#C85940", 4.8);
                    Line("M50 71 V89 M47 78 L42 89 M53 78 L58 89", trim, 4);
                    Gem(50, 67, 10, "#38AA93", pale);
                }

                void Carp()
                {
                    Cut("M51 40 Q77 32 91 18 L86 47 94 63 Q75 65 57 56Z", trim);
                    Line("M75 43 L84 32 M74 49 L85 55", "#7AD7E8", 3);
                    Silk("M10 18 Q44 31 78 19 Q87 31 75 51 Q55 70 14 63 Q2 53 10 18Z", "#FA9564", body);
                    Cut("M14 29 Q35 42 73 29 L74 50 Q40 69 10 52Z", pale, 2.7);
                    Fill("M37 39 Q56 39 74 32 V48 Q52 60 37 55Z", trim);
                    Line("M40 39 Q52 44 41 52 M51 38 Q63 43 52 51 M62 36 Q74 41 63 48", pale, 3.1);
                    Disc(24, 42, 11.4, Gold, 3.2);
                    Disc(25, 42, 6.1, Navy, 2);
                    Dot(d, 23, 39, 2.5, 2.5, White);
                    Cut("M40 62 L74 52 Q73 75 50 82 L54 72Z", trim, 3.2);
                    Line("M54 65 L66 61", Ivory, 2.8);
                }

                void Rabbit()
                {
                    Cord(trim, pale);
                    Both(delegate {
                        Bead(19, 23, 6, Gold);
                        Bead(31, 29, 5.5, pale);
                    });
                    Disc(50, 55, 32, trim);
                    Silk("M31 52 Q19 21 29 20 Q38 20 42 43 Q43 14 54 18 Q64 23 52 45 C81 61 54 83 34 73 C18 67 24 55 31 52Z", White, "#BBEDE8");
                    Line("M31 30 L35 41 M53 27 L49 39", Pink, 3.7);
                    Dot(d, 36, 55, 3, 3.7, Edge);
                    Dot(d, 51, 54, 3, 3.7, Edge);
                    Line("M41 59 L44 61 46 59", CoralRed, 2.6);
                    Silk("M71 26 C105 64 70 106 29 83 Q19 76 16 62 Q51 88 70 60 Q80 47 71 26Z", "#FFED95", body);
                    Star(68, 48, 7, Gold);
                    Star(60, 79, 5);
                }

                void Qilin()
                {
                    Silk("M8 18 L50 28 92 18 88 55 50 89 12 55Z", trim, "#164B60");
                    Both(delegate {
                        Silk("M10 18 L42 27 36 53 Q18 47 8 38Z", pale, body);
                        Silk("M11 37 L42 44 39 66 Q19 62 10 51Z", "#FFD650", "#AF6031");
                        Line("M16 45 L31 51 M16 27 L30 33", Ivory, 3.5);
                        Cut("M41 42 Q18 33 24 11 L33 23 36 16 44 30Z", trim, 3.1);
                    });
                    Silk("M23 46 L50 21 77 46 69 66 50 80 31 66Z", "#FFF59F", body);
                    Both(delegate {
                        Cut("M31 46 Q37 41 47 52 Q39 59 31 46Z", trim, 2.4);
                        Cut("M49 67 Q33 57 23 66 L32 68 30 75 Q42 74 49 67Z", Ivory, 2.6);
                    });
                    Gem(50, 36, 8.4, trim, "#93FFDB");
                    Cut("M43 60 H57 L50 67Z", Edge, 2);
                    Star(73, 33, 5);
                }

                // Flight, machines and elemental magic.
                void Balloon()
                {
                    Cord(trim, pale);
                    Both(delegate {
                        Rope("M18 24 Q15 58 44 75 M35 53 L41 74", trim, 4);
                        Bead(18, 25, 6.2, Gold);
                    });
                    Silk("M26 36 Q26 12 50 12 Q74 12 74 36 Q74 46 58 60 H42 Q26 46 26 36Z", pale, body);
                    Silk("M46 59 Q29 28 50 13 Q71 28 54 59Z", Ivory, Gold, 60, 2.9);
                    Both(delegate {
                        Line("M32 30 L33 26", Ivory, 3);
                        Cut("M29 48 Q28 41 20 43 Q15 42 14 49 Q5 49 8 56 Q13 60 31 57 Q37 51 29 48Z", White, 2.6);
                    });
                    Box(d, 40, 58, 20, 7, 3, body, Edge, 2.4);
                    Cut("M35 72 H65 L62 87 H38Z", "#AC5837");
                    Line("M41 78 H59", Gold, 3);
                }

                void Magnet()
                {
                    Band(trim, pale);
                    Both(delegate {
                        Cut("M17 28 V14 H40 V27Z", White, 3.1);
                        Cut("M17 26 H40 V51 Q40 64 50 64 V84 Q17 84 17 53Z", trim);
                        Line("M23 34 V48", "#7AB8FF", 3.7);
                    });
                    Cut("M17 26 H40 V51 Q40 64 50 64 V84 Q17 84 17 53Z", body);
                    Line("M24 34 V48", pale, 3.8);
                    Line("M31 15 V22 M26 19 H36", body, 3.1);
                    Line("M67 19 H75", trim, 3.2);
                    Cut("M51 23 L37 45 H49 L44 62 64 36 H53 L59 23Z", Gold, 2.9);
                }

                void Solar()
                {
                    Both(delegate {
                        Cut("M8 18 L44 26 V65 L8 57Z", trim);
                        Fill("M12 23 L40 29 V60 L12 54Z", "#434CA9");
                        Line("M22 26 V55 M32 28 V58 M12 33 L40 39 M12 44 L40 49", "#87C8F2", 2.8);
                        Line("M12 23 L37 29", White, 2.5);
                    });
                    Box(d, 38, 24, 24, 42, 6, body, Edge, 3.6);
                    Wheel(8, 50, 53, delegate { Line("M50 29 V34", Gold, 4.2); });
                    Disc(50, 53, 16.5, Gold);
                    Dot(d, 50, 53, 10.6, 10.6, "#F68A31");
                    Line("M42 50 Q44 44 50 44", White, 3.8);
                    Line("M50 22 V13", trim, 4);
                    Bead(50, 14, 5.7, CoralRed);
                }

                void Stamp()
                {
                    Both(delegate {
                        Silk("M36 36 Q17 39 8 20 Q4 38 13 44 Q6 53 22 58 Q17 67 36 67Z", White, pale);
                        Line("M16 41 L29 47 M21 53 L30 56", trim, 3);
                    });
                    d.PushTransform(new RotateTransform(-8, 50, 48));
                    Cut("M27 22 H73 V75 H27Z", Ivory);
                    Box(d, 32, 28, 36, 40, 1, "#98D6F1", trim, 2.6);
                    Both(delegate {
                        Line("M26 29 V32 M26 41 V44 M26 53 V56 M26 65 V68", trim, 4);
                    });
                    Fill("M33 60 Q32 53 39 53 Q42 45 50 50 Q57 49 60 57 Q68 57 66 67 H34Z", White);
                    Cut("M35 44 L64 34 55 54 49 46 43 49Z", body, 2.4);
                    Line("M49 46 L59 38", Ivory, 2.5);
                    d.Pop();
                    Line("M57 64 Q65 59 74 62 M59 70 Q69 65 77 68", "#2A5173", 2.8);
                }

                void Rocket()
                {
                    Both(delegate {
                        Cut("M8 19 L39 31 39 54 14 47Z", trim);
                        Line("M15 27 L28 32 M16 36 L30 40", body, 3.4);
                        Cut("M39 43 Q22 48 22 73 L41 62Z", CoralRed);
                    });
                    Silk("M38 65 Q34 78 50 92 Q66 78 62 65Z", Gold, "#F3472A", 90);
                    Fill("M44 68 Q41 75 50 84 Q59 75 56 68Z", Ivory);
                    Silk("M50 11 Q27 30 37 59 H63 Q73 30 50 11Z", White, pale, 0);
                    Cut("M36 29 Q40 17 50 11 Q60 17 64 29Z", CoralRed, 3);
                    Box(d, 35, 57, 30, 10, 3, trim, Edge, 3.1);
                    Bead(50, 43, 10.4, body, 3.2);
                    Star(79, 26, 6, Gold);
                }

                void Lava()
                {
                    Rope("M31 25 Q50 36 69 25", "#B73B38", 7);
                    Both(delegate {
                        Cut("M11 17 L44 26 36 54 12 47 7 34Z", "#534058");
                        Line("M14 24 L26 34 19 39 25 47 M27 32 L34 31", body, 3.8);
                    });
                    Silk("M50 35 L66 24 83 32 88 51 76 69 50 88 24 69 12 51 17 32 34 24Z", trim, "#271C3C");
                    Fill("M50 42 L66 28 78 34 82 50 73 66 50 82 27 66 17 49 21 35 34 29Z", "#423344");
                    Line("M20 37 L35 40 43 52 58 49 67 57 79 51 M58 49 L60 35 M43 52 L36 61 43 72", body, 4.2);
                    Silk("M49 34 Q49 45 42 50 L39 43 C25 77 73 85 66 46 L60 52 Q60 40 49 34Z", Gold, body, 90, 2.9);
                    Fill("M50 52 Q36 68 51 69 Q62 68 50 52Z", Ivory);
                    Star(70, 37, 5, pale);
                }

                void Frost()
                {
                    Both(delegate {
                        Silk("M50 31 L17 19 9 39 12 48 7 66 19 62 27 79 37 69 46 87 54 52Z", body, trim);
                        Fill("M19 57 L27 73 30 57 35 46Z M35 62 L44 78 44 58Z", "#BADDFB");
                        Silk("M50 26 Q37 16 27 20 Q17 10 11 22 Q2 29 12 39 Q15 51 24 46 Q31 57 40 49 Q47 53 50 50Z", White, pale);
                    });
                    Wheel(6, 50, 51, delegate {
                        Line("M50 51 V22 M41 28 L50 37 59 28", trim, 7.4);
                    });
                    Wheel(6, 50, 51, delegate {
                        Line("M50 51 V22 M41 28 L50 37 59 28", White, 3.4);
                    });
                    Gem(50, 51, 11, body, pale);
                    Star(18, 27, 6);
                }

                void Bolt()
                {
                    Both(delegate {
                        Cut("M7 20 L40 28 35 57 11 60 17 47 8 42 17 34Z", trim);
                        Line("M13 25 L30 32 22 41 31 46 19 52", "#66EBFF", 4);
                    });
                    Disc(50, 52, 31, body);
                    Disc(50, 52, 24, trim, 2.9);
                    Line("M32 52 Q32 43 40 39 M67 49 Q71 55 61 66", "#86BAFF", 4);
                    Cut("M48 15 H69 L53 43 H68 L37 88 43 58 H30Z", Gold, 3.4);
                    Fill("M50 19 H60 L45 47 H38Z", Ivory);
                    Line("M47 55 H56 L48 65", "#F57E26", 3.1);
                    Star(70, 34, 5, White);
                }

                void Chip()
                {
                    Cut("M8 21 L29 29 50 23 71 29 92 21 V60 L72 68 H28 L8 60Z", trim);
                    Both(delegate {
                        Line("M14 33 L26 39 M14 46 H29 M14 58 L24 52 H34", body, 3.2);
                        Dot(d, 15, 33, 2.8, 2.8, pale);
                        Dot(d, 16, 56, 3, 3, pale);
                    });
                    Wheel(4, 50, 47, delegate {
                        Line("M38 16 V23 M50 16 V23 M62 16 V23", Edge, 7.3);
                        Line("M38 16 V23 M50 16 V23 M62 16 V23", Gold, 3.3);
                    });
                    Box(d, 25, 22, 50, 50, 6, body, Edge, 3.6);
                    Box(d, 31, 28, 38, 38, 5, trim, Edge, 2.8);
                    Cut("M37 41 L50 34 63 41 V55 L50 61 37 55Z", body, 2.6);
                    Fill("M37 41 L50 34 63 41 50 48Z", pale);
                    Fill("M50 48 L61 42 V53 L50 59Z", "#1CA7C4");
                    Line("M38 41 L50 48 62 41 M50 48 V59", Edge, 2.5);
                    Star(34, 29, 5);
                }

                void Portal()
                {
                    Cord(trim, pale);
                    Disc(50, 51, 34, trim);
                    Disc(50, 51, 27, Navy, 2.8);
                    Dot(d, 50, 51, 24, 24, null, "#8187F4", 3);
                    Wheel(8, 50, 51, delegate { Line("M50 20 V24", Gold, 2.8); });
                    Rope("M12 68 C-6 45 91 18 90 35", "#9883FF", 3.4);
                    Silk("M50 19 L68 30 58 51 68 72 50 81 32 72 42 51 32 30Z", pale, body, 45);
                    Fill("M36 32 H64 L54 47 50 60 46 47Z", "#66E7EB");
                    Fill("M37 72 L50 60 63 72 50 78Z", "#FCD459");
                    Line("M38 30 H62 M38 72 H62", Gold, 4);
                    Rope("M10 59 C8 87 97 52 90 35", "#85F0F9", 4);
                    Bead(82, 48, 7.2, Gold, 2.7);
                    Star(22, 45, 6); Star(57, 36, 5);
                }
            }
        }
    }
}
