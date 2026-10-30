using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

static class RoomCode {
 static bool IsLocal(byte[] b){return b.Length==4&&(b[0]==10||(b[0]==172&&b[1]>=16&&b[1]<=31)||(b[0]==192&&b[1]==168)||(b[0]==169&&b[1]==254));}
 public static string Encode(string address){IPAddress ip;if(!IPAddress.TryParse(address,out ip)||!IsLocal(ip.GetAddressBytes()))throw new ArgumentException("请先连接局域网或 Wi-Fi，再创建房间。");var b=ip.GetAddressBytes();return b[0].ToString("X2")+b[1].ToString("X2")+"-"+b[2].ToString("X2")+b[3].ToString("X2");}
 public static string Decode(string code){string text=(code??"").Trim().Replace("-","").Replace(" ","");uint value;if(text.Length!=8||!uint.TryParse(text,System.Globalization.NumberStyles.HexNumber,System.Globalization.CultureInfo.InvariantCulture,out value))throw new ArgumentException("请输入房主提供的 8 位房间号，例如 C0A8-0105。");var b=new[]{(byte)(value>>24),(byte)(value>>16),(byte)(value>>8),(byte)value};if(!IsLocal(b))throw new ArgumentException("房间号无效，请向房主重新确认。");return new IPAddress(b).ToString();}
 public static string LocalAddress(){string fallback=null;foreach(var adapter in NetworkInterface.GetAllNetworkInterfaces()){if(adapter.OperationalStatus!=OperationalStatus.Up||(adapter.NetworkInterfaceType!=NetworkInterfaceType.Ethernet&&adapter.NetworkInterfaceType!=NetworkInterfaceType.Wireless80211))continue;var properties=adapter.GetIPProperties();foreach(var address in properties.UnicastAddresses){if(address.Address.AddressFamily!=AddressFamily.InterNetwork||!IsLocal(address.Address.GetAddressBytes()))continue;if(properties.GatewayAddresses.Count>0)return address.Address.ToString();if(fallback==null)fallback=address.Address.ToString();}}if(fallback!=null)return fallback;throw new ArgumentException("请先连接局域网或 Wi-Fi，再创建房间。");}
}
