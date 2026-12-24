using System;
using System.Windows;
using System.Windows.Media;

namespace LaoWuCat
{
    internal static partial class Art
    {
        // Two reusable transparent vector scenes, each on a 200 × 200 design grid.
        public static void Machine(DrawingContext d, bool forge)
        {
            d.DrawDrawing(MachineArt.Get(forge));
        }

        static class MachineArt
        {
            const string Edge = "#233F42", Iron = "#20333E", Cream = "#FFF3CC", Shine = "#FFFDF5";
            static readonly DrawingGroup[] scenes = new DrawingGroup[2];

            internal static DrawingGroup Get(bool forge)
            {
                int n = forge ? 1 : 0;
                if (scenes[n] != null) return scenes[n];
                var scene = new DrawingGroup();
                using (DrawingContext d = scene.Open())
                {
                    if (forge) Furnace(d); else CapsuleMachine(d);
                }
                scene.Freeze();
                return scenes[n] = scene;
            }

            static LinearGradientBrush Gloss(string bright, string color, string shade, double angle = 90)
            {
                var g = new LinearGradientBrush(B(bright).Color, B(shade).Color, angle);
                g.GradientStops.Add(new GradientStop(B(color).Color, .55));
                g.Freeze();
                return g;
            }

            static void Paint(DrawingContext d, string path, Brush fill, string stroke = null, double weight = 3.7)
            {
                d.DrawGeometry(fill, Pen(stroke, weight), G(path));
            }

            static void Gleam(DrawingContext d, string line, string c = Shine, double weight = 3)
            {
                Shape(d, line, null, c, weight);
            }

            static void Spark(DrawingContext d, double x, double y, double r, string c, string outline = null)
            {
                Place(d, x, y, r / 10);
                Shape(d, "M-1 -10 Q0 -13 1 -10 Q2 -2 9 -1 Q12 0 9 1 Q2 2 1 10 Q0 13 -1 10 Q-2 2 -9 1 Q-12 0 -9 -1 Q-2 -2 -1 -10Z", c, outline, 1.9);
                d.Pop();
            }

            static void Jewel(DrawingContext d, double x, double y, double scale, double tilt,
                string mid, string light, string deep, string outline)
            {
                Place(d, x, y, scale, tilt);
                const string cut = "M-18 -4 L-10 -14 H10 L18 -4 L0 14Z";
                Shape(d, cut, mid, outline, 3.2);
                Shape(d, "M-16 -4 L-10 -12 H-5 L-8 -4Z M-7 -3 H6 L0 11Z", light);
                Shape(d, "M8 -4 L5 -12 L15 -4 L2 10Z M-15 -3 L-7 -3 L-2 10Z", deep);
                Gleam(d, "M-16 -4 H16 M-7 -4 L-3 -12 M7 -4 L3 -12", "#8CFFFFFF", 1.65);
                Spark(d, -8, -7, 4.8, Shine);
                d.Pop();
            }

            static void Star(DrawingContext d, double x, double y, double radius, bool button)
            {
                Place(d, x, y, radius / 20);
                const string star = "M-3 -17 Q0 -24 3 -17 L7 -9 L16 -7 Q23 -6 18 -1 L11 5 L12 14 Q13 21 7 17 L0 13 L-7 17 Q-13 21 -12 14 L-11 5 L-18 -1 Q-23 -6 -16 -7 L-7 -9Z";
                if (button)
                {
                    Place(d, 0, 3, 1);
                    Shape(d, star, "#BA5C21", Edge, 3.2);
                    d.Pop();
                }
                Paint(d, star, Gloss("#FFF5A3", "#FFDA49", "#FF9D1E"), button ? Edge : "#A45F29", button ? 3.1 : 2.2);
                Shape(d, "M0 -16 L4 -6 L14 -4 L5 -2 L0 -5 L-5 -2 L-14 -4 L-4 -6Z", "#FFFFCE");
                Shape(d, "M0 1 L9 5 L9 14 L0 10 L-9 14Z", "#FFAB27");
                if (button) Dot(d, 0, .6, 4.2, 4.2, "#FFEFAA", "#CE7B21", 2);
                d.Pop();
            }

