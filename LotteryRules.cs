using System;
using System.Drawing;
using System.Windows.Forms;

partial class Pet {
 void ShowLotteryRules(){
  using(var dialog=new PondPopup{Text="抽奖规则",ClientSize=new Size(500,430),FormBorderStyle=FormBorderStyle.None,StartPosition=FormStartPosition.CenterParent,ShowInTaskbar=false,TopMost=true,BackColor=paper,KeyPreview=true})
  using(var frameArt=windowArt==null?null:new Bitmap(windowArt,new Size(500,430))){
   dialog.BackgroundImage=frameArt;dialog.BackgroundImageLayout=ImageLayout.None;dialog.Region=CreatePopupShape(frameArt);
   var title=MakeLabel("抽奖规则",29,49,165,27,true);title.Font=new Font("Microsoft YaHei UI",12,FontStyle.Bold);dialog.Controls.Add(title);
   var close=MakeButton("×",25,24,false);close.Location=new Point(463,48);close.Click+=(s,e)=>dialog.Close();dialog.Controls.Add(close);
   var cost=MakeLabel("单抽 500 金币   ·   十连 5000 金币",32,105,436,28,true);cost.TextAlign=ContentAlignment.MiddleCenter;dialog.Controls.Add(cost);
   var odds=new PondCard{Left=32,Top=145,Width=436,Height=80};dialog.Controls.Add(odds);
   var heading=MakeLabel("基础概率",12,6,412,22,false);heading.TextAlign=ContentAlignment.MiddleCenter;odds.Controls.Add(heading);
   string[] rates={"55%","28%","12%","4%","1%"};
   for(int i=0;i<5;i++){var label=MakeLabel(GameBalance.QualityNames[i]+"\n"+rates[i],8+i*84,30,84,42,false);label.TextAlign=ContentAlignment.MiddleCenter;label.ForeColor=QualityColor(i);odds.Controls.Add(label);}
   dialog.Controls.Add(MakeLabel("20 抽内保底稀有及以上 · 80 抽内保底传说",40,238,420,25,true));
   dialog.Controls.Add(MakeLabel("重复装扮返还 100～200 金币",40,269,420,23,false));
   dialog.Controls.Add(MakeLabel("保底触发时提升品质；同品质可抽装扮等概率。",40,296,420,23,false));
   var confirm=MakeButton("知道啦",128,34,true);confirm.Location=new Point(186,337);confirm.Click+=(s,e)=>dialog.Close();dialog.Controls.Add(confirm);
   dialog.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape||e.KeyCode==Keys.Enter){e.Handled=true;dialog.Close();}};
   dialog.ShowDialog(menu);
  }
 }
}
