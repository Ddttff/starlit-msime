using System;
using System.IO;
using System.Drawing;

static partial class Starlit {
    static void Main() {
        Directory.CreateDirectory(Dst + "assets");
        Midnight.Render(Dst + "assets/midnight.png");
        using (var cat = new Bitmap("art/night-cascade.png"))
        using (var tail = new Bitmap("art/night-art.png")) {
            if (cat.Size != new Size(809, 1942) || tail.Size != new Size(1774, 887))
                throw new InvalidDataException("Unexpected artwork dimensions. Check the art directory.");
            Encode(cat, "head");
            Encode(cat, "hair");
            Encode(tail, "tail");
        }
    }
}
