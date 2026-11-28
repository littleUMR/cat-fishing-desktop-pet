using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

partial class Pet {
 [StructLayout(LayoutKind.Sequential)] struct SurfacePoint { public int X,Y; public SurfacePoint(int x,int y){X=x;Y=y;} }
 [StructLayout(LayoutKind.Sequential)] struct SurfaceSize { public int Width,Height; public SurfaceSize(int w,int h){Width=w;Height=h;} }
 [StructLayout(LayoutKind.Sequential,Pack=1)] struct AlphaBlend { public byte Operation,Flags,Opacity,Format; }
 [StructLayout(LayoutKind.Sequential)] struct DibInfo {public uint Size;public int Width,Height;public ushort Planes,BitCount;public uint Compression,ImageSize;public int XPixels,YPixels;public uint Used,Important;}
 [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
 [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
 [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc,IntPtr value);
 [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr value);
 [DllImport("gdi32.dll")] static extern IntPtr CreateDIBSection(IntPtr dc,ref DibInfo info,uint usage,out IntPtr bits,IntPtr section,uint offset);
 [DllImport("user32.dll",SetLastError=true)] static extern bool UpdateLayeredWindow(IntPtr window,IntPtr screen,ref SurfacePoint destination,ref SurfaceSize size,IntPtr source,ref SurfacePoint origin,int key,ref AlphaBlend blend,int flags);
 IntPtr surfaceDC,surfaceImage,previousSurface;Bitmap surfaceBitmap,logicalBitmap;Graphics surfaceGraphics,logicalGraphics;bool presenting;int lastSurfaceError;
 protected override CreateParams CreateParams { get { var value=base.CreateParams;value.ExStyle=(value.ExStyle|0x80000|0x80)&~0x40000;return value; } }
 void EnsureSurface(){
  if(surfaceBitmap!=null&&surfaceBitmap.Width==Width&&surfaceBitmap.Height==Height)return;
  ReleaseSurface();var info=new DibInfo{Size=(uint)Marshal.SizeOf(typeof(DibInfo)),Width=Width,Height=-Height,Planes=1,BitCount=32};IntPtr bits;
  surfaceDC=CreateCompatibleDC(IntPtr.Zero);surfaceImage=CreateDIBSection(surfaceDC,ref info,0,out bits,IntPtr.Zero,0);
  if(surfaceImage==IntPtr.Zero)throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
  previousSurface=SelectObject(surfaceDC,surfaceImage);surfaceBitmap=new Bitmap(Width,Height,Width*4,PixelFormat.Format32bppPArgb,bits);surfaceGraphics=Graphics.FromImage(surfaceBitmap);
  logicalBitmap=new Bitmap(340,210,PixelFormat.Format32bppPArgb);logicalGraphics=Graphics.FromImage(logicalBitmap);
 }
 void PresentSurface(){
  if(hiddenForFullscreen||presenting||!IsHandleCreated||IsDisposed||WindowState==FormWindowState.Minimized)return;
  presenting=true;try{EnsureSurface();logicalGraphics.Clear(Color.Transparent);RenderScene(logicalGraphics);logicalGraphics.Flush();surfaceGraphics.Clear(Color.Transparent);surfaceGraphics.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;surfaceGraphics.DrawImage(logicalBitmap,new Rectangle(0,0,Width,Height));surfaceGraphics.Flush();var destination=new SurfacePoint(Left,Top);var size=new SurfaceSize(Width,Height);var origin=new SurfacePoint(0,0);var blend=new AlphaBlend{Opacity=255,Format=1};lastSurfaceError=UpdateLayeredWindow(Handle,IntPtr.Zero,ref destination,ref size,surfaceDC,ref origin,0,ref blend,2)?0:Marshal.GetLastWin32Error();}finally{presenting=false;}
 }
 void ReleaseSurface(){if(logicalGraphics!=null){logicalGraphics.Dispose();logicalGraphics=null;}if(logicalBitmap!=null){logicalBitmap.Dispose();logicalBitmap=null;}if(surfaceGraphics!=null){surfaceGraphics.Dispose();surfaceGraphics=null;}if(surfaceBitmap!=null){surfaceBitmap.Dispose();surfaceBitmap=null;}if(surfaceDC!=IntPtr.Zero){if(previousSurface!=IntPtr.Zero)SelectObject(surfaceDC,previousSurface);if(surfaceImage!=IntPtr.Zero)DeleteObject(surfaceImage);DeleteDC(surfaceDC);}surfaceDC=surfaceImage=previousSurface=IntPtr.Zero;}
 protected override void OnHandleDestroyed(EventArgs e){ReleaseSurface();base.OnHandleDestroyed(e);}
}