            static void Capsule(DrawingContext d, double x, double y, double r, double angle,
                string light, string main, string low, bool prize = false)
            {
                Place(d, x, y, r / 18, angle);
                d.DrawEllipse(Gloss("#FFFFFF", "#FCF6E3", "#BCD6DD"), null, new Point(), 18, 18);
                Paint(d, "M-18 0 A18 18 0 0 1 18 0 Q0 6 -18 0Z", Gloss(light, main, low, 75));
                Shape(d, "M-16 -2 Q-3 1 16 -2 Q14 1 0 2 Q-14 1 -16 -2Z", "#39FFFFFF");
                Gleam(d, "M-17 0 Q0 5 17 0", "#325258", 2.3);
                Dot(d, 0, 0, 18, 18, null, Edge, prize ? 3.1 : 2.6);
                Gleam(d, "M-11 -7 Q-8 -12 -2 -13", "#E0FFFFFF", 3.7);
                Dot(d, 6, -11, 1.8, 1.8, "#BEFFFFFF");
                if (prize) Star(d, 0, 2, 8.5, false);
                else Dot(d, 0, 2, 3, 3, "#FFF7DD", Edge, 1.5);
                d.Pop();
            }

            static void CapsuleMachine(DrawingContext d)
            {
                Dot(d, 103, 187, 82, 9, "#251D5041");
                Dot(d, 101, 187, 58, 5.5, "#231D5041");
                Spark(d, 20, 52, 11, "#FFDB55", "#E4862A");
                Spark(d, 32, 31, 5, "#38BC9C");
                Spark(d, 174, 33, 10, "#7CE4C4", "#218D77");
                Spark(d, 186, 53, 5.4, "#FFB043");
                Dot(d, 14, 92, 4.4, 4.4, "#FF96A3", Edge, 2.6);
                Dot(d, 183, 81, 3.2, 3.2, "#AC90EE");

                // Turquoise-tinted glass with capsules packed in staggered rows.
                const string glass = "M49 43 C23 58 19 103 53 124 H147 C181 103 177 58 151 43Z";
                Paint(d, glass, Gloss("#80D9DB", "#E1FBF8", "#78CEE1"), Edge, 4.5);
                d.PushClip(G(glass));
                Shape(d, "M31 55 Q100 67 169 55 L170 39 H30Z", "#4382BBB4");
                Capsule(d, 61, 70, 15, -30, "#DFCCFF", "#AD84F6", "#835ADD");
                Capsule(d, 91, 69, 16, 20, "#FFF083", "#FFD054", "#FF952F");
                Capsule(d, 123, 65, 14, -17, "#FAAFD1", "#F576B0", "#CE4B94");
                Capsule(d, 149, 79, 16, 22, "#ACFFF1", "#51DDC2", "#269F9E");
                Capsule(d, 42, 93, 15, 20, "#A7F8FF", "#54B6F6", "#3588DE");
                Capsule(d, 74, 96, 17, 31, "#FFC5AE", "#FD737C", "#DB3D5F");
                Capsule(d, 107, 91, 17, -21, "#ADFFDC", "#5CD9AD", "#2EA48D");
                Capsule(d, 137, 103, 18, -36, "#FFFAC5", "#FFCE41", "#F88728");
                Capsule(d, 56, 119, 17, 4, "#E8CDFF", "#B492F5", "#775CD3");
                Capsule(d, 92, 119, 17, -20, "#ACF1FF", "#57C2F6", "#2884DC");
                Capsule(d, 117, 123, 14, 30, "#FFC7DD", "#FF7298", "#E4427D");
                Shape(d, "M20 54 Q30 68 35 96 Q78 123 164 99 L180 74 V133 H20Z", "#16468A9C");
                Shape(d, "M47 52 Q26 69 35 95 L45 105 Q34 76 60 52Z", "#64FFFFFF");
                Shape(d, "M116 48 L146 53 L100 117 H82Z", "#26FFFFFF");
                Gleam(d, "M46 61 Q36 72 38 86", "#EDF7FFFF", 5.6);
                Dot(d, 40, 95, 2.8, 3.2, Shine);
                Gleam(d, "M157 64 Q166 77 160 91", "#AFFFFFFF", 3.6);
                d.Pop();
                Shape(d, glass, null, Edge, 4);

                // A rounded tabby lid crowns the glass. Its ears form the silhouette.
                const string head = "M41 47 Q45 35 51 31 Q47 3 56 6 Q66 7 81 20 Q100 16 119 20 Q134 7 144 6 Q153 3 149 31 Q155 35 159 47 Q160 54 151 54 H49 Q40 54 41 47Z";
                Paint(d, head, Gloss("#FFE493", "#FFB25C", "#F88742"), Edge, 4.2);
                Shape(d, "M57 29 Q54 13 59 15 Q65 17 72 24Z M143 29 Q146 13 141 15 Q135 17 128 24Z", "#F27564");
                Gleam(d, "M91 21 L93 26 M100 20 V27 M109 21 L107 26", "#D87834", 3.8);
                Shape(d, "M47 49 Q62 49 77 41 Q87 36 100 38 Q113 36 123 41 Q138 49 153 49 V52 H47Z", Cream);
                Dot(d, 77, 35, 4.1, 5.1, Edge); Dot(d, 123, 35, 4.1, 5.1, Edge);
                Dot(d, 76, 33.5, 1.5, 1.5, Shine); Dot(d, 122, 33.5, 1.5, 1.5, Shine);
                Dot(d, 65, 41, 6.5, 3.5, "#F86E60"); Dot(d, 135, 41, 6.5, 3.5, "#F86E60");
                Shape(d, "M95 35 Q100 32 105 35 L100 40Z", Edge, Edge, 1.7);
                Gleam(d, "M91 41 Q95 47 100 40 Q105 47 109 41", Edge, 2.7);
                Box(d, 36, 49, 128, 10, 5, "#FFF1C9", Edge, 3.5);
                Gleam(d, "M44 54 H62 M137 54 H155", "#FFCA72", 2.7);

                // Orange enamel plinth, inset coin slot, star crank and chute.
                const string baseShape = "M45 119 Q39 125 35 164 Q29 182 45 185 H155 Q171 182 165 164 Q161 125 155 119Z";
                Paint(d, baseShape, Gloss("#FFCB75", "#FFA85B", "#EC713E"), Edge, 4.2);
                Shape(d, "M44 127 L58 127 L52 172 L35 174Z M156 127 L142 127 L148 172 L165 174Z", "#65F27235");
                Shape(d, "M52 176 Q53 151 69 147 Q100 140 131 147 Q147 151 148 176Z", "#FFDF9A");
                Box(d, 38, 111, 124, 13, 6, "#FFBC66", Edge, 3.9);
                Gleam(d, "M45 116 H76 M124 116 H153", "#FFE7A1", 3.4);
                Box(d, 32, 173, 136, 12, 6, "#F88A41", Edge, 3.7);
                Box(d, 49, 133, 17, 26, 7, "#FFE5A7", Edge, 2.9);
                Gleam(d, "M57.5 140 V152", Edge, 4.8);
                Dot(d, 142, 143, 9.5, 9.5, Cream, Edge, 3);
                Dot(d, 142, 143, 5.6, 5.6, "#F66272");
                Dot(d, 140, 141, 2, 2, Shine);
                Dot(d, 100, 140, 25.5, 25.5, "#FFF2CD", Edge, 3.8);
                Dot(d, 100, 140, 20.8, 20.8, "#49CBB4", "#248E80", 2.2);
                Star(d, 100, 138, 18, true);
                Box(d, 74, 165, 52, 21, 8, "#FFF2CC", Edge, 3.3);
                Box(d, 80, 170, 40, 12, 5, "#34545A", Edge, 2.6);
                Shape(d, "M88 181 Q91 172 100 172 Q109 172 112 181Z", "#FF98B3");
                Gleam(d, "M93 177 L98 175", Shine, 2.6);
                for (int i = 0; i < 2; i++)
                {
                    Place(d, 53 + 94 * i, 181, 1);
                    Shape(d, "M-14 2 Q-14 -11 0 -11 Q14 -11 14 2 Q14 9 7 9 H-7 Q-14 9 -14 2Z", "#FFF1CF", Edge, 3.4);
                    Gleam(d, "M-5 4 V8 M5 4 V8", Edge, 2.5);
                    d.Pop();
                }
                Capsule(d, 166, 171, 20, 26, "#DFD2FF", "#AE88FA", "#7652D0", true);
                Gleam(d, "M174 143 L180 132 M185 150 L194 145", "#F69E39", 4.2);
                Spark(d, 22, 148, 8, "#FFC641", "#E58C27");
                Spark(d, 179, 108, 7.5, "#FF8C91");
            }

