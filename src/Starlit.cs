// Build with the 64-bit .NET Framework compiler, from the workspace root.
// All coordinates for the face are in the original upright, 809px wide artwork.
using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Runtime.InteropServices;

static partial class Starlit {

    const string Dst = "skin/jiqi-night-starlit-v2/";
    static Color Ink(int rgb) { return Color.FromArgb(255,Color.FromArgb(rgb)); }
    static float Ease(float v) {
        v = Math.Max(0,Math.Min(1,v)); return v*v*(3-2*v);
    }
    static float Pulse(float t,float a,float b,float c,float d) {
        return Ease((t-a)/(b-a)) * Ease((d-t)/(d-c));
    }
    static float Perk(float t) {
        // A quick lift and a smaller follow-through, hinged at the base.
        return Pulse(t,0,4,4,9) - .23f*Pulse(t,7,10,10,15);
    }
    static void Star(Graphics g,float x,float y,float r,int color) {
        if (r<.1f) return;
        using (var glow = new GraphicsPath()) {
            glow.AddEllipse(x-r*1.28f,y-r*1.28f,2.56f*r,2.56f*r);
            using(var b=new PathGradientBrush(glow)) {
                b.CenterColor=Color.FromArgb(148,Ink(color));
                b.SurroundColors=new[]{Color.FromArgb(0,Ink(color))};
                g.FillPath(b,glow);
            }
        }
        using(var p=new GraphicsPath()) {
            float s=.11f*r;
            p.AddBezier(x,y-r,x+s,y-s,x+s,y-s,x+.77f*r,y);
            p.AddBezier(x+.77f*r,y,x+s,y+s,x+s,y+s,x,y+r);
            p.AddBezier(x,y+r,x-s,y+s,x-s,y+s,x-.77f*r,y);
            p.AddBezier(x-.77f*r,y,x-s,y-s,x-s,y-s,x,y-r);
            using(var b=new SolidBrush(Ink(color))) g.FillPath(b,p);
            g.FillEllipse(Brushes.White,x-s,y-s,2*s,2*s);
        }
    }
    static void Ear(Graphics g,bool right,float motion) {
        var state=g.Save();
        if(right){g.TranslateTransform(794,-7);g.ScaleTransform(-1,1);}
        // The ear root sits under the braided bun and fringe.
        g.TranslateTransform(224,187); g.RotateTransform(-10.5f*motion);g.TranslateTransform(-224,-187);
        using(var outside=new GraphicsPath())
        using(var inner=new GraphicsPath())
        using(var fur=new GraphicsPath())
        using(var navy=new Pen(Ink(0x1f1849),6))
        using(var bright=new Pen(Ink(0xb4b9ff),4))
        using(var purple=new Pen(Ink(0x625093),3))
        using(var coat=new LinearGradientBrush(new Point(118,120),new Point(345,155),Ink(0x6866c4),Ink(0xbeb7ff)))
        using(var pink=new LinearGradientBrush(new Point(170,88),new Point(200,225),Ink(0xffa7be),Ink(0xffe1ec))) {
            outside.AddBezier(178,251,125,208,142,100,163,71);
            outside.AddBezier(163,71,169,60,175,58,192,64);
            outside.AddBezier(192,64,230,78,281,102,341,147);
            outside.AddLine(341,147,278,260);outside.CloseFigure();
            g.FillPath(coat,outside); g.DrawPath(navy,outside);
            g.DrawBezier(bright,152,116,164,57,178,64,204,75);
            inner.AddBezier(177,214,148,183,161,95,177,83);
            inner.AddBezier(177,83,190,77,236,129,265,170);
            inner.AddLine(265,170,189,227);inner.CloseFigure();
            g.FillPath(pink,inner);g.DrawPath(purple,inner);
            fur.AddBezier(208,230,194,229,182,220,175,210);
            fur.AddLine(175,210,194,207);
            fur.AddBezier(194,207,179,207,174,195,172,187);
            fur.AddLine(172,187,187,187);
            fur.AddLine(187,187,170,177);
            fur.AddBezier(170,177,181,163,190,156,204,154);
            fur.AddLine(204,154,191,129);
            fur.AddBezier(191,129,226,125,247,138,274,165);
            fur.AddLine(274,165,213,232);fur.CloseFigure();
            g.FillPath(Brushes.Snow,fur);g.DrawPath(purple,fur);
        }
        g.Restore(state);
    }
    static void EarOpening(GraphicsPath p,bool right) {
        using(var q=new GraphicsPath()) {
            q.AddLine(113,27,318,27);q.AddLine(318,27,318,127);
            if(right){
                q.AddBezier(318,127,290,136,262,151,240,173);
                q.AddLine(240,173,235,165);
                q.AddLine(235,165,204,215);
                q.AddBezier(204,215,181,195,154,190,113,211);
            }else{
                q.AddBezier(318,127,265,142,218,191,200,233);
                q.AddBezier(200,233,179,213,145,208,113,235);
            }
            q.CloseFigure();
            if(right) using(var flip=new Matrix(-1,0,0,1,794,-7)){q.Transform(flip);}
            p.AddPath(q,false);
        }
    }
    static void Eye(Graphics g, int x,int y,bool gold,float close,float dx,float dy) {
        var state=g.Save();
        g.TranslateTransform(x,y);
        if(!gold)g.ScaleTransform(-1,1);
        // Local +x runs towards the outer corner of each eye.
        using(var skin=new LinearGradientBrush(new Point(-5,-46),new Point(-5,51),Ink(0xfff9f4),Ink(0xffe8e9)))
        using(var mask=new GraphicsPath())
        using(var eye=new GraphicsPath())
        using(var line=new Pen(Ink(0x341331),3)) {
            mask.AddBezier(-48,-10,-29,-37,-12,-35,19,-35);
            mask.AddBezier(19,-35,40,-35,53,-23,81,-18);
            mask.AddBezier(81,-18,59,-5,65,23,24,39);
            mask.AddBezier(24,39,-12,51,-42,38,-48,-10);
            mask.CloseFigure();
            g.FillPath(skin,mask);
            float h=-17+36*close;
            eye.AddBezier(-43,h+5, -24,h-6+20*close,25,h-7+20*close,53,h+2);
            eye.AddBezier(53,h+2, 48,28,15,41,-8,39);
            eye.AddBezier(-8,39,-30,39,-41,23,-43,h+5);
            if(close<.94f) {
                var open=g.Save();g.SetClip(eye,CombineMode.Intersect);
                g.FillPath(Brushes.WhiteSmoke,eye);
                g.TranslateTransform(gold?dx:-dx,dy);
                using(var iris=new LinearGradientBrush(new Point(0,-18),new Point(0,40),
                        Ink(gold?0x8d4927:0x6e347e),Ink(gold?0xffda73:0xff9fdb)))
                using(var pupil=new SolidBrush(Ink(gold?0xad612b:0x903d84)))
                using(var sheen=new SolidBrush(Ink(gold?0xffefad:0xffc5ef))) {
                    g.FillEllipse(iris,-33,-25,67,65);
                    g.DrawEllipse(line,-33,-25,67,65);
                    g.FillEllipse(pupil,-5,-2,10,16);
                    g.FillEllipse(sheen,-19,24,40,17);
                    g.FillEllipse(Brushes.White,gold?-31:14,-10,16,10);
                    g.FillEllipse(Brushes.White,gold?18:-25,22,7,7);
                    Star(g,gold?17:-18,9,5+2*Math.Abs(dy),0xfff5df);
                }
                g.Restore(open);
            }
            using(var lashes=new GraphicsPath()) {
                lashes.AddBezier(-48,h+6,-21,h-17+28*close,28,h-16+28*close,54,h-6);
                lashes.AddLine(54,h-6,69,h-10);
                lashes.AddLine(69,h-10,54,h+5);
                lashes.AddBezier(54,h+5,18,h-2+20*close,-21,h+2+20*close,-48,h+6);
                using(var b=new SolidBrush(Ink(0x271028)))g.FillPath(b,lashes);
            }
            g.DrawLine(line,42,h-5+close*5,51,h-13+close*5);
        }
        g.Restore(state);
    }
    static void Face(Graphics g,Bitmap source,int t) {
        g.TranslateTransform(4,214);g.RotateTransform(-90);g.ScaleTransform(.262f,.280f);
        float a=Perk(t-1)+.73f*Perk(t-68)+.64f*Perk(t-152);
        float b=.65f*Perk(t-5)+Perk(t-100)+.62f*Perk(t-154);
        Ear(g,false,a);Ear(g,true,b);
        using(var ears=new GraphicsPath()) {
            var saved=g.Save();
            EarOpening(ears,false);EarOpening(ears,true);
            g.SetClip(ears,CombineMode.Exclude);
            g.DrawImageUnscaled(source,0,0);
            g.Restore(saved);
        }
        float blink=Pulse(t,27,29,31,34)+Pulse(t,118,120,121,124)+Pulse(t,128,130,131,134);
        float wink=Pulse(t,71,74,79,83);
        float glance=Pulse(t,5,10,27,31)+Pulse(t,101,105,118,121);
        float left=Pulse(t,47,51,71,75)-Pulse(t,152,157,177,182);
        Eye(g,326,363,false,blink+wink,6*left,7*glance);
        Eye(g,482,356,true,blink,6*left,7*glance);
        float smile=Pulse(t,69,74,80,84);
        if(smile>0){
            using(var bMouth=new SolidBrush(Ink(0xa33555)))
            using(var bTongue=new SolidBrush(Ink(0xff91a5))) {
                g.FillEllipse(bMouth,394,417,22,14*smile);
                g.FillEllipse(bTongue,397,418+5*smile,15,6*smile);
            }
        }
        Star(g,559,224,34*Pulse(t,2,8,9,15),0xfff4bd);
        Star(g,613,260,19*Pulse(t,7,11,11,17),0xfff8eb);
        Star(g,405,478,24*Pulse(t,73,78,78,84),0xfff4bd);
        Star(g,724,928,21*Pulse(t,46,51,51,56),0xfff8e6);
        Star(g,729,1230,17*Pulse(t,50,55,56,61),0xffe3ff);
        Star(g,69,1300,21*Pulse(t,151,157,157,164),0xfff4cb);
        Star(g,82,1647,18*Pulse(t,156,162,163,168),0xfff8ff);
    }
    static void Tail(Graphics g,Bitmap art,int t){
        g.TranslateTransform(17,108);g.ScaleTransform(.2f,.2f);g.TranslateTransform(-1448,-399);
        float angle=10*Pulse(t,0,21,25,46)-8*Pulse(t,31,48,49,64)+
                  6*Pulse(t,51,65,67,78)-3*Pulse(t,68,78,78,91)
                  +12*Pulse(t,99,111,111,125)-5*Pulse(t,115,126,128,144);
        var state=g.Save();
        using(var leg=new GraphicsPath()){
            leg.AddPolygon(new[]{new Point(1370,0),new Point(1774,0),new Point(1774,530),
                new Point(1630,547),new Point(1520,566),new Point(1370,589)});
            var joint=g.Save();
            g.TranslateTransform(1570,552);g.RotateTransform(angle);g.TranslateTransform(-1570,-552);
            g.SetClip(leg,CombineMode.Exclude);
            g.TranslateTransform(0,-10);g.DrawImageUnscaled(art,0,0);
            g.Restore(joint);g.SetClip(leg);g.DrawImageUnscaled(art,0,0);
        }
        g.Restore(state);
        Star(g,1585,140,44*Pulse(t,8,20,20,33),0xfff8d3);
        Star(g,1673,197,20*Pulse(t,17,26,26,38),0xffe6fc);
    }
    static byte[] Big(int n) {return new[]{(byte)(n>>24),(byte)(n>>16),(byte)(n>>8),(byte)n};}
    static byte[] Join(params byte[][] pieces) {
        using(var s=new MemoryStream()){foreach(var p in pieces)s.Write(p,0,p.Length);return s.ToArray();}
    }
    static void Chunk(BinaryWriter w,string type,byte[] data) {
        byte[] body=Join(Encoding.ASCII.GetBytes(type),data);
        uint crc=0xffffffff;
        foreach(byte v in body) {
            crc^=v;
            for(int i=0;i<8;i++)crc=(crc>>1)^((crc&1)!=0?0xedb88320u:0u);
        }
        w.Write(Big(data.Length));w.Write(body);w.Write(Big((int)~crc));
    }
    static Rectangle Changed(Bitmap frame,ref int[] last) {
        int w=frame.Width,h=frame.Height;
        var box=new Rectangle(0,0,w,h);
        var bits=frame.LockBits(box,ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
        var pixels=new int[w*h];
        Marshal.Copy(bits.Scan0,pixels,0,pixels.Length);frame.UnlockBits(bits);
        var prev=last;last=pixels;
        if(prev==null)return box;
        int l=w,r=0,top=h,bot=0;
        for(int j=0;j<pixels.Length;j++)if(pixels[j]!=prev[j]){
            l=Math.Min(l,j%w);r=Math.Max(r,1+j%w);top=Math.Min(top,j/w);bot=1+j/w;
        }
        return r==0?Rectangle.Empty:Rectangle.FromLTRB(l,top,r,bot);
    }
    sealed class Key {
        public Rectangle rect;
        public byte[] data;
        public int ticks;
    }
    static void Encode(Bitmap art,string name) {
        bool head=name!="tail",hair=name=="hair";
        int w=head?(hair?372:180):81,h=216,fps=head?25:30,period=head?200:150;
        var keys=new List<Key>();
        int[] last=null;
        byte[] header=null;
        for(int t=0;t<period;t++){
            if(hair && t!=0 && !(t>=46 && t<=61) && !(t>=151 && t<=168)){
                keys[keys.Count-1].ticks++;continue;
            }
            using(var canvas=new Bitmap(w,h,PixelFormat.Format32bppArgb)){
                using(var g=Graphics.FromImage(canvas)){
                    g.InterpolationMode=InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode=SmoothingMode.AntiAlias;
                    g.PixelOffsetMode=PixelOffsetMode.HighQuality;
                    if(hair)g.TranslateTransform(-180,0);
                    if(head)Face(g,art,t);else Tail(g,art,t);
                }
                // APNG SOURCE updates replace the bounding box, including transparent pixels.
                var rect=Changed(canvas,ref last);
                if(rect.IsEmpty){keys[keys.Count-1].ticks++;continue;}
                using(var patch=canvas.Clone(rect,PixelFormat.Format32bppArgb))
                using(var stream=new MemoryStream()){
                    patch.Save(stream,ImageFormat.Png);
                    var raw=stream.ToArray();
                    var data=new List<byte>();
                    for(int j=8;j<raw.Length;){
                        int len=raw[j+1]*65536+raw[j+2]*256+raw[j+3];
                        string type=Encoding.ASCII.GetString(raw,j+4,4);
                        byte[] part=new byte[len];Array.Copy(raw,j+8,part,0,len);
                        if(type=="IHDR" && header==null)header=part;
                        if(type=="IDAT")data.AddRange(part);
                        j+=len+12;
                    }
                    keys.Add(new Key{data=data.ToArray(),ticks=1,rect=rect});
                }
            }
        }
        Console.WriteLine("{0}: {1} frames, decoded {2} MiB",name,keys.Count,w*h*4*keys.Count/1048576);
        if(w*h*4*keys.Count>64*1024*1024)throw new Exception("Animation exceeds decoder limit");
        using(var output=new BinaryWriter(File.Create(Dst+"assets/"+name+".png"))){
            int seq=0;
            output.Write(new byte[]{137,80,78,71,13,10,26,10});
            Chunk(output,"IHDR",header);Chunk(output,"acTL",Join(Big(keys.Count),Big(0)));
            foreach(var key in keys){
                var r=key.rect;
                Chunk(output,"fcTL",Join(Big(seq++),Big(r.Width),Big(r.Height),Big(r.X),Big(r.Y),
                    new byte[]{0,(byte)key.ticks,0,(byte)fps,0,0}));
                if(seq==1)Chunk(output,"IDAT",key.data);
                else Chunk(output,"fdAT",Join(Big(seq++),key.data));
            }
            Chunk(output,"IEND",new byte[0]);
        }
    }
}
