using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

partial class Pet {
 Region CreatePopupShape(Bitmap image){
  if(image==null){using(var rounded=RoundedPond(0,0,500,430,12))return new Region(rounded);}
  using(var outline=new GraphicsPath(FillMode.Winding)){
   var pixels=image.LockBits(new Rectangle(0,0,image.Width,image.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);
   try{var row=new byte[image.Width*4];for(int y=0;y<image.Height;y++){Marshal.Copy(IntPtr.Add(pixels.Scan0,y*pixels.Stride),row,0,row.Length);int start=-1;for(int x=0;x<=image.Width;x++){bool opaque=x<image.Width&&row[x*4+3]>=160;if(opaque&&start<0)start=x;else if(!opaque&&start>=0){outline.AddRectangle(new Rectangle(start,y,x-start,1));start=-1;}}}}
   finally{image.UnlockBits(pixels);}
   var shape=new Region(outline);using(var close=UiOutline(new Rectangle(463,48,25,24),12))shape.Union(close);return shape;
  }
 }
}
