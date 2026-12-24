using System.Windows.Media;

namespace LaoWuCat
{
    internal static partial class Art
    {
        // Transparent 100 × 100 drawings. The scene can animate the same frozen artwork each frame.
        internal static void HandSign(DrawingContext d, RpsHand hand)
        {
            int index = hand == RpsHand.Rock ? 1 : hand == RpsHand.Scissors ? 2 : hand == RpsHand.Paper ? 3 : 0;
            d.DrawDrawing(RpsIcons.Get(index));
        }

        internal static void ClashMark(DrawingContext d, int outcome)
        {
            d.DrawDrawing(RpsIcons.Get(outcome > 0 ? 4 : outcome < 0 ? 5 : 6));
        }

        static class RpsIcons
        {
            static readonly DrawingGroup[] cache = new DrawingGroup[7];
            const double Border = 4.6;

            internal static DrawingGroup Get(int index)
            {
                if (cache[index] != null) return cache[index];
                var drawing = new DrawingGroup();
                using (DrawingContext d = drawing.Open())
                {
                    switch (index)
                    {
                        case 0: Paw(d); break;
                        case 1: Fist(d); break;
                        case 2: Victory(d); break;
                        case 3: Palm(d); break;
                        default: Burst(d, index); break;
                    }
                }
                drawing.Freeze();
                return cache[index] = drawing;
            }

            static void Body(DrawingContext d, string path, string light, string shade, string rim, string shadow)
            {
                d.DrawGeometry(Fade(light, shade, 70), null, G(path));
                Shape(d, rim, null, shadow, 5.6);
                Shape(d, path, null, Ink, Border);
            }

            static void Paw(DrawingContext d)
            {
                const string path = "M13 53 C1 37 18 20 28 33 C23 9 44 4 50 22 C56 4 77 9 72 33 C82 20 99 37 87 53 C97 69 82 96 61 89 Q50 85 39 89 C18 96 3 69 13 53Z";
                Body(d, path, "#FFFBED", "#FFE6C7", "M14 65 C16 80 26 88 38 84 Q50 80 62 84 C75 88 84 79 86 65", "#65E59660");
                for (int i = 0; i < 2; i++)
                {
                    double side = i == 0 ? -1 : 1;
                    Place(d, 50+side*12, 28, 1, side*13);
                    Dot(d, 0, 0, 6.5, 9, "#F99B7E");
                    Dot(d, -1, -3, 2.5, 2, "#FFD8BC");
                    d.Pop();
                    Place(d, 50+side*28, 43, 1, side*30);
                    Dot(d, 0, 0, 6, 7.8, "#F99B7E");
                    Dot(d, -1, -2.5, 2, 1.8, "#FFD8BC");
                    d.Pop();
                }
                Shape(d, "M32 54 C37 39 63 39 68 54 C89 69 70 84 58 79 Q50 76 42 79 C30 84 11 69 32 54Z", "#237760", Ink, 2.5);
                Shape(d, "M43 56 C43 49 57 48 57 56 C57 62 50 61 50 65", null, White, 4.8);
                Dot(d, 50, 72, 2.8, 2.8, White);
            }

            static void Fist(DrawingContext d)
            {
                const string path = "M13 43 V32 C13 21 24 17 31 24 C34 11 48 11 52 21 C58 13 71 17 71 28 C80 21 89 28 89 37 V53 C89 76 74 88 51 88 C27 88 11 77 11 55 Q11 47 13 43Z";
                Body(d, path, "#FFEAA9", "#FF975B", "M16 60 C19 77 32 83 51 83 C71 83 83 73 84 55", "#85E0673B");
                Shape(d, "M32 58 C46 57 56 54 54 44 Q59 58 70 50 Q76 60 88 52 Q89 65 73 66 L55 62 Q39 69 32 58Z", "#DA7543");
                Shape(d, "M32 25 V36 M52 22 V39 M71 28 V53 C71 64 56 64 53 54 M71 53 C71 64 86 65 89 53", null, Ink, 3.9);
                Shape(d, "M12 49 C17 40 33 36 43 36 C56 36 59 50 49 55 Q44 58 32 59 M49 55 Q56 63 51 72", null, Ink, 4.3);
                Shape(d, "M20 34 Q19 28 24 28 M38 27 Q38 21 44 21 M58 28 Q59 23 63 24 M77 34 Q80 31 82 35 M23 48 Q30 44 39 44", null, "#FFF7D1", 3.9);
                Shape(d, "M26 65 Q29 71 35 73", null, "#D57140", 3.3);
            }

