using System.Drawing;
using System.Drawing.Drawing2D;
public static class Midnight {
 static Color C(int rgb){return Color.FromArgb(255,Color.FromArgb(rgb));}
 static void Star(Graphics g,int x,int y,int r,int color){
  int a=r/4;
  using(var b=new SolidBrush(C(color)))g.FillPolygon(b,new Point[]{
    new Point(x,y-r),new Point(x+a,y-a),new Point(x+r,y),new Point(x+a,y+a),
    new Point(x,y+r),new Point(x-a,y+a),new Point(x-r,y),new Point(x-a,y-a)});
 }
 public static void Render(string file){
  using(var img=new Bitmap(192,144))
  using(var g=Graphics.FromImage(img)){
   g.SmoothingMode=SmoothingMode.AntiAlias;
   using(var path=new GraphicsPath()){
    path.AddArc(3,3,38,38,180,90);path.AddArc(150,3,38,38,270,90);
    path.AddArc(150,102,38,38,0,90);path.AddArc(3,102,38,38,90,90);path.CloseFigure();
    using(var bg=new LinearGradientBrush(new Point(0,2),new Point(0,142),C(0x30284F),C(0x19182F)))
    using(var gradient=new LinearGradientBrush(new Point(2,0),new Point(190,0),C(0x9988EF),C(0xE7ACF6)))
    using(var dark=new Pen(C(0x17132F),6))
    using(var line=new Pen(gradient,2.6f)){
     g.FillPath(bg,path);g.DrawPath(dark,path);g.DrawPath(line,path);
    }
   }
   using(var crescent=new GraphicsPath(FillMode.Winding)){
    crescent.AddEllipse(158,10,23,23);
    g.SetClip(crescent);
    using(var cut=new GraphicsPath()){
     cut.AddEllipse(165,6,22,22);g.SetClip(cut,CombineMode.Exclude);
     using(var moon=new SolidBrush(C(0xFFE2A9)))g.FillRectangle(moon,157,9,26,26);
    }
    g.ResetClip();
   }
   Star(g,176,16,5,0xFFF0D4);Star(g,20,20,9,0xD9BFFF);
   Star(g,21,121,12,0xFFDF9D);Star(g,30,109,5,0xBCA7FF);
   Star(g,172,123,8,0xC3B8FF);
   // Preserve the original PNG round trip before adding the hair margins.
   using(var buffer=new System.IO.MemoryStream()){
    img.Save(buffer,System.Drawing.Imaging.ImageFormat.Png);
    buffer.Position=0;
    using(var layer=new Bitmap(buffer))
    using(var panel=new Bitmap(192,288))
    using(var canvas=Graphics.FromImage(panel)){
     canvas.DrawImageUnscaled(layer,0,72);
     panel.Save(file,System.Drawing.Imaging.ImageFormat.Png);
    }
   }
  }
 }
}
