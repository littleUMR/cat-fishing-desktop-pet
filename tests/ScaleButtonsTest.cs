using System;using System.Drawing;using System.Reflection;using System.Windows.Forms;
partial class Pet {
 public static void CheckScaleButtons(){using(var pet=new Pet()){
 pet.timer.Stop();pet.input.Dispose();pet.OpenMenu();pet.pageName="设置";pet.RenderPage();
 foreach(int percent in PetScaleOptions){
 Control button=null;
 foreach(Control row in pet.content.Controls)foreach(Control child in row.Controls)if(child is PondButton&&child.Text==percent+"%")button=child;
 if(button==null||!button.Enabled||!button.Visible)throw new Exception("Missing active button "+percent);
 if(!button.Parent.ClientRectangle.Contains(button.Bounds))throw new Exception("Clipped button "+percent);
 typeof(Control).GetMethod("OnClick",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(button,new object[]{EventArgs.Empty});
 if(pet.data.PetScalePercent!=percent||pet.LoadSave().PetScalePercent!=percent||pet.Width!=340*percent/100||pet.Height!=210*percent/100)throw new Exception("Click did not resize/save "+percent);
 using(var bmp=new Bitmap(pet.menu.Width,pet.menu.Height)){pet.menu.DrawToBitmap(bmp,new Rectangle(Point.Empty,bmp.Size));bmp.Save(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"尺寸按钮-"+percent+".png"));}
 Console.WriteLine("PASS button click / visible / bounds / resize / save: "+percent);
 }
 pet.menu.Close();
 }}
}
class ScaleButtonsTest{[STAThread]static int Main(){try{Pet.CheckScaleButtons();return 0;}catch(Exception e){Console.Error.WriteLine(e);return 1;}}}