            static void Victory(DrawingContext d)
            {
                const string path = "M23 49 L14 21 C10 9 25 4 30 15 L45 41 Q46 43 47 41 L60 15 C65 4 81 9 77 21 L66 45 C72 45 75 48 76 53 C84 51 90 58 87 68 C84 84 72 91 52 91 C31 91 16 84 14 69 Q12 57 23 49Z";
                Body(d, path, "#DDFFDD", "#69D6AB", "M19 66 Q21 85 51 86 Q77 87 83 66", "#8A3FAC8A");
                Shape(d, "M34 47 L25 21 L41 42 Q46 50 52 41 L70 19 L60 45 Q48 55 34 47Z", "#40C092");
                Shape(d, "M36 61 Q54 62 55 54 Q63 68 70 59 Q77 74 86 64 Q79 89 66 71 Q59 73 54 66 Q45 70 36 61Z", "#38A881");
                Shape(d, "M66 45 Q57 44 55 54 C51 68 66 73 70 63 L76 53 M70 63 C65 74 79 79 86 68", null, Ink, 3.9);
                Shape(d, "M23 49 Q30 43 38 45 C46 46 56 49 55 57 Q54 66 37 62 M41 63 Q48 68 45 76", null, Ink, 4.3);
                Shape(d, "M25 34 L20 20 Q19 17 22 16 M60 32 L67 18 Q68 15 70 16 M24 59 Q29 51 37 53 M63 54 L65 52 M78 61 L80 60", null, "#F4FFF0", 3.8);
            }

            static void Palm(DrawingContext d)
            {
                const string path = "M27 54 L20 25 C18 14 31 12 34 21 L41 42 V16 C41 6 56 6 56 16 V41 L63 20 C66 10 79 14 77 24 L71 47 L80 34 C86 26 96 33 90 44 L81 68 C75 86 65 91 49 91 C36 91 28 87 21 76 L10 58 C4 47 16 41 22 48Z";
                Body(d, path, "#FFFAD3", "#FFCC5B", "M15 57 L26 75 Q34 87 50 86 Q71 86 77 66 L87 40", "#8FEB9129");
                Shape(d, "M28 53 L26 28 L34 50 Q41 44 41 33 L45 47 Q55 44 57 34 L59 47 Q67 45 73 38 L70 50 Q64 56 58 51 Q49 55 43 50 Q32 60 28 53Z", "#55E89B28");
                Shape(d, "M31 58 Q43 61 44 74 M47 55 Q55 51 65 54", null, "#C78430", 3.5);
                Shape(d, "M29 36 L26 24 M48 32 V17 M65 35 L69 22 M79 47 L85 37 M16 53 L22 62", null, "#FFFFEB", 4.1);
            }

            // Opposite arcs share a clear central band for the result label.
            static void Burst(DrawingContext d, int index)
            {
                for (int i = 0; i < 2; i++)
                {
                    Place(d, 50, 50, 1, i*180);
                    if (index == 4)
                    {
                        Shape(d, "M-31 -43 Q-29 -32 -20 -31 Q-29 -29 -31 -19 Q-33 -29 -42 -31 Q-33 -32 -31 -43Z", "#FFD451", "#AF6029", 2.7);
                        Shape(d, "M-6 -41 L-3 -29 M12 -39 L8 -29 M32 -31 L22 -24", null, "#F09830", 5.4);
                        Dot(d, 39, -19, 3.4, 3.4, "#37B885");
                    }
                    else if (index == 5)
                    {
                        Shape(d, "M-36 -42 L-23 -42 -31 -34 -21 -34 -37 -20 -33 -30 -42 -30Z", "#FF946B", "#AD4F46", 2.6);
                        Shape(d, "M-7 -32 L1 -39 8 -28 21 -35 28 -26 M36 -28 L41 -24", null, "#DA715D", 5.2);
                        Dot(d, -42, -16, 2.8, 2.8, "#FFC369");
                    }
                    else
                    {
                        Shape(d, "M-40 -23 L-24 -36 M-25 -23 L-12 -33 M19 -24 L36 -37", null, "#35A68D", 5.3);
                        Shape(d, "M4 -42 L12 -34 4 -26 -4 -34Z", "#98E3C0", Green, 2.6);
                        Dot(d, 39, -22, 3.2, 3.2, "#6BCDB2");
                    }
                    d.Pop();
                }
            }
        }
    }
}