            static void Furnace(DrawingContext d)
            {
                Dot(d, 99, 187, 86, 9.5, "#30203845");
                Dot(d, 99, 186, 63, 6, "#20203845");
                var bronze = Gloss("#FFEB89", "#FFBB43", "#CF7027");
                var darkMetal = Gloss("#64859A", "#3C5866", "#263B4B");
                var blueSteel = Gloss("#88AABE", "#536F82", "#304452");
                // Rear vent, blazing coals and a few sparks suspended in the air.
                Paint(d, "M131 111 V88 Q166 88 166 67 V51 H185 V76 Q185 111 131 111Z", darkMetal, Iron, 4);
                Gleam(d, "M154 90 Q173 84 172 61", "#7798A7", 3.3);
                Box(d, 161, 49, 29, 13, 4, "#F6B542", Iron, 3.3);
                Shape(d, "M165 45 Q156 33 170 23 Q168 31 173 31 Q180 26 178 12 Q194 27 186 43 Q181 48 165 45Z", "#FF8E34", "#C35827", 2.8);
                Shape(d, "M170 45 Q166 39 174 33 L175 38 Q182 35 182 29 Q188 46 170 45Z", "#FFE277");
                Dot(d, 164, 15, 3.8, 3.8, "#FFB02D");
                Spark(d, 22, 38, 11, "#FFCC38", "#D5822D");
                Spark(d, 34, 17, 5.7, "#FB9430");
                Spark(d, 189, 105, 7.2, "#FFC747");
                Dot(d, 12, 68, 3.8, 3.8, "#FD9961");

                // The gold-trimmed ears and face are forged into one iron hood.
                const string shell = "M32 157 L35 84 Q37 62 46 48 L43 16 Q44 6 53 9 Q67 13 83 29 Q100 25 117 29 Q133 13 147 9 Q156 6 157 16 L154 48 Q164 63 165 84 L168 157 Q168 178 150 181 H50 Q32 178 32 157Z";
                Paint(d, shell, darkMetal, Iron, 4.7);
                Paint(d, "M47 47 L45 16 Q45 7 54 11 Q64 14 81 30 L72 37 L54 54Z M153 47 L155 16 Q155 7 146 11 Q136 14 119 30 L128 37 L146 54Z", bronze, Iron, 3.1);
                Shape(d, "M54 42 L53 20 Q64 25 71 34Z M146 42 L147 20 Q136 25 129 34Z", "#BE5D28", Iron, 2.7);
                Shape(d, "M57 37 L56 26 L64 33Z M143 37 L144 26 L136 33Z", "#FFAC37");
                Shape(d, "M49 54 Q70 34 100 34 Q129 34 151 54 Q127 45 100 46 Q73 45 49 54Z", "#7593A0");
                Shape(d, "M40 83 Q100 61 160 83 L161 156 H38Z", "#2A404A");
                Gleam(d, "M45 70 L58 73 M43 80 L56 79 M155 70 L142 73 M157 80 L144 79", "#F3AC43", 3.1);
                Gleam(d, "M62 63 Q69 53 77 63 M123 63 Q131 53 138 63", Iron, 9);
                Gleam(d, "M62 63 Q69 53 77 63 M123 63 Q131 53 138 63", "#FFDA5F", 4.6);
                Shape(d, "M94 62 Q100 58 106 62 L100 68Z", "#FFB84D", Iron, 2.7);
                Jewel(d, 100, 39, .83, 0, "#FA8751", "#FFF084", "#D13B2F", Iron);
                Gleam(d, "M85 41 L78 43 M115 41 L122 43", "#FFCA60", 3.2);

                // Thick brass staves and riveted feet.
                for (int side = 0; side < 2; side++)
                {
                    Place(d, 38 + side * 124, 0, 1);
                    Box(d, -12, 87, 24, 72, 9, "#3B5668", Iron, 3.8);
                    Box(d, -14, 88, 28, 13, 4, "#F3B14C", Iron, 3.3);
                    Box(d, -14, 141, 28, 13, 4, "#E9A13A", Iron, 3.3);
                    Gleam(d, "M-5 108 V134", "#7896A7", 4.2);
                    Gleam(d, "M4 108 V134", "#233946", 4.2);
                    Gleam(d, "M-8 93 H2", "#FFE58C", 2.7);
                    d.Pop();
                }

                const string arch = "M45 158 V123 C45 55 155 55 155 123 V158Z";
                Paint(d, arch, bronze, Iron, 4);
                Gleam(d, "M53 118 Q56 92 80 82 M120 82 Q144 92 147 118", "#FFE487", 3.5);
                Gleam(d, "M46 126 H59 M141 126 H154 M52 99 L63 105 M148 99 L137 105 M72 80 L78 92 M128 80 L122 92", "#A95721", 3.1);
                const string opening = "M58 157 V124 C58 70 142 70 142 124 V157Z";
                Paint(d, opening, Gloss("#461F2A", "#843830", "#FF8031"), Iron, 4.1);
                Shape(d, "M61 123 Q61 90 100 89 Q136 90 139 123 Q129 101 100 101 Q71 101 61 123Z", "#511F2A");
                Shape(d, "M65 119 H79 M121 119 H135 M63 134 H75 M125 134 H137", null, "#FF8748", 2.5);
                Paint(d, "M88 73 Q100 69 112 73 L108 91 H92Z", bronze, Iron, 3.1);
                Dot(d, 100, 81, 4.1, 4.1, "#FFF5A1", "#B5712C", 1.9);
                var glow = new RadialGradientBrush(B("#DEFFBE45").Color, B("#00F98538").Color);
                glow.Freeze();
                d.DrawEllipse(glow, null, new Point(100, 136), 53, 53);
                // Nested asymmetric flame shapes leave the entrance dark at its edges.
                Shape(d, "M79 156 C63 145 69 128 81 117 Q81 130 88 128 C99 119 92 109 103 96 Q107 107 119 117 Q126 126 119 134 Q128 133 131 122 Q140 145 121 156Z", "#F95F21", "#AE3F26", 2.7);
                Shape(d, "M82 155 Q69 146 80 129 Q85 138 91 133 Q102 124 102 109 Q118 121 113 139 Q124 142 130 132 Q129 150 117 156Z", "#FFB921");
                Shape(d, "M91 156 Q78 147 91 137 Q90 145 96 142 Q104 137 103 125 Q122 146 110 156Z", "#FFF394");
                Spark(d, 118, 107, 4, "#FFECC0");
                Spark(d, 81, 109, 3, "#FFE169");

                Box(d, 34, 165, 39, 24, 8, "#435A68", Iron, 4);
                Box(d, 127, 165, 39, 24, 8, "#435A68", Iron, 4);
                Gleam(d, "M48 180 V187 M58 180 V187 M142 180 V187 M152 180 V187", Iron, 3.2);
                Box(d, 24, 151, 152, 24, 8, "#506978", Iron, 4.1);
                Box(d, 30, 153, 140, 8, 3, "#FBC352", Iron, 2.5);
                Box(d, 64, 155, 72, 24, 7, "#2D444F", Iron, 3.5);
                Gleam(d, "M73 164 V170 M81 164 V170 M119 164 V170 M127 164 V170", "#FBA937", 3.6);
                Star(d, 100, 167, 13.5, false);
                Dot(d, 48, 167, 3.2, 3.2, "#FFCB4C"); Dot(d, 152, 167, 3.2, 3.2, "#FFCB4C");

                // The tool and loose cut stones sit in front of the hearth.
                Place(d, 26, 132, 1, -28);
                Box(d, -5.5, -8, 11, 58, 5, "#BB6D36", Iron, 3.3);
                Gleam(d, "M-2 15 V40", "#F6AD59", 2.6);
                Box(d, -7, 40, 14, 10, 3, "#FABD4E", Iron, 2.9);
                Paint(d, "M-18 -9 L-10 -13 L15 -13 L22 -7 V8 L14 13 H-10 L-18 9Z", blueSteel, Iron, 3.6);
                Shape(d, "M-16 -6 L-10 -11 V11 L-16 7Z M14 -10 L20 -6 V6 L14 10Z", "#90AEB9");
                Box(d, -4, -14, 11, 28, 2, "#FFD064", Iron, 2.6);
                d.Pop();
                Jewel(d, 157, 175, 1.18, -13, "#4CEFD6", "#BCFFF1", "#1AA79A", Iron);
                Jewel(d, 177, 181, .77, 14, "#CC94FF", "#F2D9FF", "#7759C6", Iron);
                Spark(d, 172, 151, 8.5, "#FFF27C", "#CE7E27");
                Spark(d, 19, 175, 6.7, "#FFBE48");
            }
        }
    }
}
