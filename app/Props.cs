using System;
using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    internal static partial class Art
    {
        // Catalog IDs follow this order. Keep these entries stable when adding more.
        public static readonly string[] PropNames = {
            "桃粉毛线球", "羽毛逗猫棒", "蓝鲸抱枕", "发条小鼠", "纸箱小窝", "猫爬架",
            "草莓蛋糕", "蜂蜜松饼", "青柠苏打", "小熊甜筒", "三文鱼寿司", "星星曲奇罐",
            "蘑菇小屋", "星愿水晶球", "萤火精灵瓶", "南瓜马车", "云朵城堡", "海盗宝箱",
            "泡汤水豚", "荷叶小蛙", "奶酪仓鼠", "雪地企鹅", "珊瑚小蟹", "竹笋熊猫",
            "补丁玩具熊", "萝卜小兔", "破壳恐龙", "蓝莓机器人", "太空小猫", "积木火车",
            "彩虹笔筒", "开花仙人掌", "午后书堆", "复古相机", "蜂蜜闹钟", "复古留声机",
            "旋转木马", "樱桃推车", "森林帐篷", "海风灯塔", "彩翼风车", "露营小巴",
            "桃桃刨冰", "鲜虾拉面", "云朵咖啡", "蜂巢蜜罐", "芝士汉堡", "草莓奶盒",
            "微笑柯基", "月牙猫头鹰", "软糖章鱼", "花园蜗牛", "围巾刺猬", "彩羽鹦鹉",
            "星轨望远镜", "枫糖吉他", "薄荷打字机", "猫爪街机", "爱心邮筒", "极光飞船"
        };

        public static void Prop(DrawingContext d, int n)
        {
            if (n < 0 || n >= PropNames.Length) return;
            d.DrawDrawing(Trinkets.Get(n));
        }

        // Draw once at a 100 × 100 design size. The frozen drawings scale to both
        // wardrobe thumbnails and the desktop without recreating pens every frame.
        static class Trinkets
        {
            const string Edge = "#253F42", Snow = "#FFFEF7", Gold = "#FFCA49",
                         Mango = "#FF894A", Pink = "#FF829B", Red = "#F55465",
                         Aqua = "#64DFC0", Blue = "#65C9FA", Grape = "#A689F5";
            static readonly DrawingGroup[] items = new DrawingGroup[PropNames.Length];
            internal static DrawingGroup Get(int n)
            {
                DrawingGroup item = items[n];
                if (item != null) return item;
                item = new DrawingGroup();
                using (DrawingContext d = item.Open())
                {
                    switch (n)
                    {
                        case 0: Yarn(d); break;
                        case 1: Teaser(d); break;
                        case 2: Whale(d); break;
                        case 3: Mouse(d); break;
                        case 4: BoxHouse(d); break;
                        case 5: Tree(d); break;
                        case 6: Cake(d); break;
                        case 7: Stack(d); break;
                        case 8: Soda(d); break;
                        case 9: Cone(d); break;
                        case 10: Sushi(d); break;
                        case 11: Cookies(d); break;
                        case 12: Toadstool(d); break;
                        case 13: Globe(d); break;
                        case 14: Firefly(d); break;
                        case 15: Coach(d); break;
                        case 16: Castle(d); break;
                        case 17: Treasure(d); break;
                        case 18: Capybara(d); break;
                        case 19: Frog(d); break;
                        case 20: Hamster(d); break;
                        case 21: Penguin(d); break;
                        case 22: Crab(d); break;
                        case 23: Panda(d); break;
                        case 24: Teddy(d); break;
                        case 25: Rabbit(d); break;
                        case 26: Dino(d); break;
                        case 27: Robot(d); break;
                        case 28: SpaceCat(d); break;
                        case 29: Train(d); break;
                        case 30: Pencils(d); break;
                        case 31: Cactus(d); break;
                        case 32: Books(d); break;
                        case 33: Camera(d); break;
                        case 34: Clock(d); break;
                        case 35: Gramophone(d); break;
                        case 36: Carousel(d); break;
                        case 37: CherryCart(d); break;
                        case 38: CanvasTent(d); break;
                        case 39: Lighthouse(d); break;
                        case 40: Windmill(d); break;
                        case 41: Camper(d); break;
                        case 42: ShavedIce(d); break;
                        case 43: Ramen(d); break;
                        case 44: CloudCoffee(d); break;
                        case 45: HoneyJar(d); break;
                        case 46: Burger(d); break;
                        case 47: MilkCarton(d); break;
                        case 48: Corgi(d); break;
                        case 49: NightOwl(d); break;
                        case 50: Octopus(d); break;
                        case 51: Snail(d); break;
                        case 52: Hedgehog(d); break;
                        case 53: Macaw(d); break;
                        case 54: Telescope(d); break;
                        case 55: Guitar(d); break;
                        case 56: Typewriter(d); break;
                        case 57: Arcade(d); break;
                        case 58: Postbox(d); break;
                        case 59: Saucer(d); break;
                    }
                }
                item.Freeze();
                return items[n] = item;
            }

            static void Sil(DrawingContext d, string path, string color, double width = 3.4)
            {
                Shape(d, path, color, Edge, width);
            }
            static void Line(DrawingContext d, string path, string color = Edge, double width = 2.8)
            {
                Shape(d, path, null, color, width);
            }
            static void Ball(DrawingContext d, double x, double y, double rx, double ry, string color, double w = 3.4)
            {
                Dot(d, x, y, rx, ry, color, Edge, w);
            }
            static void Eye(DrawingContext d, double x, double y, double size = 3.3)
            {
                Dot(d, x, y, size, size * 1.22, Edge);
                Dot(d, x - size * .23, y - size * .36, size * .36, size * .36, Snow);
            }
            static void Star(DrawingContext d, double x, double y, double r, string c = Gold, double angle = 0)
            {
                Place(d, x, y, r / 10, angle);
                Sil(d, "M0 -10 Q1 -10 3 -4 L9 -3 Q11 -2 6 2 L6 8 Q6 10 0 6 Q-6 10 -6 8 L-6 2 Q-11 -2 -9 -3 L-3 -4 Q-1 -10 0 -10Z", c, 2.5);
                d.Pop();
            }
            static void Glint(DrawingContext d, double x, double y, double r, string color = Snow)
            {
                Place(d, x, y, r / 10);
                Shape(d, "M0 -10 Q1 -1 9 0 Q1 1 0 10 Q-1 1 -9 0 Q-1 -1 0 -10Z", color);
                d.Pop();
            }

            static void Yarn(DrawingContext d)
            {
                Line(d, "M42 81 C29 97 5 96 7 82 C9 71 27 75 17 85", Edge, 8);
                Line(d, "M42 81 C29 97 5 96 7 82 C9 71 27 75 17 85", "#FF9DAE", 3.4);
                Ball(d, 57, 59, 35, 35, Pink);
                Shape(d, "M25 65 Q40 87 64 79 Q83 72 89 50 Q96 76 71 89 Q38 104 25 65", "#E55283");
                Shape(d, "M25 52 Q35 20 67 28 L46 46Z", "#FFB2C5");
                Line(d, "M28 42 Q60 43 78 83 M24 53 Q52 50 67 91 M25 65 Q48 62 56 93 M32 78 Q41 78 44 89", "#AE3E66", 3.4);
                Line(d, "M44 43 Q55 30 73 30 M56 49 Q66 38 82 38 M65 58 Q74 47 89 48 M72 68 Q79 59 90 59 M79 78 L87 71", "#AE3E66", 3.1);
                Line(d, "M40 29 L50 35 M54 27 L58 30 M68 86 L72 81", "#AE3E66", 2.7);
                Line(d, "M33 48 Q40 47 47 51 M57 41 Q64 35 70 35 M32 59 L38 60", "#FFDFE4", 3.1);
                Line(d, "M81 31 L87 19 M89 39 L95 35", "#FDB342", 4.5);
            }

            static void Teaser(DrawingContext d)
            {
                Line(d, "M28 81 Q4 6 55 14", Edge, 7);
                Line(d, "M28 81 Q4 6 55 14", Aqua, 2.8);
                Line(d, "M55 14 Q70 17 62 32", Edge, 2.4);
                Ball(d, 55, 14, 6, 6, Gold, 2.7);
                Sil(d, "M17 84 Q21 68 33 70 Q44 70 51 85Z", Grape);
                Box(d, 7, 82, 53, 12, 6, "#BAA2FF", Edge, 3.4);
                Line(d, "M15 87 H31", "#E5DCFF", 3);
                Sil(d, "M62 36 C44 30 32 45 37 69 L50 61 L47 71 Q69 60 62 36Z", "#5EF3D0", 3);
                Line(d, "M57 41 L44 56", "#208676", 3);
                Sil(d, "M61 35 C77 26 93 43 91 70 L80 61 L86 77 Q59 69 61 35Z", "#FE7583", 3);
                Line(d, "M68 41 L80 57", "#BF485D", 3);
                Ball(d, 62, 33, 9, 8, Gold, 3);
                Line(d, "M57 34 H67 M62 35 V39", "#AE5A25", 2.6);
                Glint(d, 77, 17, 7, Gold);
            }

            static void Whale(DrawingContext d)
            {
                Sil(d, "M31 30 Q17 23 21 16 Q28 8 35 27 Q34 7 43 8 Q54 10 42 29Z", "#67D9FD", 3);
                Dot(d, 55, 22, 4, 5, "#52C6EA", Edge, 2.5);
                Sil(d, "M7 65 C4 36 39 23 59 40 Q69 47 69 62 Q77 61 79 52 C64 46 63 36 68 31 Q80 29 84 41 Q90 32 96 37 Q98 49 87 54 Q86 89 53 93 Q13 100 7 65Z", Blue);
                Shape(d, "M12 75 C43 86 62 79 75 63 Q80 60 83 56 Q81 85 52 91 Q25 96 12 75Z", "#B2EDF9");
                Shape(d, "M12 74 Q51 83 68 77 Q54 93 35 91 Q18 87 12 74", Snow);
                Line(d, "M20 45 Q30 36 40 39", "#B3ECFF", 4);
                Eye(d, 24, 59, 3.7);
                Dot(d, 25, 68, 6, 3.1, Pink);
                Line(d, "M10 65 Q14 70 18 65");
                Sil(d, "M48 62 Q66 68 59 76 Q49 82 40 67", "#3298E5", 3);
                Line(d, "M45 43 L48 44 M53 46 L56 48 M60 52 L62 55 M65 60 L66 63", "#236FAE", 2.3);
            }

            static void Mouse(DrawingContext d)
            {
                Line(d, "M78 77 C104 66 90 40 80 51 Q76 56 83 59", Edge, 7);
                Line(d, "M78 77 C104 66 90 40 80 51 Q76 56 83 59", "#FD8FAB", 2.8);
                Ball(d, 30, 86, 9, 8, Red, 3);
                Ball(d, 66, 86, 9, 8, Red, 3);
                Line(d, "M61 46 L66 28", Edge, 8);
                Line(d, "M61 46 L66 28", Gold, 3.8);
                Sil(d, "M65 29 Q49 31 53 19 Q59 9 68 21 Q80 12 83 24 Q83 37 65 29Z", Gold, 3.1);
                Dot(d, 59, 22, 2.8, 2.8, "#996239"); Dot(d, 76, 25, 2.8, 2.8, "#996239");
                Ball(d, 30, 45, 12, 14, "#CEBBF6", 3);
                Sil(d, "M8 72 C15 60 23 47 43 42 C66 34 88 53 82 73 Q80 85 56 85 L27 83 Q8 81 8 72Z", "#C4A6F5");
                Shape(d, "M13 76 Q62 87 80 66 Q84 82 56 83 Q22 85 13 76", "#987ADE");
                Ball(d, 47, 48, 15, 15, "#D8C9FF", 3);
                Dot(d, 47, 49, 8.5, 8.5, "#FF98B5");
                Eye(d, 26, 64, 3.6);
                Ball(d, 10, 73, 5.7, 5.5, Pink, 2.7);
                Line(d, "M37 70 L47 68 M37 75 L46 77", Edge, 2.4);
                Dot(d, 30, 88, 2.7, 2.7, Snow); Dot(d, 66, 88, 2.7, 2.7, Snow);
                Glint(d, 67, 58, 6);
            }

            static void BoxHouse(DrawingContext d)
            {
                Sil(d, "M15 38 L48 19 L86 37 V87 L71 94 H16Z", "#E3A15A");
                Sil(d, "M15 41 L43 29 L71 44 V94 H15Z", "#FFCF82");
                Sil(d, "M5 44 L24 23 L53 21 L38 43Z", "#F4AA64", 3);
                Sil(d, "M15 43 L23 21 L51 30 L63 13 Q70 8 75 18 L92 39 L80 47 L72 41 L71 59 L15 59Z", "#F4B66A", 3);
                Shape(d, "M29 39 L45 43 L60 31 L69 42 L65 59 H27Z", "#875235");
                Sil(d, "M15 43 H74 L63 61 H5Z", "#FFE0A3", 3);
                Sil(d, "M74 43 L88 39 L96 54 L82 59Z", "#EAA35A", 3);
                Shape(d, "M34 45 H48 L40 59 H26 Z", "#F6AF56");
                Sil(d, "M29 94 V76 L29 67 Q30 62 37 69 Q45 65 51 69 Q58 62 59 67 V94Z", "#774C38", 3);
                Shape(d, "M31 89 Q43 76 57 89 V92 H31Z", Pink);
                Line(d, "M20 88 H24 M76 78 L81 75 M76 84 L81 81", "#A4623E", 2.7);
                Sil(d, "M49 32 Q35 24 40 17 Q45 12 50 19 Q58 12 61 20 Q63 25 49 32Z", Red, 2.8);
            }

            static void Tree(DrawingContext d)
            {
                Box(d, 11, 83, 80, 11, 5, Aqua, Edge, 3.1);
                Box(d, 18, 24, 17, 59, 3, "#F2BA72", Edge, 3);
                Line(d, "M20 34 L33 39 M20 42 L33 47 M20 50 L33 55 M20 58 L33 63 M20 66 L33 71 M20 74 L33 79", "#B07337", 2.6);
                Box(d, 6, 12, 56, 16, 7, Pink, Edge, 3.2);
                Line(d, "M13 18 H29", "#FFC4CE", 3.2);
                Line(d, "M47 29 V40", Edge, 2.5);
                Ball(d, 47, 47, 7.5, 7.5, Gold, 2.8);
                Dot(d, 45, 45, 2, 2, Snow);
                Box(d, 42, 56, 46, 27, 5, "#FFCC8E", Edge, 3.3);
                Sil(d, "M39 56 L63 36 Q66 34 69 37 L94 56Z", Aqua, 3.2);
                Shape(d, "M50 52 L65 40 L72 46 L64 45 L55 52Z", "#ACFFE5");
                Sil(d, "M55 82 V74 C55 59 76 59 76 74 V82Z", "#805944", 3);
                Shape(d, "M57 80 Q65 74 74 80Z", Pink);
                Line(d, "M19 88 H32", Snow, 3);
            }

            static void Cake(DrawingContext d)
            {
                Ball(d, 50, 84, 45, 10, "#8DE6D5", 3);
                Sil(d, "M14 49 L67 31 Q85 37 87 51 L87 76 Q83 84 70 87 L14 80Z", "#F9BA63");
                Shape(d, "M16 60 L85 65 V74 L70 77 L16 71Z", "#FFF7E6");
                Shape(d, "M25 62 L35 63 Q35 71 30 71 Q25 71 25 62 M47 64 L58 65 Q58 74 52 74 Q47 74 47 64 M69 65 L79 65 Q78 74 74 74 Q69 74 69 65Z", Red);
                Shape(d, "M69 51 L85 54 V75 L70 85Z", "#3D9F4C30");
                Sil(d, "M13 45 L61 24 Q82 27 88 44 Q93 59 81 62 Q74 62 72 57 Q65 69 56 57 Q46 66 39 54 Q30 63 24 53 Q10 59 13 45Z", "#FFFDF2", 3.3);
                Line(d, "M18 46 L68 50 Q78 50 86 44", "#F2BDD0", 3);
                Ball(d, 72, 33, 9, 9, "#8482E5", 2.8);
                Dot(d, 70, 30, 3, 3, "#D9D4FF");
                Sil(d, "M37 30 Q41 16 49 14 Q61 11 66 26 Q69 42 53 43 Q34 43 37 30Z", "#FF586D", 3);
                Sil(d, "M44 16 Q34 5 48 10 Q53 1 56 11 Q68 9 62 17 Q55 24 44 16Z", "#6DD289", 2.7);
                Line(d, "M45 27 L44 29 M55 25 L56 27 M51 35 V36 M60 33 V34", "#FFE3A2", 2.8);
                Glint(d, 26, 28, 7, "#FFAF38");
            }

            static void Stack(DrawingContext d)
            {
                Ball(d, 50, 83, 46, 11, "#94DDEE", 3.1);
                for (int k = 0; k < 3; ++k)
                {
                    Place(d, 0, -14 * k, 1);
                    Sil(d, "M14 67 Q14 54 50 54 Q86 54 86 67 V74 Q86 86 50 86 Q14 86 14 74Z", "#D97838", 3);
                    Dot(d, 50, 67, 34.8, 10, "#FFCB6D");
                    Line(d, "M21 72 Q49 84 79 72", "#FFDD92", 3.3);
                    d.Pop();
                }
                Sil(d, "M18 39 Q18 24 50 24 Q82 25 82 38 Q82 46 72 46 V61 Q72 69 64 68 Q58 68 58 61 V50 L46 50 V69 C46 79 33 79 33 69 V47 Q18 45 18 39Z", "#F2882D", 3);
                Shape(d, "M24 38 Q25 29 45 29 Q68 27 76 38 Q67 47 50 45 Q31 45 24 38Z", "#FFAB2E");
                Sil(d, "M30 29 L50 17 L69 24 L69 32 L49 42 L30 36Z", "#FFE888", 2.9);
                Shape(d, "M33 29 L50 20 L65 25 L49 33Z", "#FFF5BA");
                Line(d, "M39 54 V66 M65 48 V56", "#FFE3A7", 3.1);
                Ball(d, 73, 23, 8.5, 8.5, "#6F75D9", 2.8);
                Dot(d, 71, 21, 2.6, 2.6, "#BAC5FA");
                Star(d, 21, 19, 8, Gold, -15);
            }

            static void Soda(DrawingContext d)
            {
                Line(d, "M47 45 L59 13 L76 9", Edge, 10);
                Line(d, "M47 45 L59 13 L76 9", "#FC7384", 5);
                Line(d, "M55 22 L61 24 M66 10 L67 14", Snow, 2.8);
                Ball(d, 25, 31, 17, 17, "#67CA65", 3.2);
                Dot(d, 25, 31, 12.5, 12.5, "#DAED55", "#FFFFD8", 2);
                Line(d, "M14 31 H36 M25 20 V42 M17 23 L33 39 M17 39 L33 23", Snow, 2);
                Sil(d, "M22 31 H81 L73 86 Q72 94 63 94 H40 Q31 94 30 86Z", "#DFFBFC", 3.3);
                Shape(d, "M27 44 Q39 40 51 47 Q64 54 76 44 L70 84 Q69 90 62 90 H42 Q34 90 33 83Z", "#62E5CD");
                Shape(d, "M31 67 Q57 78 73 65 L70 85 Q69 90 62 90 H42 Q34 90 33 83Z", "#3AC2CC");
                Sil(d, "M35 49 L45 45 Q48 44 49 49 L51 57 L39 61Z", "#ACFDF1", 2.2);
                Sil(d, "M59 59 L70 62 L66 73 L55 70Z", "#C4F8FA", 2.2);
                Line(d, "M33 37 L35 44 M36 58 L38 77", Snow, 3.4);
                Dot(d, 60, 45, 4, 4, "#6EE0D3", Snow, 2);
                Dot(d, 49, 75, 4, 4, Snow); Dot(d, 58, 82, 2, 2, Snow);
                Ball(d, 87, 52, 5.6, 5.6, "#A1EEE3", 2.5);
                Dot(d, 89, 38, 3.6, 3.6, "#3DC8B3");
            }

            static void Cone(DrawingContext d)
            {
                Sil(d, "M22 48 L78 48 L55 91 Q50 98 45 91Z", "#F8B964");
                Shape(d, "M27 57 L56 87 L71 57Z", "#E6944B");
                Line(d, "M33 63 L54 84 M41 55 L60 75 M57 56 L65 64 M67 63 L46 84 M59 55 L40 75 M43 56 L35 64", "#9E623B", 2.5);
                Sil(d, "M20 46 Q25 27 48 28 Q75 27 80 45 Q90 61 73 60 Q66 71 55 61 Q45 72 36 61 Q25 68 22 58 Q10 58 20 46Z", "#6CDFBD", 3.2);
                Ball(d, 30, 19, 10, 10, "#D88853", 3);
                Ball(d, 70, 19, 10, 10, "#D88853", 3);
                Dot(d, 30, 19, 5.5, 5.5, "#FFD09B");
                Dot(d, 70, 19, 5.5, 5.5, "#FFD09B");
                Sil(d, "M24 38 C23 4 77 4 76 38 Q84 51 70 51 Q62 60 52 51 Q40 59 33 51 Q15 54 24 38Z", "#D79869", 3.3);
                Line(d, "M34 24 Q39 18 45 18", "#F5C08C", 3.7);
                Dot(d, 50, 41, 11, 8, "#FFE8B6");
                Eye(d, 38, 33, 3); Eye(d, 62, 33, 3);
                Dot(d, 50, 38, 4, 3, Edge);
                Line(d, "M50 39 V43 M46 43 Q49 47 50 43 Q52 47 54 43", Edge, 2.3);
                Dot(d, 31, 40, 4.5, 2.8, Pink); Dot(d, 69, 40, 4.5, 2.8, Pink);
                Line(d, "M28 56 L32 58 M43 59 L46 57 M59 57 L62 59 M72 55 L74 54", Snow, 2.6);
            }

            static void Sushi(DrawingContext d)
            {
                Ball(d, 50, 84, 46, 10, "#B5D7FF", 3);
                Sil(d, "M29 54 Q23 29 40 20 Q53 26 48 45 Q64 20 77 21 Q85 42 62 59Z", "#6DCB70", 3.1);
                Line(d, "M38 29 L42 45 M69 29 L58 43", "#3A8A52", 3);
                Sil(d, "M13 62 Q15 48 33 48 L71 48 Q87 50 87 65 L87 74 Q85 89 70 87 Q61 92 52 87 Q43 92 35 87 Q23 90 19 82 Q10 82 13 62Z", "#FFFDF4", 3.3);
                Shape(d, "M17 75 Q24 83 35 80 Q44 85 52 80 Q62 84 74 80 Q84 79 85 71 Q85 87 70 85 Q59 90 52 85 Q42 90 35 85 Q19 89 17 75", "#F4DCB9");
                Sil(d, "M7 60 Q7 39 30 37 Q68 33 83 40 Q95 46 93 62 Q92 70 78 64 Q63 58 29 62 L15 66 Q6 68 7 60Z", "#FF7C55", 3.4);
                Line(d, "M16 60 Q18 47 34 39 M33 59 Q35 48 48 38 M53 58 Q56 45 67 39 M72 59 Q74 50 82 43", "#FFD8A9", 4.6);
                Shape(d, "M16 48 Q22 41 30 40 L24 45Z M75 44 Q86 46 88 55 L83 51Z", "#FFB495");
                Eye(d, 36, 72, 3.3); Eye(d, 64, 72, 3.3);
                Line(d, "M46 74 Q50 80 54 74");
                Dot(d, 26, 76, 5, 2.8, Pink); Dot(d, 74, 76, 5, 2.8, Pink);
            }

            static void Cookies(DrawingContext d)
            {
                Sil(d, "M26 30 H74 V36 Q85 41 85 55 V81 Q85 94 72 94 H28 Q15 94 15 81 V55 Q15 41 26 36Z", "#BAEBFA", 3.4);
                Shape(d, "M19 66 Q52 85 81 59 V80 Q81 90 70 90 H30 Q19 90 19 80Z", "#79CCE8");
                Sil(d, "M21 28 V20 Q21 15 28 15 H72 Q79 15 79 20 V28Z", "#EE6D77");
                Box(d, 16, 24, 68, 10, 5, "#FF97A4", Edge, 3);
                Ball(d, 50, 12, 9, 6, Gold, 3);
                Ball(d, 41, 68, 18, 18, "#F5AB55", 2.8);
                Dot(d, 34, 65, 3.2, 3, "#825433"); Dot(d, 42, 77, 3.4, 2.8, "#825433");
                Dot(d, 45, 60, 2.8, 2.6, "#825433"); Dot(d, 51, 70, 2.8, 2.3, "#825433");
                Ball(d, 67, 76, 12, 11, "#EB9555", 2.6);
                Dot(d, 66, 78, 3, 3, "#825433");
                Star(d, 59, 58, 18, "#FFD64A", 17);
                Line(d, "M54 55 L58 60 L64 55", "#E7963A", 3);
                Line(d, "M24 52 Q24 45 32 43 M23 57 V62 M28 29 H45", Snow, 3.6);
                Glint(d, 76, 48, 6);
            }

            static void Toadstool(DrawingContext d)
            {
                Sil(d, "M27 41 H73 Q72 65 81 82 Q87 94 73 94 H27 Q13 94 19 82 Q28 65 27 41Z", "#FFE5A0");
                Shape(d, "M29 42 H72 L74 65 Q53 54 26 66Z", "#F7BA79");
                Sil(d, "M64 32 L68 11 L79 13 L76 38Z", "#6CBFD6", 3.1);
                Box(d, 63, 7, 21, 9, 3, "#98ECE5", Edge, 2.9);
                Sil(d, "M7 46 Q14 11 47 12 Q76 10 92 43 Q99 55 82 56 Q67 57 58 52 Q46 49 34 55 Q19 61 10 55 Q5 52 7 46Z", Red);
                Shape(d, "M9 47 Q21 53 36 48 Q46 43 59 47 Q76 53 91 45 Q98 56 80 54 Q66 55 57 50 Q43 47 35 53 Q7 62 9 47Z", "#C23953");
                Dot(d, 29, 36, 9, 7, Snow); Dot(d, 50, 22, 6.3, 5, Snow);
                Dot(d, 71, 37, 8, 8, Snow); Dot(d, 48, 41, 3.6, 3.6, Snow);
                Sil(d, "M36 94 V75 Q36 59 50 59 Q64 59 64 75 V94Z", "#76CBB9", 3.1);
                Line(d, "M45 66 L45 91 M54 65 V90", "#389889", 2.5);
                Ball(d, 56, 81, 3.5, 3.5, Gold, 2.3);
                Sil(d, "M7 93 Q2 75 15 81 Q24 66 29 83 Q38 82 32 93Z", "#7AC96D", 2.9);
                Sil(d, "M69 93 Q63 81 76 81 Q84 69 87 84 Q101 83 94 93Z", "#7AC96D", 2.9);
                Dot(d, 19, 85, 3.5, 3.5, Gold); Dot(d, 83, 84, 3.5, 3.5, Pink);
            }

            static void Globe(DrawingContext d)
            {
                Ball(d, 50, 44, 37, 37, "#B9DDFB");
                Dot(d, 50, 45, 32, 31, "#8E87E6");
                Shape(d, "M20 48 Q51 77 82 44 Q82 75 50 76 Q22 74 20 48Z", "#625BC1");
                Sil(d, "M50 22 C32 20 23 33 28 49 C34 68 60 68 68 48 C51 54 37 34 50 22Z", "#FFDE69", 3);
                Shape(d, "M32 44 Q39 60 61 54 Q44 69 32 44Z", "#F8AA37");
                Line(d, "M36 40 Q38 44 41 41", Edge, 2.1);
                Dot(d, 38, 47, 3.3, 2.3, Pink);
                Star(d, 63, 32, 10.5, "#FFF19A", 16);
                Glint(d, 58, 17, 5); Glint(d, 74, 50, 5);
                Dot(d, 23, 42, 2, 2, Snow); Dot(d, 52, 34, 1.8, 1.8, Snow);
                Shape(d, "M24 61 Q27 58 32 63 Q38 59 44 65 Q55 58 62 64 Q72 58 78 61 Q72 77 49 78 Q32 77 24 61Z", Snow);
                Line(d, "M22 32 Q24 23 35 18", "#E2FFFF", 4);
                Sil(d, "M23 75 H77 Q84 78 86 89 Q86 94 80 94 H20 Q14 94 14 89 Q16 78 23 75Z", Grape);
                Box(d, 21, 71, 58, 9, 4, "#DDBAFF", Edge, 3);
                Line(d, "M25 87 H38 M62 87 H75", "#775AC6", 3.7);
                Star(d, 50, 85, 7, Gold);
            }

            static void Firefly(DrawingContext d)
            {
                Box(d, 37, 8, 26, 21, 5, "#DB9250", Edge, 3);
                Line(d, "M44 13 V18 M52 15 V17", "#A95730", 2.5);
                Sil(d, "M34 25 H66 V40 C103 65 82 94 65 94 H35 C16 94 -2 65 34 40Z", "#B3F4DA", 3.4);
                Shape(d, "M16 65 Q54 83 84 60 Q88 90 64 91 H34 Q16 88 16 65Z", "#53C7AF");
                Box(d, 29, 20, 42, 11, 5, "#6EDAD1", Edge, 3);
                Line(d, "M34 35 Q50 39 66 35", Edge, 7);
                Line(d, "M34 35 Q50 39 66 35", Gold, 3.6);
                Sil(d, "M65 35 Q69 15 86 16 Q90 31 65 35Z", "#82D361", 2.8);
                Sil(d, "M65 35 Q83 27 91 44 Q77 50 65 35Z", "#59B85C", 2.8);
                Dot(d, 50, 66, 22, 21, "#91F1E589");
                Sil(d, "M48 59 C36 37 21 56 39 62 Q24 71 44 74Z", "#F9FFFD", 2.7);
                Sil(d, "M52 59 C64 37 79 56 61 62 Q76 71 56 74Z", "#F9FFFD", 2.7);
                Ball(d, 50, 69, 10, 12, "#FFE658", 3);
                Ball(d, 50, 56, 7, 7, Edge, 2);
                Line(d, "M45 67 H55", "#E99123", 2.3);
                Dot(d, 48, 54, 1.8, 1.8, Snow);
                Glint(d, 29, 77, 6.7, Snow); Glint(d, 71, 80, 5.5, "#FFEF99");
                Line(d, "M20 62 L24 55 M37 25 H49", Snow, 3);
            }

            static void Coach(DrawingContext d)
            {
                Line(d, "M74 72 C95 79 98 54 88 54 Q81 55 85 61 M13 70 Q5 68 5 61", Edge, 5.4);
                Line(d, "M74 72 C95 79 98 54 88 54 Q81 55 85 61 M13 70 Q5 68 5 61", Gold, 2.4);
                Sil(d, "M47 33 C28 18 44 1 57 10 Q63 16 56 20 Q49 14 48 22 Q68 14 75 25 Q65 37 47 33Z", "#79CF71", 3.1);
                Ball(d, 31, 51, 20, 24, "#FF9F3E", 3.1);
                Ball(d, 64, 51, 20, 24, "#FF9F3E", 3.1);
                Ball(d, 47, 50, 24, 29, "#FFBD4E", 3.2);
                Sil(d, "M33 74 V48 Q33 33 47 33 Q61 33 61 48 V74Z", "#9B81E4", 3);
                Shape(d, "M36 54 V47 Q36 36 47 36 Q58 36 58 47 V54Z", "#D4F4FF");
                Shape(d, "M36 41 Q40 48 46 48 L36 54Z M58 41 Q54 48 48 48 L58 54Z", Pink);
                Line(d, "M35 55 H59 M47 36 V54", Edge, 2.8);
                Dot(d, 54, 62, 2.6, 2.6, Gold);
                Box(d, 16, 70, 64, 9, 4, "#FFCF49", Edge, 3);
                for (int i = 0; i < 2; ++i)
                {
                    Place(d, 25 + i * 44, 82, 1);
                    Ball(d, 0, 0, 12, 12, "#FFE081", 3);
                    Line(d, "M-7 -7 L7 7 M-7 7 L7 -7 M-10 0 H10 M0 -10 V10", "#AF6624", 2.4);
                    Ball(d, 0, 0, 4.5, 4.5, Pink, 2.2);
                    d.Pop();
                }
                Glint(d, 19, 48, 5);
                Star(d, 82, 16, 7, Gold, 12);
            }

            static void Castle(DrawingContext d)
            {
                Line(d, "M50 26 V7", Edge, 3.6);
                Sil(d, "M50 6 L69 10 L50 17Z", Red, 2.6);
                Box(d, 34, 32, 32, 50, 4, "#FFB8D5", Edge, 3.1);
                Sil(d, "M31 36 L48 16 Q50 13 52 16 L69 36Z", "#8E80EE", 3);
                Line(d, "M44 30 L49 24", "#DCD7FF", 3);
                Ball(d, 50, 47, 6, 6, "#FFF1A4", 2.8);
                for (int side = 0; side < 2; ++side)
                {
                    Place(d, 20 + 60 * side, 0, 1);
                    Box(d, -10, 48, 20, 35, 2, "#FFE588", Edge, 3);
                    Sil(d, "M-14 50 L-2 28 Q0 25 2 28 L14 50Z", "#67DBC9", 3);
                    Ball(d, 0, 26, 3.5, 3.5, Gold, 2.3);
                    Box(d, -3.3, 57, 6.6, 12, 3.3, "#6557AD", Edge, 2);
                    d.Pop();
                }
                Sil(d, "M24 81 V53 H35 V59 H44 V53 H56 V59 H65 V53 H76 V81Z", "#D7B7FB", 3.1);
                Sil(d, "M40 84 V76 Q40 65 50 65 Q60 65 60 76 V84Z", "#7457BE", 2.7);
                Sil(d, "M13 94 Q-1 94 5 83 Q7 77 15 79 Q19 69 30 75 Q43 76 43 86 Q51 79 60 84 Q64 71 77 74 Q86 73 87 82 Q98 78 96 90 Q95 95 85 94Z", Snow, 3.1);
                Shape(d, "M8 88 Q14 93 24 88 Q35 92 44 89 Q62 93 76 88 Q88 92 94 88 Q95 92 86 92 H14Z", "#B4E7FF");
                Glint(d, 22, 14, 8, Gold);
            }

            static void Treasure(DrawingContext d)
            {
                Sil(d, "M17 52 L12 34 Q9 21 22 18 L69 10 Q84 8 86 22 L89 46Z", "#AD5E36");
                Sil(d, "M23 48 L20 34 Q18 27 26 25 L69 18 Q78 17 79 27 L81 42Z", "#673D32", 2.8);
                Sil(d, "M31 17 L41 15 L42 22 L32 24Z M62 12 L72 10 L73 17 L63 19Z", Gold, 2.4);
                Ball(d, 27, 47, 11, 11, Gold, 2.8);
                Ball(d, 42, 42, 11, 11, "#FFDF62", 2.8);
                Ball(d, 71, 44, 11, 11, Gold, 2.8);
                Ball(d, 56, 51, 13, 11, Gold, 2.8);
                Sil(d, "M44 39 L51 28 H68 L74 38 L59 55Z", Aqua, 3);
                Line(d, "M45 39 L73 38 M53 38 L57 29 M64 38 L61 29 M54 40 L59 51 L64 39", "#247F72", 2.2);
                Sil(d, "M10 52 H90 L86 87 Q85 94 77 94 H23 Q15 94 14 87Z", "#D47743");
                Line(d, "M16 72 H84 M19 82 H81", "#974528", 3);
                Box(d, 7, 50, 86, 12, 4, Gold, Edge, 3.2);
                Sil(d, "M19 62 H29 L32 93 H22Z M71 62 H81 L78 93 H68Z", "#F5B944", 2.6);
                Box(d, 39, 55, 22, 24, 5, "#FFE06B", Edge, 3.1);
                Dot(d, 50, 65, 4, 4, Edge);
                Line(d, "M50 67 V72", Edge, 4.4);
                Line(d, "M13 55 H28 M67 55 H83", "#FFEC9E", 3.2);
                Glint(d, 92, 30, 6, Gold); Glint(d, 8, 17, 6, Gold);
            }

            static void Capybara(DrawingContext d)
            {
                Box(d, 8, 61, 84, 33, 11, "#C88044", Edge, 3.2);
                Line(d, "M22 68 L25 92 M39 71 L40 92 M61 71 L60 92 M78 68 L75 92", "#8E542F", 3);
                Ball(d, 50, 63, 45, 11, "#A9EEDC", 3.3);
                Ball(d, 25, 33, 8, 8, "#A0623D", 3);
                Ball(d, 75, 33, 8, 8, "#A0623D", 3);
                Sil(d, "M18 63 Q17 40 30 31 Q48 20 69 31 Q82 39 82 63 Q77 72 50 71 Q24 71 18 63Z", "#C58A55");
                Shape(d, "M21 59 Q48 68 79 59 Q81 70 50 69 Q19 71 21 59Z", "#A36B44");
                Dot(d, 50, 56, 15, 12, "#875436");
                Line(d, "M26 47 Q31 52 36 47 M64 47 Q69 52 74 47 M46 51 L49 54 L54 51 M50 53 V59 M45 61 H55", Edge, 2.8);
                Dot(d, 29, 55, 5.5, 3, "#FB9780"); Dot(d, 71, 55, 5.5, 3, "#FB9780");
                Ball(d, 50, 22, 14, 10.5, Mango, 2.9);
                Sil(d, "M50 13 Q47 4 34 7 Q36 17 50 13Z", "#80CA57", 2.6);
                Line(d, "M43 20 L46 18", "#FFE68B", 3.3);
                Box(d, 10, 76, 80, 8, 3, Gold, Edge, 2.6);
                Ball(d, 15, 42, 5, 5, "#C5F9FF", 2.3);
                Ball(d, 84, 22, 4, 4, "#C5F9FF", 2.1);
                Line(d, "M14 64 L18 65 M80 65 L86 63", Snow, 2.8);
            }

            static void Frog(DrawingContext d)
            {
                Sil(d, "M61 92 C38 100 2 88 6 77 C9 64 88 60 94 76 Q96 84 78 89 L55 81Z", "#3CB696", 3.1);
                Line(d, "M19 83 L36 80 M51 91 L46 85 M76 79 L85 77", "#AFEE9D", 2.6);
                Ball(d, 25, 68, 15, 14, "#72C45E", 3.1);
                Ball(d, 73, 68, 15, 14, "#72C45E", 3.1);
                Ball(d, 49, 62, 26, 21, "#9BDD66", 3);
                Dot(d, 49, 69, 18, 13, "#FFF0BA");
                Sil(d, "M17 46 Q17 36 23 32 Q21 14 36 14 Q46 14 49 24 Q55 12 67 15 Q80 17 76 34 Q84 40 81 48 C78 67 21 69 17 46Z", "#9CDD63");
                Dot(d, 36, 30, 9, 10, Snow); Dot(d, 63, 30, 9, 10, Snow);
                Eye(d, 37, 30, 4.9); Eye(d, 62, 30, 4.9);
                Sil(d, "M37 46 Q49 50 61 46 Q57 57 49 57 Q41 57 37 46Z", "#FF8390", 2.5);
                Dot(d, 28, 46, 6, 3.4, Pink); Dot(d, 71, 46, 6, 3.4, Pink);
                Sil(d, "M30 62 Q26 71 29 76 C21 83 42 89 42 79 L41 69 M68 62 Q73 73 68 76 C77 83 55 89 56 79 L57 69", "#91D658", 2.7);
                Sil(d, "M74 77 Q66 65 77 67 Q77 52 85 64 Q99 59 92 72 Q99 83 85 82 Q76 90 74 77Z", Pink, 2.4);
                Dot(d, 83, 73, 5, 5, Gold);
            }

            static void Hamster(DrawingContext d)
            {
                Ball(d, 33, 87, 13, 7, "#F4B79A", 2.9);
                Ball(d, 67, 87, 13, 7, "#F4B79A", 2.9);
                Ball(d, 26, 27, 13, 13, "#E3A052", 3.2);
                Ball(d, 74, 27, 13, 13, "#E3A052", 3.2);
                Dot(d, 26, 27, 8, 8, "#FFACAC"); Dot(d, 74, 27, 8, 8, "#FFACAC");
                Sil(d, "M14 47 Q16 20 50 20 Q84 20 86 47 Q98 59 84 71 Q80 90 50 90 Q20 90 16 71 Q2 59 14 47Z", "#FFB955");
                Shape(d, "M43 22 Q51 32 43 47 Q37 51 31 51 Q9 48 14 65 Q20 74 27 74 Q30 87 50 87 Q71 87 74 74 Q89 72 88 59 Q85 49 69 51 Q57 50 56 42 Q53 32 58 22Z", "#FFF1DB");
                Eye(d, 33, 43, 4.7); Eye(d, 67, 43, 4.7);
                Dot(d, 23, 55, 6, 3.5, "#FF9A96"); Dot(d, 77, 55, 6, 3.5, "#FF9A96");
                Shape(d, "M45 45 Q50 42 55 45 L50 50Z", Edge);
                Line(d, "M44 51 Q47 56 50 51 Q53 56 56 51", Edge, 2.4);
                Sil(d, "M31 68 L52 56 L70 67 V82 L32 85Z", Gold, 2.9);
                Shape(d, "M35 68 L52 58 L67 67 L51 71Z", "#FFEC84");
                Line(d, "M33 69 L51 72 L69 68 M51 72 V82", "#D78928", 2.5);
                Dot(d, 45, 76, 3.1, 3.1, "#DC8132"); Dot(d, 57, 65, 2.7, 2.2, "#E99B34");
                Ball(d, 29, 70, 8, 7, "#FFE6D8", 2.9); Ball(d, 71, 70, 8, 7, "#FFE6D8", 2.9);
            }

            static void Penguin(DrawingContext d)
            {
                Ball(d, 34, 88, 15, 6, Mango, 2.9); Ball(d, 66, 88, 15, 6, Mango, 2.9);
                Sil(d, "M24 51 Q4 57 8 75 Q15 82 29 67Z M76 51 Q96 57 92 75 Q85 82 71 67Z", "#4985B4", 3.1);
                Sil(d, "M21 42 Q20 22 40 16 Q39 6 48 13 Q55 4 58 16 Q80 21 79 42 L82 68 C82 95 18 95 18 68Z", "#437FAD");
                Shape(d, "M24 41 Q28 20 50 31 Q70 20 76 41 L77 68 Q79 84 50 85 Q21 84 23 68Z", "#F6FBFB");
                Eye(d, 37, 39, 3.9); Eye(d, 63, 39, 3.9);
                Dot(d, 29, 47, 4.8, 2.8, Pink); Dot(d, 71, 47, 4.8, 2.8, Pink);
                Sil(d, "M42 45 Q50 36 58 45 Q50 54 42 45Z", Gold, 2.3);
                Sil(d, "M56 56 L72 56 L79 78 L63 82Z", Red, 2.9);
                Line(d, "M64 71 L74 68 M66 77 L76 74", "#FFE2A2", 3.5);
                Sil(d, "M20 49 Q49 58 80 49 Q86 55 80 63 Q50 71 20 63 Q14 55 20 49Z", Red, 3);
                Line(d, "M29 54 L27 62 M45 56 L43 64 M61 55 L59 64 M75 53 L73 62", "#FFDF91", 3.4);
                Line(d, "M13 20 V36 M6 24 L20 32 M6 32 L20 24 M85 11 V23 M80 14 L90 20 M80 20 L90 14", "#64C8EE", 3.5);
            }

            static void Crab(DrawingContext d)
            {
                Line(d, "M29 65 Q12 67 11 77 M31 74 Q16 76 18 87 M37 80 L30 94 M71 65 Q88 67 89 77 M69 74 Q84 76 82 87 M63 80 L70 94 M26 63 L16 43 M74 63 L84 43", Edge, 8);
                Line(d, "M29 65 Q12 67 11 77 M31 74 Q16 76 18 87 M37 80 L30 94 M71 65 Q88 67 89 77 M69 74 Q84 76 82 87 M63 80 L70 94 M26 63 L16 43 M74 63 L84 43", Mango, 3.6);
                Sil(d, "M16 48 Q-4 41 9 19 Q10 15 14 22 L19 31 L27 22 Q31 17 33 25 Q38 47 16 48Z M84 48 Q104 41 91 19 Q90 15 86 22 L81 31 L73 22 Q69 17 67 25 Q62 47 84 48Z", "#FF6F59", 3.4);
                Line(d, "M11 32 Q10 38 16 41 M89 32 Q90 38 84 41", "#FFB783", 3.6);
                Ball(d, 50, 64, 34, 23, "#FF784E");
                Shape(d, "M19 67 Q52 86 81 67 Q79 83 50 85 Q25 83 19 67Z", "#FFAD6A");
                Ball(d, 36, 44, 9, 11, Snow, 3); Ball(d, 64, 44, 9, 11, Snow, 3);
                Eye(d, 37, 43, 4); Eye(d, 63, 43, 4);
                Dot(d, 31, 63, 6, 3.8, "#DB4054"); Dot(d, 69, 63, 6, 3.8, "#DB4054");
                Sil(d, "M42 61 Q50 65 58 61 Q55 78 42 61Z", "#FFE2B8", 2.7);
                Star(d, 50, 19, 10.2, "#FFCD4C", -14);
            }

            static void Panda(DrawingContext d)
            {
                Ball(d, 51, 70, 29, 23, Edge, 3);
                Dot(d, 51, 73, 19, 17, Snow);
                Ball(d, 25, 83, 13, 11, "#3B555A", 3);
                Ball(d, 75, 83, 13, 11, "#3B555A", 3);
                Dot(d, 24, 84, 6, 5, "#FFABB1"); Dot(d, 76, 84, 6, 5, "#FFABB1");
                Ball(d, 25, 24, 13, 13, "#344D52", 3.3);
                Ball(d, 75, 24, 13, 13, "#344D52", 3.3);
                Ball(d, 50, 40, 34, 26, Snow);
                Shape(d, "M27 39 Q33 26 42 36 Q47 44 37 49 Q23 54 27 39 M73 39 Q67 26 58 36 Q53 44 63 49 Q77 54 73 39", "#30494D");
                Dot(d, 36, 40, 2.8, 2.8, Snow); Dot(d, 64, 40, 2.8, 2.8, Snow);
                Dot(d, 50, 47, 4.2, 3.3, Edge);
                Line(d, "M50 48 L50 53 M44 53 Q47 58 50 53 Q53 58 56 53", Edge, 2.6);
                Dot(d, 29, 52, 5, 3, Pink); Dot(d, 71, 52, 5, 3, Pink);
                Sil(d, "M28 75 Q48 65 76 62 L79 72 Q47 77 32 85Z", "#A3D346", 2.9);
                Line(d, "M42 71 L45 79 M57 67 L60 75 M72 64 L75 72", "#548836", 2.9);
                Sil(d, "M74 64 Q77 47 92 47 Q94 60 74 64Z M76 65 Q93 57 95 72 Q84 76 76 65Z", "#72C84C", 2.8);
                Ball(d, 32, 72, 9, 8, "#39575D", 3); Ball(d, 64, 68, 9, 8, "#39575D", 3);
            }

            static void Teddy(DrawingContext d)
            {
                Ball(d, 50, 69, 26, 24, "#C17F4C");
                Dot(d, 50, 73, 16, 16, "#FFD397");
                Ball(d, 23, 65, 12, 13, "#D39658", 3);
                Ball(d, 77, 65, 12, 13, "#D39658", 3);
                Ball(d, 24, 24, 14, 14, "#D39658", 3.3); Ball(d, 76, 24, 14, 14, "#D39658", 3.3);
                Dot(d, 24, 24, 8.6, 8.6, "#FFE1AC"); Dot(d, 76, 24, 8.6, 8.6, "#FFE1AC");
                Ball(d, 50, 38, 31, 25, "#EBA761");
                Shape(d, "M23 42 Q50 61 77 42 Q73 62 50 61 Q27 60 23 42", "#CF864F");
                Dot(d, 50, 46, 14, 11, "#FFE3B4");
                Eye(d, 36, 35, 3.8); Eye(d, 64, 35, 3.8);
                Dot(d, 50, 42, 5.8, 4, Edge);
                Line(d, "M50 43 V49 M45 49 Q50 54 55 49", Edge, 2.4);
                Line(d, "M49 16 L49 28 M45 19 L53 19 M45 25 L53 25", "#9A593C", 2);
                Ball(d, 27, 81, 14, 13, "#DF9D5D", 3.2);
                Ball(d, 73, 81, 14, 13, "#DF9D5D", 3.2);
                Dot(d, 27, 81, 8, 8, "#FFE7B9"); Dot(d, 73, 81, 8, 8, "#FFE7B9");
                Line(d, "M23 77 L31 85 M23 85 L31 77 M69 77 L77 85 M69 85 L77 77", "#AE6F47", 2.7);
                Sil(d, "M48 63 Q31 50 32 66 Q32 79 49 69 Q67 79 68 66 Q69 50 52 63Z", "#55C8E8", 2.9);
                Ball(d, 50, 66, 5.5, 5.5, "#98EFFA", 2.5);
            }

            static void Rabbit(DrawingContext d)
            {
                Sil(d, "M28 40 Q9 9 23 6 Q35 2 41 33Z", Snow);
                Sil(d, "M54 32 Q59 7 79 11 Q99 13 83 38 Q77 47 72 37 L70 26 L67 37Z", Snow);
                Shape(d, "M29 35 Q16 10 24 11 Q30 11 36 32Z M64 29 Q73 13 80 17 Q85 20 79 31 Q76 17 64 29Z", "#FFB5C8");
                Ball(d, 48, 73, 26, 21, "#FFF7F2", 3.3);
                Ball(d, 28, 85, 12, 9, Snow, 3); Ball(d, 64, 85, 12, 9, Snow, 3);
                Ball(d, 46, 48, 33, 24, Snow, 3.4);
                Eye(d, 33, 45, 3.7); Eye(d, 59, 45, 3.7);
                Dot(d, 46, 50, 4, 3, "#E6858D");
                Line(d, "M46 52 V55 M40 55 Q43 59 46 55 Q49 59 52 55", Edge, 2.5);
                Dot(d, 25, 54, 6, 3.5, Pink); Dot(d, 66, 54, 6, 3.5, Pink);
                Sil(d, "M68 66 Q63 54 74 53 Q73 39 83 47 Q92 41 91 53 Q102 64 78 70Z", "#67C263", 2.9);
                Sil(d, "M35 83 Q47 67 65 59 Q81 53 82 70 Q79 88 39 89 Q30 89 35 83Z", Mango, 3);
                Line(d, "M62 63 L67 69 M49 71 L54 76 M62 85 L61 80", "#BC542E", 2.7);
                Ball(d, 31, 69, 9, 8, Snow, 3); Ball(d, 75, 74, 9, 8, Snow, 3);
                Line(d, "M25 87 V91 M31 87 V91", "#EEACC0", 2.4);
            }

            static void Dino(DrawingContext d)
            {
                Sil(d, "M35 31 Q26 24 35 15 Q38 12 44 19 Q41 6 51 7 Q60 7 60 19 Q71 8 76 21 L73 30 Q88 27 84 40 L75 46 Q87 49 84 58 L74 63Z", Mango, 3);
                Sil(d, "M24 40 Q24 19 48 17 Q74 16 74 42 L74 66 Q71 81 40 77 L35 58 Q14 57 15 46 Q14 39 24 40Z", "#65D7AE", 3.4);
                Shape(d, "M19 44 Q31 37 46 44 Q56 53 54 68 L38 68 L36 55 Q18 55 19 44Z", "#FFF4AA");
                Eye(d, 39, 32, 4.1); Eye(d, 61, 35, 4.1);
                Dot(d, 27, 44, 2.3, 2.3, Edge); Dot(d, 37, 44, 2.3, 2.3, Edge);
                Dot(d, 60, 47, 6, 3.4, Pink);
                Line(d, "M41 52 Q47 54 50 49", Edge, 2.6);
                Sil(d, "M13 55 L31 68 L44 56 L55 69 L69 56 L77 67 L89 57 Q84 94 51 94 Q17 94 13 55Z", "#FFF1D3", 3.3);
                Shape(d, "M20 73 Q54 99 83 72 Q75 93 51 92 Q28 92 20 73Z", "#EFC580");
                Dot(d, 34, 78, 5, 4, "#D9A06D"); Dot(d, 60, 82, 7, 5, "#E2AB71"); Dot(d, 74, 72, 3.3, 3.3, "#D9A06D");
                Ball(d, 32, 62, 8, 6, Aqua, 2.9); Ball(d, 69, 61, 8, 6, Aqua, 2.9);
                Star(d, 16, 24, 7.7, Gold, -17);
            }

            static void Robot(DrawingContext d)
            {
                Line(d, "M50 24 V12", Edge, 4.7);
                Ball(d, 50, 11, 6.5, 6.5, Pink, 2.9);
                Box(d, 24, 77, 19, 17, 6, "#657BD9", Edge, 3.3);
                Box(d, 57, 77, 19, 17, 6, "#657BD9", Edge, 3.3);
                Line(d, "M29 67 H16 L13 77 M71 67 H84 L87 77", Edge, 8);
                Line(d, "M29 67 H16 L13 77 M71 67 H84 L87 77", "#99C1F9", 3.2);
                Ball(d, 13, 78, 7.8, 8, Gold, 3); Ball(d, 87, 78, 7.8, 8, Gold, 3);
                Box(d, 26, 56, 48, 28, 8, "#ABB6FF", Edge, 3.2);
                Box(d, 6, 32, 88, 18, 7, Gold, Edge, 3.2);
                Box(d, 14, 19, 72, 42, 13, "#8992F8", Edge, 3.6);
                Box(d, 21, 26, 58, 28, 10, "#1A4359", Edge, 2.8);
                Box(d, 31, 32, 8, 13, 4, "#99FFF2"); Box(d, 61, 32, 8, 13, 4, "#99FFF2");
                Line(d, "M45 43 Q50 50 55 43", "#9DFFF1", 3.2);
                Sil(d, "M43 79 Q30 72 36 66 Q39 64 43 68 Q49 62 52 68 Q55 73 43 79Z", Red, 2.3);
                Line(d, "M59 68 H66 M59 74 H66", Edge, 2.9);
                Line(d, "M30 88 H36 M64 88 H70", "#C0CEFF", 2.9);
            }

            static void SpaceCat(DrawingContext d)
            {
                Box(d, 18, 49, 64, 30, 6, "#58C4E0", Edge, 3);
                Line(d, "M34 65 L13 56 M67 64 L83 75", Edge, 15);
                Line(d, "M34 65 L13 56 M67 64 L83 75", Snow, 9);
                Ball(d, 13, 56, 8.5, 8.5, Red, 3); Ball(d, 83, 75, 8.5, 8.5, Red, 3);
                Box(d, 29, 56, 42, 30, 9, Snow, Edge, 3.3);
                Box(d, 25, 82, 22, 12, 5, "#79D3ED", Edge, 3.1);
                Box(d, 53, 82, 22, 12, 5, "#79D3ED", Edge, 3.1);
                Box(d, 40, 69, 20, 10, 2, "#244967", Edge, 2);
                Dot(d, 46, 74, 2.7, 2.7, Red); Dot(d, 54, 74, 2.7, 2.7, Aqua);
                Ball(d, 50, 37, 33, 29, Snow, 3.6);
                Ball(d, 50, 37, 27.5, 23.5, "#344B73", 2.6);
                Sil(d, "M33 39 L32 25 Q34 20 43 30 Q50 28 57 30 Q67 20 68 25 L67 39 Q77 56 50 58 Q23 56 33 39Z", "#FAB45C", 2.8);
                Shape(d, "M34 48 Q49 39 66 48 Q63 57 50 56 Q38 56 34 48", "#FFEED3");
                Line(d, "M46 33 L46 35 M52 32 V36 M57 33 V35", "#C0622B", 2.6);
                Eye(d, 41, 41, 3.1); Eye(d, 59, 41, 3.1);
                Line(d, "M46 48 Q48 51 50 48 Q52 51 54 48", Edge, 2.4);
                Line(d, "M27 32 Q29 23 40 20", "#A4F4FF", 3.4);
                Star(d, 84, 18, 9.5, Gold, 17);
            }

            static void Train(DrawingContext d)
            {
                Sil(d, "M23 34 Q12 32 16 24 Q6 19 14 11 Q21 4 31 11 Q43 4 50 12 Q57 24 41 23 Q37 37 23 34Z", "#D5F4F5", 3.2);
                Box(d, 21, 35, 15, 24, 3, "#DB5A4D", Edge, 2.9);
                Box(d, 15, 31, 27, 10, 4, Gold, Edge, 2.9);
                Sil(d, "M12 71 V58 Q12 48 24 48 H61 V76 H12Z", "#FA6E5D", 3.1);
                Line(d, "M21 53 H41", "#FFB287", 3.4);
                Line(d, "M26 50 V72 M33 50 V72", "#B03B36", 2.5);
                Box(d, 50, 29, 36, 48, 5, "#6FBEED", Edge, 3.2);
                Box(d, 44, 22, 48, 11, 4, "#F56860", Edge, 3.2);
                Box(d, 58, 40, 20, 18, 3, "#D7F9F5", Edge, 2.8);
                Line(d, "M62 50 L68 44 M69 54 L75 48", Snow, 3);
                Star(d, 44, 61, 8, Gold, 12);
                Sil(d, "M15 71 H91 V82 H20 L6 87 L6 81Z", Gold, 3.3);
                Ball(d, 28, 84, 10, 10, "#3E6084", 3);
                Ball(d, 68, 79, 15, 15, "#3E6084", 3.3);
                Dot(d, 68, 79, 9.4, 9.4, "#92CEE3");
                Line(d, "M28 84 L68 79", Edge, 7.5);
                Line(d, "M28 84 L68 79", Snow, 3.8);
                Dot(d, 68, 79, 3.4, 3.4, Red);
            }

            static void Pencils(DrawingContext d)
            {
                Sil(d, "M24 57 L9 18 L26 12 L40 53Z", "#77BFFA", 3.1);
                Line(d, "M14 24 L22 21 M18 32 L24 30 M20 40 L29 37", "#2B638D", 2.7);
                Sil(d, "M51 55 L62 13 Q63 9 69 10 L76 12 Q80 14 78 20 L68 57Z", Gold, 3.2);
                Sil(d, "M61 19 L63 12 Q65 8 70 10 L75 11 Q80 13 78 20 L77 23Z", Pink, 2.9);
                Line(d, "M61 25 L75 29 M59 31 L73 35", "#B77535", 2.4);
                Sil(d, "M62 58 L82 23 Q86 16 93 22 Q97 25 92 32 L75 61Z", "#B293FD", 3);
                Sil(d, "M33 57 L31 23 L39 6 L49 22 L51 57Z", "#FC7180", 3.1);
                Sil(d, "M31 23 L39 6 L49 22 L45 25 L41 22 L36 25Z", "#FFE29D", 2.6);
                Shape(d, "M39 6 L44 14 H35Z", Edge);
                Line(d, "M37 31 L38 46", "#FFC0AF", 3.1);
                Sil(d, "M17 49 H83 L76 86 Q75 94 66 94 H34 Q25 94 24 86Z", Aqua);
                Shape(d, "M24 60 L79 59 L77 68 H24Z M26 79 Q51 90 75 79 Q77 92 65 92 H35 Q26 92 26 79Z", "#39B89F");
                Box(d, 14, 45, 72, 13, 5, "#9BF2D5", Edge, 3.3);
                Star(d, 50, 75, 13.5, Gold, -12);
                Line(d, "M22 51 H40 M30 67 L32 78", "#D3FFF1", 3.6);
            }

            static void Cactus(DrawingContext d)
            {
                Sil(d, "M36 67 V57 Q12 57 12 37 Q12 27 20 27 Q28 27 28 37 Q28 43 35 43 V30 Q35 13 50 13 Q65 13 65 30 V42 Q73 42 73 32 Q73 24 81 24 Q89 24 89 34 Q89 55 65 55 V67Z", "#75CF82", 3.4);
                Line(d, "M43 60 L43 31 Q43 23 48 20 M56 61 L56 32 M18 35 Q18 51 35 51 M66 49 Q81 48 81 33", "#388C6A", 2.8);
                Line(d, "M31 26 L39 29 M32 37 L38 35 M54 40 L59 38 M46 48 L51 51 M59 52 L61 49 M10 35 L16 38 M85 32 L91 29", "#FFF1BA", 2.1);
                Sil(d, "M52 21 Q42 12 53 11 Q57 0 65 10 Q79 8 72 19 Q80 28 67 27 Q63 36 55 28 Q44 29 52 21Z", Pink, 2.6);
                Ball(d, 61, 19, 5, 5, Gold, 2.2);
                Sil(d, "M19 64 H81 L74 87 Q73 94 64 94 H36 Q27 94 26 87Z", "#FE9864");
                Shape(d, "M23 69 H77 L75 76 H25Z M28 84 Q50 92 72 84 Q70 93 62 92 H38 Q30 93 28 84Z", "#D96C50");
                Box(d, 14, 59, 72, 12, 5, "#FFBB86", Edge, 3.3);
                Eye(d, 39, 79, 2.9); Eye(d, 61, 79, 2.9);
                Line(d, "M46 81 Q50 86 54 81", Edge, 2.5);
                Dot(d, 32, 83, 4.2, 2.4, "#EE5960"); Dot(d, 68, 83, 4.2, 2.4, "#EE5960");
            }

            static void Books(DrawingContext d)
            {
                Sil(d, "M89 73 L84 83 L89 94 H19 Q8 94 8 83 Q8 73 19 73Z", "#6D95F0", 3.3);
                Shape(d, "M23 77 H85 L82 83 L85 90 H23 Q18 83 23 77Z", "#FFF6D9");
                Line(d, "M31 81 H57 M47 86 H81", "#E2BC8C", 2.2);
                Sil(d, "M15 53 H81 Q93 53 93 63 Q93 73 81 73 H15 L20 63Z", Pink, 3.3);
                Shape(d, "M20 57 H74 Q78 63 74 69 H20 L22 63Z", "#FFEBCA");
                Line(d, "M28 62 H65", "#DEB582", 2.4);
                Sil(d, "M25 54 L9 41 L14 23 Q40 18 51 32 Q63 15 89 21 L93 41 L75 54Z", Aqua, 3.3);
                Sil(d, "M50 50 Q34 36 17 38 L13 15 Q36 12 50 26 Q62 12 86 14 L89 37 Q65 37 50 50Z", "#FFF2D0", 3.3);
                Line(d, "M50 25 V48", "#B68C58", 2.7);
                Line(d, "M22 23 Q34 23 42 30 M24 30 Q32 30 41 36 M58 29 Q68 21 79 21 M59 36 Q65 31 79 29", "#CA9B67", 2.4);
                Sil(d, "M32 60 H46 V85 L39 80 L32 85Z", Red, 2.7);
                Star(d, 76, 42, 12, Gold, 17);
            }

            static void Camera(DrawingContext d)
            {
                Sil(d, "M32 45 L41 6 L85 17 L75 55Z", Snow, 3.1);
                Shape(d, "M40 32 L45 12 L79 21 L74 40Z", "#80D6EE");
                Dot(d, 69, 24, 4.7, 4.7, Gold);
                Shape(d, "M40 31 L53 20 L61 29 L65 27 L75 38 L74 41 L40 34Z", "#51BA85");
                Box(d, 16, 28, 20, 15, 5, Gold, Edge, 3.1);
                Box(d, 7, 35, 86, 59, 12, "#F67A70", Edge, 3.4);
                Shape(d, "M9 70 H91 V81 Q91 92 78 92 H22 Q9 92 9 79Z", "#E0575C");
                Shape(d, "M9 47 Q9 37 21 37 H78 Q91 37 91 47 V57 H9Z", "#FFF1D4");
                Line(d, "M9 57 H90", Edge, 3.1);
                Box(d, 16, 42, 16, 9, 3, "#5DD6D4", Edge, 2.7);
                Box(d, 69, 42, 15, 8, 2, "#FFFDFB", Edge, 2.6);
                Ball(d, 49, 64, 23, 23, Snow, 3.5);
                Ball(d, 49, 64, 16, 16, "#365075", 3.1);
                Dot(d, 49, 64, 10, 10, "#253C57");
                Dot(d, 43, 58, 5.4, 5.4, "#C1F3FB");
                Dot(d, 56, 70, 2.8, 2.8, "#98D5F2");
                Dot(d, 80, 69, 4, 4, Gold, Edge, 2.5);
                Line(d, "M17 82 H25 M74 82 H83", "#FC9E83", 3);
            }

            static void Clock(DrawingContext d)
            {
                Line(d, "M30 80 L22 91 M70 80 L78 91 M28 31 L21 22 M72 31 L79 22", Edge, 9.2);
                Line(d, "M30 80 L22 91 M70 80 L78 91", "#C8793E", 4.4);
                Sil(d, "M9 37 Q1 20 16 11 Q29 4 39 17Z M91 37 Q99 20 84 11 Q71 4 61 17Z", Gold, 3.4);
                Line(d, "M12 25 Q13 16 24 15 M88 25 Q87 16 76 15", "#FFF3AE", 3.5);
                Line(d, "M11 36 L19 41 M89 36 L81 41 M50 25 V13 M44 13 H56", Edge, 4.1);
                Ball(d, 50, 55, 35, 35, "#FFB443", 3.4);
                Ball(d, 50, 55, 28.5, 28.5, "#FFF8D9", 2.9);
                Line(d, "M50 32 V36 M50 74 V78 M26 55 H30 M70 55 H74", Edge, 3.6);
                Line(d, "M33 38 L35 40 M65 40 L67 38 M33 72 L35 70 M65 70 L67 72", "#AD7646", 2.8);
                Line(d, "M39 47 L50 55 L63 43", Edge, 4);
                Line(d, "M50 55 L60 68", Red, 2.7);
                Ball(d, 50, 55, 4.7, 4.7, Red, 2.1);
                Dot(d, 35, 61, 4, 2.7, Pink); Dot(d, 65, 61, 4, 2.7, Pink);
                Line(d, "M44 65 Q50 71 56 65", Edge, 2.7);
            }

            static void Gramophone(DrawingContext d)
            {
                Box(d, 19, 83, 17, 11, 4, "#C38343", Edge, 3);
                Box(d, 64, 83, 17, 11, 4, "#C38343", Edge, 3);
                Box(d, 13, 62, 74, 26, 6, "#63C9B3", Edge, 3.4);
                Shape(d, "M15 70 H85 V76 H15Z", "#3F9F92");
                Box(d, 9, 57, 82, 13, 5, "#96E2C6", Edge, 3.1);
                Ball(d, 46, 59, 28, 5.5, "#465064", 2.9);
                Dot(d, 46, 58, 10, 3.5, Pink);
                Line(d, "M79 58 Q89 40 68 32", Edge, 11);
                Line(d, "M79 58 Q89 40 68 32", "#F3AD3A", 5.5);
                Sil(d, "M23 8 Q58 26 73 25 L68 44 Q49 33 25 52Z", "#FFB038", 3.4);
                Sil(d, "M23 8 Q13 5 12 16 Q2 21 10 31 Q4 41 17 45 Q18 58 31 51 Q43 51 44 38 Q55 33 46 22 Q48 10 35 12 Q30 3 23 8Z", "#FFDB64", 3.2);
                Ball(d, 28, 29, 14, 16, "#DA7D30", 2.9);
                Dot(d, 31, 30, 8.3, 9.4, "#805034");
                Dot(d, 23, 23, 3.6, 4.7, "#FFBE50");
                Line(d, "M66 30 L63 38 M76 53 L61 56", Edge, 3.4);
                Box(d, 32, 73, 36, 12, 4, "#226A65", Edge, 2.7);
                Line(d, "M39 78 V81 M46 78 V81 M54 78 V81 M61 78 V81", "#A5ECD4", 2.4);
                Dot(d, 23, 78, 3.5, 3.5, Gold, Edge, 2);
                Dot(d, 77, 78, 3.5, 3.5, Gold, Edge, 2);
                Star(d, 83, 15, 9, "#FFDF73", 15);
            }

            // Day trips and miniature vehicles.
            static void Carousel(DrawingContext d)
            {
                Line(d, "M50 7 V85 M20 41 V84 M80 41 V84", Edge, 6.3);
                Line(d, "M50 7 V85 M20 41 V84 M80 41 V84", Gold, 3.4);
                Sil(d, "M50 5 L71 10 L50 16Z", Red, 2.8);
                Sil(d, "M8 34 Q22 30 44 18 Q50 15 56 18 Q78 31 92 34 V42 H8Z", "#FF7D94", 3.2);
                Shape(d, "M19 35 Q35 28 44 20 L38 35Z M61 35 L55 20 Q65 28 81 35Z", "#FFF1BB");
                Sil(d, "M8 34 H92 V40 Q84 50 75 41 Q67 51 58 41 Q50 51 42 41 Q33 51 25 41 Q16 50 8 40Z", Gold, 2.8);
                Shape(d, "M35 66 Q24 69 27 77 L39 73Z", Grape, Edge, 2.7);
                Sil(d, "M34 67 Q33 58 46 58 H56 L61 48 L67 44 L68 51 L76 56 Q78 63 68 63 L64 62 L61 69 L68 77 L61 79 L53 71 H46 L40 79 L33 77 L37 70Z", Snow, 2.8);
                Sil(d, "M54 59 Q52 52 60 48 L64 48 L58 62Z", Grape, 2.3);
                Sil(d, "M41 59 H55 Q54 69 48 69 Q41 69 41 59Z", "#FF7689", 2.3);
                Dot(d, 66, 55, 1.7, 2.1, Edge);
                Box(d, 12, 81, 76, 13, 6, "#FF8B98", Edge, 3.1);
                Line(d, "M21 87 H34 M66 87 H79", "#FFE5A1", 3);
                Star(d, 50, 86, 8, Gold);
                Glint(d, 21, 17, 7, Gold);
            }

            static void CherryCart(DrawingContext d)
            {
                Line(d, "M18 29 V68 M76 29 V68 M77 57 L85 48 H94", Edge, 5.8);
                Line(d, "M18 29 V68 M76 29 V68", "#F6CA79", 2.7);
                Sil(d, "M7 27 L21 12 H72 L87 27 V34 H7Z", "#F55B69");
                Shape(d, "M23 27 L32 14 H42 L39 27Z M56 27 L54 14 H64 L71 27Z", "#FFF2C9");
                Sil(d, "M7 27 H87 V32 Q80 44 71 35 Q63 45 55 35 Q47 45 39 35 Q31 45 23 35 Q16 44 7 34Z", "#FF8586", 2.8);
                Shape(d, "M25 29 H37 V34 Q31 41 25 34Z M57 29 H69 V34 Q63 41 57 34Z", Snow);
                Line(d, "M31 56 Q35 47 46 43 Q52 47 57 55", Edge, 2.6);
                Sil(d, "M45 45 Q52 36 63 43 Q59 51 45 45Z", "#8BD86F", 2.4);
                Ball(d, 31, 56, 9.5, 9.5, Red, 2.8); Ball(d, 57, 57, 9.5, 9.5, "#E63556", 2.8);
                Dot(d, 28, 53, 2.8, 2.8, Snow); Dot(d, 54, 54, 2.8, 2.8, Snow);
                Sil(d, "M12 60 H81 V74 Q81 83 71 83 H21 Q12 83 12 74Z", Aqua, 3.2);
                Box(d, 7, 57, 78, 8, 3, "#FFDB88", Edge, 2.7);
                for (int x = 24; x < 80; x += 45)
                {
                    Ball(d, x, 84, 10, 10, "#4E7080", 3.1);
                    Dot(d, x, 84, 4.6, 4.6, "#FFE5A3");
                }
                Sil(d, "M46 80 Q35 75 39 70 Q42 67 46 71 Q50 67 53 70 Q56 75 46 80Z", Red, 2);
            }

            static void CanvasTent(DrawingContext d)
            {
                Ball(d, 51, 87, 45, 7.5, "#97D080", 2.6);
                Sil(d, "M25 12 L10 34 H17 L6 51 H14 L5 65 H43 L33 50 H39 L30 33 H38Z", "#4BA977", 3.1);
                Shape(d, "M13 59 L24 40 L32 49 H25 L31 59Z", "#66D599");
                Line(d, "M24 59 V82", Edge, 6);
                Sil(d, "M14 85 L43 27 L71 22 L95 78 L74 86Z", "#FFA849", 3.4);
                Shape(d, "M49 30 L69 25 L92 76 L76 82Z", "#E47F37");
                Sil(d, "M13 85 L43 27 L76 85Z", "#FFDB83", 3.5);
                Sil(d, "M27 84 L44 50 L61 84Z", "#426163", 3.1);
                Shape(d, "M36 72 L44 55 L56 81 H33Z", "#2C4A50");
                Line(d, "M37 17 L49 37 M51 15 L39 35", Edge, 5.5);
                Line(d, "M38 18 L47 34 M50 16 L42 30", "#B47A43", 2.8);
                Line(d, "M18 75 L9 83 M76 77 L87 87", Edge, 2.7);
                Sil(d, "M33 83 Q33 74 44 74 Q53 74 55 83Z", "#FF8B87", 2.6);
                Ball(d, 78, 61, 6, 6.5, null, 2.5);
                Box(d, 67, 64, 22, 20, 5, "#FFE96F", Edge, 3);
                Box(d, 65, 61, 26, 7, 3, "#3D7871", Edge, 2.8);
                Box(d, 65, 81, 26, 7, 3, "#3D7871", Edge, 2.8);
                Glint(d, 78, 74, 6.2); Glint(d, 84, 16, 7.8, Gold);
            }

            static void Lighthouse(DrawingContext d)
            {
                Shape(d, "M41 31 L6 16 V43 L41 37Z M59 31 L94 16 V43 L59 37Z", "#FFE077");
                Shape(d, "M38 33 L8 26 V36Z M62 33 L92 26 V36Z", "#FFEFAB");
                Sil(d, "M25 86 L36 38 H64 L75 86Z", Snow, 3.6);
                Shape(d, "M37 43 L64 48 L66 59 L35 53Z M32 63 L69 70 L71 80 L30 74Z", Red);
                Shape(d, "M57 42 H62 L71 83 H60Z", "#35A04A43");
                Sil(d, "M40 84 V75 C40 62 59 62 59 75 V84Z", "#465E78", 2.8);
                Box(d, 44, 50, 11, 11, 5, "#80CDF0", Edge, 2.7);
                Box(d, 34, 23, 32, 19, 4, "#FFCE54", Edge, 3.1);
                Line(d, "M42 26 V39 M58 26 V39", Edge, 2.6);
                Line(d, "M49 29 V35", Snow, 3.2);
                Line(d, "M50 7 V16", Edge, 4);
                Sil(d, "M29 25 L47 12 Q50 10 53 12 L71 25Z", Red, 3.2);
                Box(d, 28, 37, 44, 8, 4, "#7299B9", Edge, 2.9);
                Sil(d, "M6 82 Q13 73 23 79 Q32 86 42 80 Q51 75 61 81 Q71 86 79 79 Q86 73 94 80 Q95 94 83 94 H18 Q7 94 6 82Z", "#53BFE8", 3.2);
                Line(d, "M13 83 Q19 80 27 86 Q33 90 44 85 M65 87 Q73 90 84 83", "#D8FFF7", 3.3);
                Line(d, "M74 56 Q80 53 84 59 Q87 54 94 55", Edge, 3);
            }

            static void Windmill(DrawingContext d)
            {
                Sil(d, "M23 91 L34 46 L51 31 L68 46 L78 91Z", "#FFD387");
                Shape(d, "M53 37 L66 47 L75 90 H62Z", "#EDA35A");
                Sil(d, "M24 50 L49 27 L76 50Z", "#F56274", 3.3);
                Box(d, 28, 60, 44, 8, 3, "#FF8D73", Edge, 2.7);
                Line(d, "M32 73 H38 M61 78 H66 M56 83 H62", "#B7693B", 2.5);
                Sil(d, "M40 93 V81 Q40 71 50 71 Q60 71 60 81 V93Z", "#397B84", 2.9);
                Sil(d, "M7 93 Q3 81 15 82 Q22 67 31 80 Q39 82 34 93Z M65 93 Q60 79 72 82 Q80 68 87 83 Q97 82 94 93Z", "#62C681", 2.7);
                Dot(d, 20, 84, 4.3, 4.3, Pink); Dot(d, 81, 85, 4.3, 4.3, Gold);
                string[] colors = { "#75DBCA", "#FF8C9C", "#A598F7", "#FFD060" };
                for (int k = 0; k < 4; ++k)
                {
                    d.PushTransform(new RotateTransform(k * 90 + 33, 50, 40));
                    Sil(d, "M48 37 L43 15 L48 4 L63 6 L60 27Z", colors[k], 2.9);
                    Line(d, "M50 39 L53 10", Edge, 2.5);
                    Line(d, "M46 16 L60 18 M48 24 L58 25", "#CCFFFFFF", 2.1);
                    d.Pop();
                }
                Ball(d, 50, 40, 8.5, 8.5, Gold, 3);
                Dot(d, 48, 38, 3.4, 3.4, Snow);
            }

            static void Camper(DrawingContext d)
            {
                Box(d, 47, 16, 31, 19, 5, "#FF9460", Edge, 3.1);
                Line(d, "M57 17 V29 M68 17 V29", "#A45332", 2.7);
                Box(d, 20, 21, 31, 12, 6, Gold, Edge, 2.9);
                Line(d, "M29 22 V30 M40 22 V30 M16 31 H84", Edge, 3);
                Sil(d, "M7 60 L16 40 Q18 32 29 32 H81 Q92 32 92 44 V76 Q92 85 82 85 H16 Q6 85 6 75Z", "#75E0C9");
                Shape(d, "M10 59 L18 41 Q21 34 29 34 H80 Q90 34 90 45 V60Z", "#FFF3CA");
                Sil(d, "M12 55 L19 41 H35 V55Z", "#99D5F5", 2.7);
                Box(d, 41, 40, 19, 15, 3, "#8FCBF0", Edge, 2.6);
                Box(d, 66, 40, 18, 15, 3, "#8FCBF0", Edge, 2.6);
                Line(d, "M21 49 L25 44 M45 50 L50 45 M71 50 L76 45", Snow, 2.7);
                Line(d, "M40 70 L40 61 H60 V78 H44 M53 66 H56", "#2C8B83", 2.5);
                Shape(d, "M8 72 Q33 81 90 69 V79 H8Z", "#39B3AA");
                Box(d, 4, 75, 92, 8, 4, "#FFF0C6", Edge, 2.9);
                Ball(d, 25, 83, 11, 11, "#436176", 3);
                Ball(d, 74, 83, 11, 11, "#436176", 3);
                Dot(d, 25, 83, 5.3, 5.3, Snow); Dot(d, 74, 83, 5.3, 5.3, Snow);
                Ball(d, 12, 65, 5.4, 5.4, Gold, 2.5);
                Box(d, 84, 61, 8, 10, 2, Red, Edge, 2.4);
                Star(d, 29, 64, 7.2, "#FFD968", -12);
            }

            // A tiny dessert bar.
            static void ShavedIce(DrawingContext d)
            {
                Line(d, "M50 71 V91", Edge, 11);
                Line(d, "M50 72 V89", "#77CBDC", 5.1);
                Ball(d, 50, 90, 21, 4.4, "#ACEEED", 2.8);
                Line(d, "M66 52 L83 19", Edge, 8.8);
                Line(d, "M66 52 L83 19", "#8AE3DA", 3.4);
                Ball(d, 83, 16, 6.6, 8, "#8AE3DA", 2.7);
                Sil(d, "M14 58 Q6 50 18 41 Q15 30 27 29 Q29 17 44 22 Q57 11 65 25 Q79 24 78 35 Q89 37 84 47 Q94 58 81 62Z", "#FFF6E8", 3.1);
                Sil(d, "M18 42 Q15 32 26 30 Q31 23 38 25 Q47 15 57 22 Q74 21 76 36 Q87 35 84 47 Q78 51 73 44 Q70 59 61 53 L60 45 Q52 42 50 47 Q46 56 38 49 L36 42 Q29 40 27 47 Q22 54 18 42Z", "#FC839F", 2.6);
                Sil(d, "M47 34 C25 29 26 7 43 12 Q50 4 58 12 Q69 19 58 29Z", "#FFB28B", 2.9);
                Sil(d, "M47 13 Q56 4 68 9 Q63 19 47 13Z", "#61CE79", 2.5);
                Line(d, "M45 14 Q52 20 48 28", "#F47864", 2.6);
                Dot(d, 38, 19, 3.3, 2.6, "#FFE9D1");
                Sil(d, "M11 58 H89 Q82 80 50 81 Q18 80 11 58Z", "#8EE7DF", 3.3);
                Shape(d, "M19 63 Q42 80 84 62 Q71 82 41 78 Q25 75 19 63", "#4CB7CA");
                Line(d, "M20 65 Q25 72 35 73 M44 75 L47 75", Snow, 3.1);
                Box(d, 8, 55, 84, 8, 4, "#D5F9F3", Edge, 2.7);
                Glint(d, 15, 19, 6.5, Gold);
            }

            static void Ramen(DrawingContext d)
            {
                Line(d, "M58 50 L85 10 M67 50 L92 20", Edge, 6.4);
                Line(d, "M58 50 L85 10 M67 50 L92 20", "#E9A362", 3.1);
                Sil(d, "M18 52 L10 23 L29 17 L39 46Z", "#416A50", 3);
                Line(d, "M16 27 L19 38 M23 24 L26 35", "#6EB874", 2.7);
                Ball(d, 50, 53, 44, 15.4, "#FFF2D1", 3.2);
                Dot(d, 50, 55, 39, 11, "#B86534");
                Line(d, "M22 51 Q26 46 33 51 Q38 56 45 50 Q52 44 58 50 M13 56 Q22 60 29 56 Q35 53 42 57 Q48 61 55 56 Q63 50 71 55 L82 57", "#FFDF7A", 3);
                Sil(d, "M43 43 Q26 25 41 13 Q55 7 65 26 L72 42 Q59 53 43 43Z", "#FF9C53", 3.1);
                Sil(d, "M49 18 Q36 16 39 8 Q44 4 50 11 Q57 4 62 12 Q65 19 49 18Z", Red, 2.5);
                Line(d, "M39 23 L54 20 M43 32 L62 27 M49 40 L66 34", "#FFE9AD", 3.4);
                Ball(d, 28, 47, 13.4, 11.4, Snow, 2.7);
                Dot(d, 28, 48, 7, 6.3, Gold);
                Dot(d, 70, 48, 5.3, 3.2, "#60CD71"); Dot(d, 78, 53, 4, 3, "#60CD71");
                Box(d, 32, 81, 36, 13, 4, "#ED706A", Edge, 3);
                Sil(d, "M7 54 Q50 69 93 54 Q85 88 50 88 Q15 88 7 54Z", "#FF846B", 3.4);
                Shape(d, "M12 61 Q51 73 88 61 L85 68 Q52 80 15 68Z", "#FFF0B2");
                Line(d, "M28 70 L35 65 M45 72 L51 67 M62 71 L68 65", "#DF5D54", 2.8);
                Line(d, "M29 78 Q49 88 74 76", "#D5514A", 3);
            }

            static void CloudCoffee(DrawingContext d)
            {
                Ball(d, 48, 87, 43, 7.4, "#82CFC7", 3);
                Sil(d, "M66 52 C98 31 105 78 73 78 L67 68 Q88 69 85 58 Q82 53 70 63Z", "#85D9C8", 3.1);
                Sil(d, "M10 47 H76 Q77 89 45 89 Q10 89 10 47Z", "#98E3CB", 3.4);
                Shape(d, "M15 64 Q25 79 48 78 Q65 78 73 57 Q70 85 45 87 Q24 87 15 64Z", "#48B4A6");
                Ball(d, 43, 47, 33, 9.6, "#FFF4CB", 3);
                Dot(d, 43, 48, 26, 6.2, "#965436");
                Sil(d, "M19 43 Q12 29 28 28 Q34 12 47 22 Q62 12 63 29 Q75 30 69 43 C64 50 50 45 45 48 Q35 45 29 48 Q22 48 19 43Z", Snow, 3);
                Eye(d, 34, 34, 2.7); Eye(d, 54, 34, 2.7);
                Line(d, "M40 38 Q44 42 48 38", Edge, 2.2);
                Dot(d, 27, 39, 4, 2, Pink); Dot(d, 61, 39, 4, 2, Pink);
                Line(d, "M21 60 Q24 69 28 71", "#D0FCF2", 3.7);
                Sil(d, "M45 80 Q28 67 37 63 Q42 60 45 66 Q51 59 56 64 Q64 70 45 80Z", "#F86676", 2.7);
                Line(d, "M34 15 Q27 12 32 6 M52 13 Q61 11 57 6", "#BE825F", 3);
                Glint(d, 80, 24, 8.4, Gold);
            }

            static void HoneyJar(DrawingContext d)
            {
                Sil(d, "M25 34 H69 L67 43 C90 58 84 94 64 94 H30 C10 94 4 58 27 43Z", Gold, 3.5);
                Shape(d, "M15 68 Q25 88 46 86 Q68 86 79 65 Q79 91 63 92 H31 Q18 92 15 68Z", "#E99228");
                Shape(d, "M16 61 Q32 54 47 59 Q64 65 78 56 L79 76 Q48 85 15 74Z", "#FFF1BD");
                Sil(d, "M19 30 H73 L79 48 Q76 55 68 50 Q62 57 57 50 Q48 57 41 50 Q33 57 26 50 Q19 53 15 47Z", "#F98779", 3);
                Line(d, "M26 34 L23 47 M39 34 L37 47 M52 34 L54 47 M65 34 L69 47 M19 42 H74", "#FFE3BB", 2.7);
                Box(d, 19, 26, 55, 9, 4, "#EBA058", Edge, 2.9);
                Sil(d, "M34 61 L47 55 L60 62 V76 L47 83 L34 76Z", "#FFB137", 2.6);
                Shape(d, "M47 60 Q33 77 47 78 Q61 77 47 60Z", "#B96821");
                Dot(d, 44, 70, 2.8, 3.4, "#FFED97");
                Line(d, "M52 25 Q55 18 62 21", Edge, 2.2);
                Ball(d, 62, 13, 6.4, 7.5, "#BAF0FE", 2.4);
                Ball(d, 75, 13, 7.3, 6.6, "#F5FFFF", 2.4);
                Ball(d, 73, 23, 14, 9, "#FFDC42", 2.9);
                Line(d, "M69 16 L67 30 M76 16 L75 30", Edge, 3.6);
                Dot(d, 81, 22, 2.2, 2.3, Edge);
                Glint(d, 31, 15, 7.6, "#FFA735");
            }

            static void Burger(DrawingContext d)
            {
                Sil(d, "M10 73 Q8 94 29 94 H71 Q92 94 90 73Z", "#F4A343");
                Shape(d, "M15 83 Q51 95 85 83 Q79 93 61 92 H37 Q21 93 15 83Z", "#CB6833");
                Box(d, 9, 59, 82, 20, 9, "#904632", Edge, 3.3);
                Line(d, "M18 71 H26 M66 72 H78 M34 72 H39", "#CC7751", 2.9);
                Sil(d, "M9 55 H90 L77 67 L66 64 L53 77 L35 65 L17 68Z", Gold, 3.1);
                Box(d, 12, 47, 76, 13, 6, "#EE5C50", Edge, 2.8);
                Sil(d, "M8 44 H92 Q99 56 85 54 Q76 63 67 54 Q55 59 49 52 Q39 61 30 53 Q24 60 15 53 Q1 54 8 44Z", "#7DD160", 2.9);
                Sil(d, "M9 43 C8 2 92 2 91 43 Q91 47 85 47 H15 Q9 47 9 43Z", "#FFBA59", 3.4);
                Shape(d, "M12 39 Q50 46 89 38 L88 45 H12Z", "#EB9139");
                Line(d, "M24 29 L28 26 M34 21 L39 23 M48 19 L52 17 M62 21 L67 23 M75 27 L78 30", "#FFF1AC", 3.4);
                Eye(d, 35, 34, 3.1); Eye(d, 65, 34, 3.1);
                Line(d, "M45 36 Q50 42 55 36", Edge, 2.7);
                Dot(d, 26, 38, 5, 2.7, "#FF8573"); Dot(d, 74, 38, 5, 2.7, "#FF8573");
            }

            static void MilkCarton(DrawingContext d)
            {
                Line(d, "M40 35 L31 14 L15 9", Edge, 9.5);
                Line(d, "M40 35 L31 14 L15 9", Aqua, 4.3);
                Line(d, "M22 10 L21 14 M31 18 L35 16 M34 25 L38 23", Snow, 2.6);
                Sil(d, "M21 42 L39 24 H78 L84 37 V87 L67 94 H21Z", "#FFADC3", 3.4);
                Sil(d, "M21 42 L39 24 H77 L65 42Z", Snow, 2.9);
                Box(d, 36, 18, 43, 9, 2, Pink, Edge, 2.8);
                Sil(d, "M65 42 L77 27 L84 38 V87 L65 94Z", "#E16992", 3);
                Shape(d, "M23 52 Q29 46 36 53 Q43 46 50 53 Q57 46 63 51 V85 Q58 90 51 84 Q44 91 37 84 Q30 90 23 85Z", "#FFF5EE");
                Sil(d, "M30 65 Q33 57 44 60 Q59 57 57 69 Q55 79 44 82 Q30 77 30 65Z", "#FA536B", 2.6);
                Sil(d, "M36 62 L35 57 L42 58 Q46 50 49 58 L54 56 L51 63 L45 65Z", "#6DCC87", 2.1);
                Dot(d, 37, 68, 1.5, 2, "#FFE297"); Dot(d, 49, 69, 1.5, 2, "#FFE297"); Dot(d, 44, 75, 1.6, 1.9, "#FFE297");
                Line(d, "M72 53 L78 50 M72 60 L78 57 M72 67 L78 64 M72 74 L78 71", "#FFB8CC", 2.8);
                Line(d, "M41 31 L55 31", "#FFC3D1", 3);
                Glint(d, 17, 28, 7, Gold); Glint(d, 86, 10, 6.1, Aqua);
            }

            // Little companions.
            static void Corgi(DrawingContext d)
            {
                Ball(d, 50, 71, 29, 20, "#E99C48");
                Dot(d, 50, 76, 17, 15, "#FFE8BE");
                Ball(d, 31, 87, 11, 7, Snow, 2.9); Ball(d, 69, 87, 11, 7, Snow, 2.9);
                Line(d, "M29 88 V92 M35 88 V92 M65 88 V92 M71 88 V92", "#C78C56", 2.3);
                Sil(d, "M27 64 L43 85 L50 78 L57 85 L73 64Z", "#6ED5C2", 3);
                Ball(d, 50, 76, 6.3, 6.3, Gold, 2.4);
                Sil(d, "M16 38 Q3 16 15 9 Q24 4 37 23 Q50 18 63 23 Q76 4 85 9 Q97 16 84 38 C95 56 77 72 50 72 C23 72 5 56 16 38Z", "#F6AC50", 3.5);
                Shape(d, "M19 33 Q12 18 17 15 Q21 13 31 26Z M81 33 Q88 18 83 15 Q79 13 69 26Z", "#F38577");
                Shape(d, "M19 52 Q26 52 36 46 Q44 42 47 23 L53 23 Q56 42 64 46 Q74 52 81 52 Q78 70 50 70 Q22 70 19 52Z", Snow);
                Line(d, "M27 32 L33 30 M67 30 L73 32", "#FFE5B5", 3.6);
                Eye(d, 32, 40, 4.3); Eye(d, 68, 40, 4.3);
                Dot(d, 50, 46, 6.8, 4.7, Edge);
                Sil(d, "M40 54 Q45 59 50 52 Q55 59 60 54 Q56 69 50 67 Q43 67 40 54Z", "#FA7986", 2.5);
                Line(d, "M50 48 V53 M50 63 V65", Edge, 2.5);
                Dot(d, 23, 50, 5, 2.9, "#FF8A73"); Dot(d, 77, 50, 5, 2.9, "#FF8A73");
            }

            static void NightOwl(DrawingContext d)
            {
                Line(d, "M9 90 L89 82 M65 85 L81 93", Edge, 8);
                Line(d, "M9 90 L89 82 M65 85 L81 93", "#B77E55", 3.4);
                Sil(d, "M80 83 Q83 69 95 69 Q96 82 80 83Z", "#81D36D", 2.4);
                Ball(d, 47, 58, 31, 28, "#6360AB", 3.1);
                Dot(d, 47, 65, 22, 19, "#E7CCF9");
                Sil(d, "M18 47 Q8 56 15 75 Q26 76 30 59Z M76 47 Q86 56 79 75 Q68 76 64 59Z", "#9591EC", 3);
                Sil(d, "M15 36 Q11 25 14 12 L33 21 Q47 16 61 21 L79 12 Q83 25 79 36 Q85 61 47 62 Q9 61 15 36Z", "#8F7FDE", 3.4);
                Ball(d, 32, 41, 14.8, 15.2, "#FFF1BA", 2.8);
                Ball(d, 62, 41, 14.8, 15.2, "#FFF1BA", 2.8);
                Eye(d, 34, 41, 6.6); Eye(d, 60, 41, 6.6);
                Sil(d, "M40 50 L47 46 L54 50 L47 58Z", Mango, 2.5);
                Line(d, "M34 82 V88 M39 82 V87 M55 81 V86 M60 80 V86", "#EF9C35", 3.3);
                Sil(d, "M49 63 C37 60 35 76 47 78 Q55 79 58 72 C50 75 44 70 49 63Z", "#FFDA57", 1.9);
                Star(d, 47, 16, 8.7, Gold, 7); Glint(d, 90, 33, 6.2, Gold);
            }

            static void Octopus(DrawingContext d)
            {
                Sil(d, "M25 54 Q10 34 30 22 Q52 9 70 22 Q90 35 75 54 L76 64 Q92 54 95 64 Q99 79 79 79 Q91 90 77 93 Q66 95 61 84 Q59 95 50 94 Q39 96 38 84 Q31 97 21 93 Q10 88 20 78 Q2 76 5 64 Q9 54 24 64Z", "#FF8BB4", 3.5);
                Shape(d, "M22 51 Q49 72 78 50 Q70 64 54 65 Q37 67 22 51Z", "#DA558D");
                Shape(d, "M7 68 Q17 76 33 69 Q15 83 7 68Z M68 69 Q83 76 93 68 Q86 84 68 69Z M21 88 Q31 90 37 75 Q36 98 21 88Z M45 90 Q55 93 59 76 Q60 96 45 90Z M68 88 Q79 91 79 82 Q83 94 68 88Z", "#B8408F");
                Line(d, "M35 26 Q42 21 49 22", "#FFD0E6", 4.1);
                Eye(d, 36, 40, 4); Eye(d, 64, 40, 4);
                Dot(d, 28, 49, 6.2, 3.5, "#F45680"); Dot(d, 72, 49, 6.2, 3.5, "#F45680");
                Ball(d, 50, 49, 6.6, 5.7, "#FFD6A2", 2.4);
                Dot(d, 50, 49, 2, 2.4, Edge);
                Star(d, 70, 21, 10.8, "#FFD65C", 19);
                Dot(d, 15, 68, 2.5, 2.5, Snow); Dot(d, 27, 83, 2.5, 2.5, Snow); Dot(d, 48, 83, 2.5, 2.5, Snow);
                Dot(d, 71, 83, 2.5, 2.5, Snow); Dot(d, 85, 68, 2.5, 2.5, Snow);
                Ball(d, 15, 27, 5.3, 5.3, "#B9EFF9", 2.2); Ball(d, 22, 13, 3.8, 3.8, "#F4CCFD", 2);
            }

            static void Snail(DrawingContext d)
            {
                Line(d, "M67 56 L63 27 M80 56 L88 27", Edge, 6.6);
                Line(d, "M67 56 L63 27 M80 56 L88 27", "#88D8AD", 2.7);
                Ball(d, 63, 25, 5.6, 6, Gold, 2.5); Ball(d, 88, 25, 5.6, 6, Gold, 2.5);
                Sil(d, "M6 82 Q22 82 32 70 H56 L57 57 Q57 40 75 40 Q96 40 95 59 Q94 69 84 73 Q81 94 61 94 H18 Q5 93 6 82Z", "#9DE39C", 3.2);
                Shape(d, "M9 85 Q23 92 66 85 Q76 83 83 72 Q77 92 60 92 H20 Q10 92 9 85Z", "#49BB8E");
                Ball(d, 35, 56, 28.8, 27.5, "#FFA267", 3.3);
                Shape(d, "M10 54 Q25 75 47 59 Q56 44 33 31 Q55 29 61 56 Q64 80 35 82 Q9 79 10 54Z", "#FF7583");
                Line(d, "M25 74 Q10 59 25 43 Q44 31 53 54 Q54 72 36 70 Q22 68 29 55 Q35 47 42 56", "#A74552", 5.2);
                Line(d, "M25 74 Q10 59 25 43 Q44 31 53 54 Q54 72 36 70 Q22 68 29 55 Q35 47 42 56", "#FFF094", 2.8);
                Sil(d, "M35 29 Q18 31 18 16 Q31 14 35 29Z M35 29 Q33 10 50 9 Q51 27 35 29Z", "#76D382", 2.8);
                Eye(d, 71, 54, 3.2); Eye(d, 86, 54, 3.2);
                Line(d, "M74 62 Q79 68 83 62", Edge, 2.5);
                Dot(d, 66, 61, 4, 2.4, Pink); Dot(d, 90, 61, 3.3, 2.4, Pink);
                Dot(d, 48, 87, 2.3, 2.3, Snow); Dot(d, 57, 85, 2.3, 2.3, Snow);
            }

            static void Hedgehog(DrawingContext d)
            {
                Sil(d, "M24 80 L8 78 L17 67 L5 59 L20 54 L9 41 L24 40 L20 25 L35 29 L40 14 L49 23 L60 9 L65 24 L81 17 L79 32 L93 31 L86 46 L97 52 L87 62 L94 77 L78 80Z", "#AE653C", 3.2);
                Line(d, "M24 60 L19 58 M27 49 L22 45 M34 39 L30 33 M46 32 L46 25 M60 30 L62 23 M71 37 L77 31 M78 48 L85 44 M80 60 L86 58", "#F4AC5C", 3);
                Ball(d, 48, 72, 27, 21, "#FFE2AA", 3.2);
                Ball(d, 29, 88, 10, 6, "#F0A069", 3); Ball(d, 68, 88, 10, 6, "#F0A069", 3);
                Sil(d, "M21 48 Q30 26 51 36 Q76 24 78 52 Q77 67 47 71 L19 65 Q3 61 21 48Z", "#FFE9BA", 3.1);
                Ball(d, 55, 35, 8, 8, "#DC8C50", 2.7);
                Dot(d, 54, 36, 4.3, 4.3, "#FFABA2");
                Eye(d, 32, 49, 4.2);
                Dot(d, 40, 57, 6, 3.1, "#FF9285");
                Ball(d, 15, 58, 6.1, 5.3, Edge, 2);
                Dot(d, 13, 56, 1.7, 1.7, Snow);
                Line(d, "M20 60 Q25 65 30 60", Edge, 2.4);
                Sil(d, "M61 68 L74 64 L88 86 L75 91Z", "#EC6654", 2.9);
                Line(d, "M70 75 L78 70 M77 84 L84 80", Gold, 3.1);
                Sil(d, "M21 65 Q60 72 75 53 Q86 51 83 65 Q72 85 27 77 Q19 76 21 65Z", "#F56852", 3.1);
                Line(d, "M33 69 V76 M46 70 L47 77 M59 67 L62 74 M72 61 L75 67", Gold, 3.5);
            }

            static void Macaw(DrawingContext d)
            {
                Sil(d, "M52 60 L75 55 L93 89 L76 82 L78 94Z", "#43BEDE", 3.1);
                Line(d, "M61 66 L83 86", "#287BA7", 2.8);
                Line(d, "M9 88 L76 82 M28 87 L17 94", Edge, 8);
                Line(d, "M9 88 L76 82 M28 87 L17 94", "#CB894F", 3.4);
                Sil(d, "M22 44 Q13 24 41 17 Q38 7 57 13 L58 19 Q65 6 72 17 L66 24 Q80 35 73 63 Q69 87 44 83 Q20 79 22 44Z", "#F45B5B", 3.3);
                Shape(d, "M24 50 Q40 60 50 47 L65 68 Q51 92 30 74 Q22 65 24 50Z", "#FFD860");
                Dot(d, 34, 37, 13, 14, "#FFF5D1");
                Eye(d, 34, 34, 5);
                Sil(d, "M25 38 Q3 38 8 59 Q19 50 27 52Z", "#FFBC3F", 3);
                Sil(d, "M15 55 L26 51 Q28 60 19 63Z", "#754E3C", 2.4);
                Sil(d, "M48 45 Q66 33 76 57 L86 77 Q53 73 47 59Z", Aqua, 3.2);
                Shape(d, "M50 53 Q63 64 74 55 L83 74 Q55 70 50 53Z", "#40A4DD");
                Line(d, "M52 54 Q59 62 72 58", "#FFE070", 4.6);
                Line(d, "M61 64 L67 70 M70 63 L77 73", "#2977A0", 2.5);
                Line(d, "M36 80 V86 M42 80 V86 M52 80 V85 M58 80 V85", "#E99C2F", 3.5);
                Sil(d, "M17 86 Q3 83 7 70 Q21 72 17 86Z M17 86 Q21 68 31 76 Q27 87 17 86Z", "#67CE7D", 2.4);
            }

            // Music, tinkering and stargazing.
            static void Telescope(DrawingContext d)
            {
                Line(d, "M47 53 L24 92 M48 52 L72 92 M48 52 V87", Edge, 7.3);
                Line(d, "M47 53 L24 92 M48 52 L72 92 M48 52 V87", "#D79D63", 3.5);
                Line(d, "M30 79 H64", Edge, 3.2);
                Ball(d, 48, 53, 9, 9, Gold, 3);
                d.PushTransform(new RotateTransform(-25, 50, 40));
                Box(d, 5, 34, 24, 14, 5, "#4E739B", Edge, 2.8);
                Box(d, 5, 31, 9, 20, 3, "#FFCC62", Edge, 2.8);
                Sil(d, "M21 31 L82 24 L83 55 L21 50Z", "#6388DB", 3.2);
                Shape(d, "M23 42 Q47 48 80 40 V53 L22 48Z", "#4750B6");
                Box(d, 23, 29, 10, 23, 3, Gold, Edge, 2.7);
                Box(d, 70, 22, 15, 36, 4, Gold, Edge, 3.1);
                Ball(d, 84, 40, 8.7, 17, "#7FD3E9", 3);
                Line(d, "M83 30 Q80 37 81 42 M39 34 L58 32", "#D9F7FF", 3.2);
                Star(d, 54, 42, 7.8, "#FFF289", 15);
                d.Pop();
                Star(d, 21, 20, 11, Gold, -13);
                Glint(d, 39, 12, 6, Pink); Glint(d, 84, 66, 8, "#9A8FEC");
            }

            static void Guitar(DrawingContext d)
            {
                Sil(d, "M57 45 C50 29 31 30 30 45 Q30 52 20 54 C0 63 18 93 38 94 Q55 96 58 79 Q58 70 68 67 C80 61 75 41 57 45Z", "#D17938", 3.4);
                Sil(d, "M54 41 C48 26 27 28 26 43 Q26 49 17 53 C0 61 14 85 32 89 Q50 94 54 75 Q53 66 63 64 C76 59 68 39 54 41Z", "#FFBF57", 3.1);
                Shape(d, "M14 62 Q27 78 49 75 Q42 92 29 86 Q12 78 14 62Z", "#E49540");
                Sil(d, "M43 49 L72 16 L82 23 L53 60Z", "#BA7045", 3.1);
                Sil(d, "M68 19 L73 7 L80 5 L92 14 L87 24 L77 29Z", "#E89047", 3);
                Line(d, "M67 9 L71 12 M63 16 L68 19 M88 26 L92 29 M82 32 L86 35", Edge, 4.3);
                Ball(d, 41, 59, 13, 13, "#FFEBB0", 2.8); Dot(d, 41, 59, 9, 9, "#613439");
                Line(d, "M21 65 L38 80", Edge, 6.2);
                Line(d, "M27 69 L76 14 M32 74 L82 18", "#FFF4C6", 1.8);
                Line(d, "M59 32 L68 40 M65 26 L73 33", Edge, 2.1);
                Line(d, "M18 28 V15 L33 9 V20", "#7850AA", 3.9);
                Dot(d, 13, 28, 6, 4.8, Grape, Edge, 2.1); Dot(d, 29, 21, 6, 4.8, Grape, Edge, 2.1);
                Glint(d, 80, 75, 8, Pink);
            }

            static void Typewriter(DrawingContext d)
            {
                Box(d, 5, 32, 90, 13, 5, "#576674", Edge, 3.2);
                Sil(d, "M22 48 V12 Q22 7 27 7 H73 Q78 7 78 12 V48Z", Snow, 3.1);
                Sil(d, "M50 34 Q31 24 39 17 Q44 13 50 20 Q56 13 61 17 Q69 24 50 34Z", "#FD7E94", 2.7);
                Line(d, "M29 36 H72", "#D9BD85", 2.7);
                Box(d, 13, 40, 74, 18, 5, "#63CCB6", Edge, 3.4);
                Sil(d, "M16 49 Q51 57 84 49 L95 76 V85 Q95 94 86 94 H14 Q5 94 5 85 V76Z", "#89E9D4", 3.5);
                Shape(d, "M8 80 H92 V85 Q92 92 85 92 H15 Q8 92 8 85Z", "#40A995");
                Sil(d, "M21 57 H79 L86 76 H14Z", "#365D67", 2.6);
                for (int row = 0; row < 2; ++row)
                    for (int k = 0; k < 6 + row; ++k)
                        Box(d, 22 - 5 * row + k * 10, 59 + 9 * row, 6.5, 5.8, 2.3,
                            k == 0 && row == 1 ? Pink : "#FFF1CA");
                Box(d, 27, 80, 46, 8.5, 4, "#FFDB84", Edge, 2.7);
                Line(d, "M15 45 H85", Edge, 2.5);
                Box(d, 42, 41, 16, 8, 2, Gold, Edge, 2.1);
            }

            static void Arcade(DrawingContext d)
            {
                Sil(d, "M15 27 Q15 12 22 7 L37 17 H62 L78 7 Q86 18 85 27 L81 58 L91 70 V77 L82 81 V94 H18 V81 L9 77 V70 L19 58Z", "#9384F2", 3.4);
                Shape(d, "M21 20 L24 13 L32 21Z M69 21 L76 13 L80 21Z", Pink);
                Box(d, 20, 20, 60, 34, 7, "#23394E", Edge, 2.8);
                Box(d, 25, 24, 50, 26, 5, "#335789");
                Shape(d, "M28 26 H42 L32 48 H27Z M51 26 H55 L45 48 H41Z", "#4C8BCB");
                Dot(d, 40, 35, 3.3, 4.3, "#BEFFDD"); Dot(d, 50, 31, 3.4, 4.3, "#BEFFDD");
                Dot(d, 60, 35, 3.3, 4.3, "#BEFFDD");
                Shape(d, "M42 44 Q50 29 58 44 Q56 49 50 46 Q44 49 42 44Z", "#BEFFDD");
                Sil(d, "M19 56 H81 L91 71 H9Z", "#FFB4CB", 3.1);
                Line(d, "M30 66 V58", Edge, 4.6); Ball(d, 30, 57, 5.5, 5.5, Red, 2.4);
                Ball(d, 59, 64, 5.4, 3.5, Gold, 2.1); Ball(d, 74, 64, 5.4, 3.5, Aqua, 2.1);
                Line(d, "M17 78 H83", Edge, 3.2);
                Box(d, 40, 80, 20, 10, 3, "#473C72", Edge, 2.3);
                Line(d, "M46 85 H54", Gold, 2.4);
                Line(d, "M25 84 V88 M31 84 V88 M69 84 V88 M75 84 V88", "#5B47B7", 2.8);
            }

            static void Postbox(DrawingContext d)
            {
                Box(d, 33, 65, 18, 29, 5, "#AB6A44", Edge, 3.1);
                Line(d, "M39 72 V88", "#EAB477", 3.2);
                Box(d, 15, 84, 58, 10, 5, "#FFD06F", Edge, 3.1);
                Sil(d, "M11 64 V42 Q11 19 33 19 H67 Q89 19 89 42 V64Z", "#F25A66", 3.5);
                Shape(d, "M15 46 Q27 30 64 22 L36 21 Q12 20 15 46Z", "#FF9D8D");
                Sil(d, "M50 64 V42 Q50 19 69 19 Q89 19 89 42 V64Z", "#A54352", 3.1);
                Sil(d, "M56 60 V43 Q56 27 69 27 Q83 27 83 43 V60Z", "#524053", 2.7);
                Box(d, 7, 61, 86, 8, 4, "#E48B52", Edge, 3);
                Line(d, "M30 46 V9", Edge, 6.4);
                Line(d, "M30 46 V9", Gold, 2.8);
                Sil(d, "M30 7 L51 10 L48 21 L30 19Z", Aqua, 2.6);
                Ball(d, 30, 46, 7, 7, Gold, 2.6);
                d.PushTransform(new RotateTransform(13, 70, 56));
                Box(d, 49, 44, 44, 30, 4, "#FFF2DC", Edge, 3.1);
                Line(d, "M51 47 L70 61 L91 47 M51 71 L64 58 M78 58 L91 71", "#9E6C54", 2.2);
                Sil(d, "M70 67 Q54 57 64 53 Q68 52 70 56 Q75 49 79 55 Q82 60 70 67Z", "#FF6C80", 2.2);
                d.Pop();
                Glint(d, 77, 10, 6.3, Gold);
            }

            static void Saucer(DrawingContext d)
            {
                Sil(d, "M37 62 L18 91 Q50 98 82 91 L63 62Z", "#A6F0BA", 2.8);
                Shape(d, "M42 66 L34 92 Q45 94 51 93 L50 66Z M56 66 L62 92 L70 91 L60 65Z", "#F4FF9B");
                Ball(d, 50, 55, 41, 15.6, "#6A67BE", 3.4);
                Shape(d, "M23 61 Q51 71 79 61 Q52 65 23 61Z", "#BFA0FE");
                Sil(d, "M21 44 C19 1 81 1 79 44Z", "#A4EAF3", 3.4);
                Shape(d, "M26 37 Q32 11 58 14 Q76 19 76 40Z", "#6EC4E8");
                Line(d, "M29 29 Q32 19 43 17", "#EFFFFB", 4.2);
                Line(d, "M50 29 V20", Edge, 2.9);
                Ball(d, 50, 20, 4.2, 4.2, Gold, 2.2);
                Ball(d, 50, 37, 15, 11.7, "#A7EB7D", 2.8);
                Eye(d, 44, 35, 2.6); Eye(d, 56, 35, 2.6);
                Line(d, "M47 41 Q50 44 53 41", Edge, 2.1);
                Sil(d, "M6 50 Q12 40 26 40 Q50 48 74 40 Q89 40 94 50 Q95 60 50 61 Q5 60 6 50Z", "#B292FF", 3.2);
                Ball(d, 20, 50, 5, 4.4, "#FFCF47", 2.4);
                Ball(d, 35, 53, 4.2, 3.7, "#FF8BA4", 2.2);
                Ball(d, 50, 54, 4.2, 3.7, "#9BFAFA", 2.2);
                Ball(d, 65, 53, 4.2, 3.7, "#FF8BA4", 2.2);
                Ball(d, 80, 50, 5, 4.4, "#FFCF47", 2.4);
                Star(d, 50, 82, 10.7, "#FFDE5B", -14);
                Glint(d, 12, 24, 8.5, Gold); Glint(d, 84, 13, 7.4, "#FE85AB");
            }
        }
    }
}
