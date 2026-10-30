using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Text;
using System.Threading;

class RoomPlayer { public int Id, Inputs, Fish, Skin, Body, Clothes, CatchType=-1; public long CatchAt; public string Name; public TcpClient Socket; public StreamWriter Writer; }
class RoomServer {
 public const int Capacity=6;
 readonly TcpListener listener; readonly object gate=new object(); readonly List<RoomPlayer> players=new List<RoomPlayer>(); int next=1; bool running=true;
 public RoomServer(int port){listener=new TcpListener(IPAddress.Any,port);listener.Start();new Thread(Accept){IsBackground=true}.Start();}
 void Accept(){while(running){try{var socket=listener.AcceptTcpClient();new Thread(()=>Handle(socket)){IsBackground=true}.Start();}catch{break;}}}
 void Handle(TcpClient socket){RoomPlayer p=null;try{socket.NoDelay=true;var stream=socket.GetStream();var read=new StreamReader(stream,Encoding.UTF8);var write=new StreamWriter(stream,new UTF8Encoding(false)){AutoFlush=true};string first=read.ReadLine();if(first==null||!first.StartsWith("JOIN\t"))return;string name=Encoding.UTF8.GetString(Convert.FromBase64String(first.Substring(5)));if(name.Length>16)name=name.Substring(0,16);if(name.Trim().Length==0)name="小猫";lock(gate){if(players.Count>=Capacity){write.WriteLine("FULL");return;}p=new RoomPlayer{Id=next++,Name=name,Socket=socket,Writer=write};players.Add(p);write.WriteLine("ID\t"+p.Id);Broadcast();}string line;while((line=read.ReadLine())!=null){var a=line.Split('\t');lock(gate){if(a[0]=="NAME"&&a.Length==2){string renamed=Encoding.UTF8.GetString(Convert.FromBase64String(a[1])).Trim();if(renamed.Length>16)renamed=renamed.Substring(0,16);if(renamed.Length>0)p.Name=renamed;}else if(a[0]=="INPUT")p.Inputs++;else if(a[0]=="CATCH"&&a.Length==2){int x;if(int.TryParse(a[1],out x)&&x>=0&&x<GameBalance.FishNames.Length){p.Fish++;p.CatchType=x;p.CatchAt=DateTime.UtcNow.Ticks;}}else if(a[0]=="SKIN"&&a.Length==2){int x;if(int.TryParse(a[1],out x)&&x>=0&&x<GameBalance.SkinNames.Length)p.Skin=x;}else if(a[0]=="BODY"&&a.Length==2){int x;if(int.TryParse(a[1],out x)&&x>=0&&x<GameBalance.BodyNames.Length)p.Body=x;}else if(a[0]=="CLOTHES"&&a.Length==2){int x;if(int.TryParse(a[1],out x)&&x>=0&&x<GameBalance.ClothesNames.Length)p.Clothes=x;}Broadcast();}}}catch{}finally{lock(gate){if(p!=null)players.Remove(p);Broadcast();}socket.Close();}}
 void Broadcast(){var sb=new StringBuilder("STATE");foreach(var p in players)sb.Append('\t').Append(p.Id).Append(',').Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(p.Name))).Append(',').Append(p.Inputs).Append(',').Append(p.Fish).Append(',').Append(p.Skin).Append(',').Append(p.CatchType).Append(',').Append(p.CatchAt).Append(',').Append(p.Body).Append(',').Append(p.Clothes);string msg=sb.ToString();foreach(var p in players.ToArray()){try{p.Writer.WriteLine(msg);}catch{}}}
 public void Close(){running=false;listener.Stop();lock(gate){foreach(var p in players.ToArray())p.Socket.Close();players.Clear();}}
}
class RoomClient {
 readonly TcpClient socket=new TcpClient(); readonly object gate=new object(); StreamWriter writer; readonly ConcurrentQueue<string> outgoing=new ConcurrentQueue<string>(); readonly AutoResetEvent ready=new AutoResetEvent(false); public int Id; public volatile bool Connected; public string Error=""; public List<RoomPlayer> Players=new List<RoomPlayer>();
 public RoomClient(string host,int port,string name){try{var pending=socket.BeginConnect(host,port,null,null);using(var wait=pending.AsyncWaitHandle){if(!wait.WaitOne(4000))throw new TimeoutException("连接超时");socket.EndConnect(pending);}}catch{socket.Close();throw;}socket.NoDelay=true;var stream=socket.GetStream();writer=new StreamWriter(stream,new UTF8Encoding(false)){AutoFlush=true};Connected=true;new Thread(Write){IsBackground=true}.Start();Send("JOIN\t"+Convert.ToBase64String(Encoding.UTF8.GetBytes(name)));new Thread(()=>Read(stream)){IsBackground=true}.Start();}
 void Read(Stream stream){try{var reader=new StreamReader(stream,Encoding.UTF8);string line;while((line=reader.ReadLine())!=null){var a=line.Split('\t');if(a[0]=="FULL"){Error="房间已满（最多6只猫）";break;}if(a[0]=="ID")Id=int.Parse(a[1]);if(a[0]=="STATE"){var list=new List<RoomPlayer>();for(int i=1;i<a.Length;i++){var p=a[i].Split(',');if(p.Length<7)continue;list.Add(new RoomPlayer{Id=int.Parse(p[0]),Name=Encoding.UTF8.GetString(Convert.FromBase64String(p[1])),Inputs=int.Parse(p[2]),Fish=int.Parse(p[3]),Skin=int.Parse(p[4]),CatchType=int.Parse(p[5]),CatchAt=long.Parse(p[6]),Body=p.Length>=8?int.Parse(p[7]):0,Clothes=p.Length>=9?int.Parse(p[8]):0});}lock(gate)Players=list;}}}catch{Error="连接已断开，请确认房主仍在线后重新加入。";}finally{Connected=false;ready.Set();socket.Close();}}
 public List<RoomPlayer> Snapshot(){lock(gate)return new List<RoomPlayer>(Players);}
 void Write(){try{while(Connected){ready.WaitOne();string message;while(outgoing.TryDequeue(out message))writer.WriteLine(message);}}catch{Connected=false;socket.Close();}}
 public void Send(string msg){if(Connected){outgoing.Enqueue(msg);ready.Set();}}
 public void Close(){Connected=false;ready.Set();socket.Close();}
}




