using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

partial class Pet {
 Bitmap[] pondMotion;int motionPond=-1;
 void DrawAnimatedPond(Graphics graphics){
  if(pondMotion==null||motionPond!=data.Pond)PreparePondMotion();graphics.DrawImageUnscaled(pondMotion[frame%64],0,0);
 }
 void PreparePondMotion(){
  DisposePondMotion();motionPond=data.Pond;pondMotion=new Bitmap[64];const int w=340,h=210,stride=w*4;
  using(var source=new Bitmap(w,h,PixelFormat.Format32bppPArgb)){
   using(var g=Graphics.FromImage(source)){g.InterpolationMode=InterpolationMode.HighQualityBicubic;DrawPondArt(g,data.Pond,new Rectangle(0,55,340,150));}
   var bits=source.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);var original=new byte[stride*h];try{Marshal.Copy(bits.Scan0,original,0,original.Length);}finally{source.UnlockBits(bits);}
   var patches=new[]{new Rectangle(50,63,90,43),new Rectangle(6,106,48,48),new Rectangle(282,94,52,69),new Rectangle(222,166,100,39)};
   for(int f=0;f<64;f++){
    var pixels=(byte[])original.Clone();double phase=f*Math.PI*2/64;
    var water=pond;
    for(int y=water.Top;y<water.Bottom;y++)for(int x=water.Left;x<water.Right;x++){
     if(!FishInsideWater(x-water.X,y-water.Y,1))continue;
     float fade=Math.Min(1,Math.Min(y-water.Top,water.Bottom-y)/5f);
     float sx=x+(float)Math.Sin(y*.19+phase)*.9f*fade,sy=y+(float)Math.Sin(x*.12-phase)*.55f*fade;
     int xx=(int)sx,yy=(int)sy,d=y*stride+x*4,a=yy*stride+xx*4;float tx=sx-xx,ty=sy-yy;
     for(int c=0;c<4;c++)pixels[d+c]=(byte)((original[a+c]*(1-tx)+original[a+4+c]*tx)*(1-ty)+(original[a+stride+c]*(1-tx)+original[a+stride+4+c]*tx)*ty);
    }
    for(int patch=0;patch<patches.Length;patch++){
     Rectangle r=patches[patch];float wind=(float)(Math.Sin(phase+patch*.85)+.23*Math.Sin(phase*2+patch))*2.6f;
     for(int y=r.Top;y<r.Bottom;y++)for(int x=r.Left;x<r.Right;x++){
      float vertical=1-(y-r.Top)/(float)r.Height,horizontal=(float)Math.Sin(Math.PI*(x-r.Left)/r.Width);float shift=wind*vertical*vertical*horizontal*horizontal;
      float sx=Math.Max(0,Math.Min(w-2,x-shift));int left=(int)sx;float t=sx-left;int destination=y*stride+x*4,a=y*stride+left*4;
      for(int c=0;c<4;c++)pixels[destination+c]=(byte)(original[a+c]*(1-t)+original[a+4+c]*t);
     }
    }
    var image=new Bitmap(w,h,PixelFormat.Format32bppPArgb);pondMotion[f]=image;var output=image.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppPArgb);try{Marshal.Copy(pixels,0,output.Scan0,pixels.Length);}finally{image.UnlockBits(output);}
    using(var g=Graphics.FromImage(image)){
     g.SmoothingMode=SmoothingMode.AntiAlias;using(var clip=new GraphicsPath()){for(int row=0;row<4;row++)clip.AddRectangle(PondRows[CurrentLayout,row]);g.SetClip(clip);
      for(int ripple=0;ripple<3;ripple++){float age=(f/64f+ripple/3f)%1,rx=water.X+water.Width*(.23f+ripple*.26f),ry=water.Y+water.Height*(ripple==1?.7f:.35f),width=9+age*39;using(var light=new Pen(Color.FromArgb((int)(48*Math.Sin(age*Math.PI)),244,255,250),.85f)){g.DrawArc(light,rx-width/2,ry-width*.14f,width,width*.28f,12,145);g.DrawArc(light,rx-width/2,ry-width*.14f,width,width*.28f,195,105);}}
     }
    }
   }
  }
 }
 void DisposePondMotion(){if(pondMotion!=null){foreach(var image in pondMotion)if(image!=null)image.Dispose();pondMotion=null;}motionPond=-1;}
}
