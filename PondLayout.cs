using System;
using System.Drawing;

partial class Pet {
 // Each row is fitted to that pond's clear water; eleven keys stay on every row.
 static readonly Rectangle[,] PondRows={
  {new Rectangle(73,102,198,14),new Rectangle(73,116,198,14),new Rectangle(73,130,198,14),new Rectangle(73,144,198,14)},
  {new Rectangle(79,107,190,14),new Rectangle(76,121,196,14),new Rectangle(76,135,196,14),new Rectangle(84,149,180,14)},
  {new Rectangle(83,101,180,14),new Rectangle(80,115,190,14),new Rectangle(83,129,184,14),new Rectangle(92,143,170,14)},
  {new Rectangle(80,99,180,14),new Rectangle(79,113,190,14),new Rectangle(83,127,184,14),new Rectangle(92,141,170,14)},
  {new Rectangle(75,102,196,14),new Rectangle(72,116,202,14),new Rectangle(72,130,202,14),new Rectangle(78,144,190,14)}
 };
 int CurrentLayout {get{return data==null?0:Math.Max(0,Math.Min(4,data.Pond));}}
 static readonly Rectangle[] MouseAreas={new Rectangle(273,117,27,26),new Rectangle(274,121,26,25),new Rectangle(272,115,26,24),new Rectangle(271,113,24,23),new Rectangle(276,116,27,26)};
 Rectangle pond {get{var bounds=PondRows[CurrentLayout,0];for(int i=1;i<4;i++)bounds=Rectangle.Union(bounds,PondRows[CurrentLayout,i]);return Rectangle.Union(bounds,MouseAreas[CurrentLayout]);}}
 RectangleF KeyRectangle(int key){if(key==44)return MouseAreas[CurrentLayout];int visualRow=key/cols==3?0:key/cols+1;var row=PondRows[CurrentLayout,visualRow];float width=row.Width/(float)cols;return new RectangleF(row.X+key%cols*width,row.Y,width,row.Height);}
 PointF KeyPoint(int key){var cell=KeyRectangle(key);return new PointF(cell.X+cell.Width/2,cell.Y+cell.Height/2);}
 bool FishInsideWater(float x,float y,float margin){
  var bounds=pond;float worldY=bounds.Y+y;var mouse=MouseAreas[CurrentLayout];mouse.Inflate(-(int)Math.Ceiling(margin),-(int)Math.Ceiling(margin));if(mouse.Contains((int)(bounds.X+x),(int)worldY))return true;if(worldY<bounds.Top+margin||worldY>PondRows[CurrentLayout,3].Bottom-margin)return false;
  int row=0;while(row<3&&worldY>PondRows[CurrentLayout,row].Bottom)row++;
  var area=PondRows[CurrentLayout,row];if(worldY>=MouseAreas[CurrentLayout].Top&&worldY<=MouseAreas[CurrentLayout].Bottom)area.Width=MouseAreas[CurrentLayout].Right-area.Left;float worldX=bounds.X+x;return worldX>=area.Left+margin&&worldX<=area.Right-margin;
 }
}
