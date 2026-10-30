using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

sealed class InputMonitor : IDisposable {
 public struct InputEvent {public int Key,X,Y,Button;public IntPtr Window;}
 public const int MouseClick=0x10000;
 readonly ConcurrentQueue<InputEvent> events=new ConcurrentQueue<InputEvent>();readonly HashSet<int> down=new HashSet<int>();
 [StructLayout(LayoutKind.Sequential)] struct MousePoint {public int X,Y;}
 [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(MousePoint point);
 delegate IntPtr Hook(int code,IntPtr message,IntPtr data);
 readonly Thread worker;Hook keyboard,mouse;IntPtr keyboardHook,mouseHook;uint threadId;volatile bool stopping;int queued;
 [DllImport("user32.dll",SetLastError=true)] static extern IntPtr SetWindowsHookEx(int type,Hook callback,IntPtr module,uint thread);
 [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr hook,int code,IntPtr message,IntPtr data);
 [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr hook);
 [DllImport("user32.dll")] static extern bool PostThreadMessage(uint thread,uint message,IntPtr w,IntPtr l);
 [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
 [DllImport("kernel32.dll",CharSet=CharSet.Auto)] static extern IntPtr GetModuleHandle(string name);
 public bool Available {get;private set;}
 public InputMonitor(){worker=new Thread(Run){IsBackground=true,Name="CatFishingInput"};worker.SetApartmentState(ApartmentState.STA);worker.Start();}
 void Run(){
  try{
   // Create this thread's message queue before exposing its id to Dispose.
   using(var context=new ApplicationContext()){
    keyboard=Keyboard;mouse=Mouse;keyboardHook=SetWindowsHookEx(13,keyboard,GetModuleHandle(null),0);mouseHook=SetWindowsHookEx(14,mouse,GetModuleHandle(null),0);Available=keyboardHook!=IntPtr.Zero&&mouseHook!=IntPtr.Zero;
    threadId=GetCurrentThreadId();if(!stopping)Application.Run(context);
   }
  }finally{Available=false;if(keyboardHook!=IntPtr.Zero)UnhookWindowsHookEx(keyboardHook);if(mouseHook!=IntPtr.Zero)UnhookWindowsHookEx(mouseHook);}
 }
 void Queue(InputEvent value){if(Interlocked.Increment(ref queued)<=256)events.Enqueue(value);else Interlocked.Decrement(ref queued);}
 IntPtr Keyboard(int code,IntPtr message,IntPtr data){if(code>=0){int msg=message.ToInt32(),key=Marshal.ReadInt32(data);if(msg==0x101||msg==0x105)down.Remove(key);else if((msg==0x100||msg==0x104)&&down.Add(key))Queue(new InputEvent{Key=key});}return CallNextHookEx(keyboardHook,code,message,data);}
 IntPtr Mouse(int code,IntPtr message,IntPtr data){if(code>=0){int msg=message.ToInt32();if(msg==0x201||msg==0x204||msg==0x207){var point=new MousePoint{X=Marshal.ReadInt32(data),Y=Marshal.ReadInt32(data,4)};Queue(new InputEvent{Key=MouseClick,Button=msg,X=point.X,Y=point.Y,Window=WindowFromPoint(point)});}}return CallNextHookEx(mouseHook,code,message,data);}
 public bool TryRead(out InputEvent value){if(events.TryDequeue(out value)){Interlocked.Decrement(ref queued);return true;}return false;}
 public void Dispose(){stopping=true;uint id=threadId;if(id!=0)PostThreadMessage(id,0x12,IntPtr.Zero,IntPtr.Zero);}
}
