using System.Text.RegularExpressions;
using System.Windows.Interop;
using System.Threading;
using Forms=System.Windows.Forms;
using System.Windows.Shapes;
using Path=System.IO.Path;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Input;
using System.Windows.Threading;
using System.Threading.Tasks;
using System.Text;
partial class Mauve {
 static Window w;
 static string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"MauveWidgets");
 static T Get<T>(string n) where T:class{return (T)w.FindName(n);}
 static void Txt(string n,string s){Get<TextBlock>(n).Text=s;}
 static Brush Color(string c){return (Brush)new BrushConverter().ConvertFromString(c);}
 static TextBlock Label(string s,double size,string color){
 return new TextBlock{Text=s,FontSize=size,Foreground=Color(color),VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center};}
 static DateTime month=DateTime.Today,day=DateTime.Today;
 static void Calendar(int delta){
 month=delta==0?DateTime.Today:month.AddMonths(delta);
 Get<Button>("Month").Content=month.ToString("MMMM yyyy");
 var grid=Get<UniformGrid>("Days");grid.Children.Clear();
 foreach(char a in "MTWTFSS")grid.Children.Add(Label(a.ToString(),11,"#AAAEB6"));
 var first=month.AddDays(1-month.Day);
 for(int i=0;i<42;i++){
 var dt=first.AddDays(i-((int)first.DayOfWeek+6)%7);
 bool today=dt==DateTime.Today;
 grid.Children.Add(new Border{Width=20,Height=20,CornerRadius=new CornerRadius(13),Background=today?Color("#EF574E"):null,Child=Label(dt.Day.ToString(),12,today?"White":dt.Month==month.Month?"#F9FAFC":"#737780")});
 }}
 static List<string> tasks=new List<string>();
 static string Read(string key){string p=Path.Combine(dir,key);return File.Exists(p)?File.ReadAllText(p):"";}
 static void Save(string key,string data){
 try{string p=Path.Combine(dir,key);File.WriteAllText(p+".tmp",data);if(File.Exists(p))File.Replace(p+".tmp",p,null);else File.Move(p+".tmp",p);}
 catch(IOException){w.Title="Mauve – save failed";Txt("Count","Save failed");}catch(UnauthorizedAccessException){Txt("Count","Save failed");}}
 static void ListTasks(bool save){
 var list=Get<StackPanel>("Tasks");list.Children.Clear();
 Txt("Count",tasks.Count(t=>t[0]=='1')+" / "+tasks.Count+" done");
 if(save && !preview)Save("tasks",string.Join("\n",tasks));
 foreach(var index in Enumerable.Range(0,tasks.Count)){
 var s=tasks[index];bool done=s[0]=='1';
 var row=new DockPanel{Height=22};
 var remove=new Button{Content="×",ToolTip="Delete task",FontSize=16};
 remove.Click+=delegate{tasks.RemoveAt(index);ListTasks(true);};
 DockPanel.SetDock(remove,Dock.Right);row.Children.Add(remove);
 var text=new TextBlock{Text=s.Substring(1),ToolTip=s.Substring(1),TextTrimming=TextTrimming.CharacterEllipsis,Width=185,Foreground=Color(done?"#91949E":"#F6F7FA")};
 if(done)text.TextDecorations=TextDecorations.Strikethrough;
 var check=new CheckBox{IsChecked=done,Content=text,VerticalAlignment=VerticalAlignment.Center,VerticalContentAlignment=VerticalAlignment.Center,Cursor=Cursors.Hand};
 check.Click+=delegate{tasks[index]=(done?"0":"1")+s.Substring(1);ListTasks(true);};
 row.Children.Add(check);list.Children.Add(row);
 }}
 static void Add(){
 var input=Get<TextBox>("Input");string s=input.Text.Trim().Replace("\n"," ").Replace("\r"," ");
 if(s.Length==0)return; tasks.Insert(0,"0"+s);input.Clear();ListTasks(true);input.Focus();}
 [DllImport("kernel32.dll")]static extern bool GetSystemTimes(out ulong idle,out ulong kernel,out ulong user);
 [DllImport("kernel32.dll")]static extern bool GlobalMemoryStatusEx([In,Out]ulong[] m);
 [DllImport("user32.dll")]static extern bool GetLastInputInfo([In,Out]uint[] t);
 static ulong pi,pt;static long rx,tx;static double active;static DateTime last=DateTime.UtcNow;
 static string Rate(double n){return n<0?"—":n>=1048576?(n/1048576).ToString("0.0")+" MB/s":(n/1024).ToString("0")+" KB/s";}
 [DllImport("psapi.dll")]static extern bool EmptyWorkingSet(IntPtr process);
 static DateTime trimmed=DateTime.MinValue;
 static void TrimMauve(){
 if((DateTime.UtcNow-trimmed).TotalSeconds<30)return;
 using(var proc=System.Diagnostics.Process.GetCurrentProcess()){
 long before=proc.WorkingSet64;
 GC.Collect();
 if(!EmptyWorkingSet(proc.Handle)){Txt("RamResult","Trim unavailable");return;}
 proc.Refresh();long mb=Math.Max(0,before-proc.WorkingSet64)/1048576;
 Txt("RamResult",mb==0?"No drop measured":"Mauve down "+mb+" MB");
 trimmed=DateTime.UtcNow;Get<Button>("ClearRam").IsEnabled=false;
 }}
 static ContextMenu MemoryMenu(){
 var usage=new List<Tuple<string,long>>();
 foreach(var proc in System.Diagnostics.Process.GetProcesses())using(proc){
 try{if(proc.Id>0)usage.Add(Tuple.Create(proc.ProcessName,proc.WorkingSet64));}
 catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}}
 var menu=new ContextMenu();
 menu.Items.Add(new MenuItem{Header="Top processes by working set",FontWeight=FontWeights.SemiBold,IsHitTestVisible=false});
 foreach(var p in usage.OrderByDescending(x=>x.Item2).Take(5)){
 var label=new DockPanel{Width=232};
 var value=new TextBlock{Text=(p.Item2/1048576).ToString("N0")+" MB"};DockPanel.SetDock(value,Dock.Right);
 label.Children.Add(value);label.Children.Add(new TextBlock{Text=p.Item1,TextTrimming=TextTrimming.CharacterEllipsis});
 menu.Items.Add(new MenuItem{Header=label,IsHitTestVisible=false});}
 menu.Items.Add(new Separator());
 var open=new MenuItem{Header="Open Task Manager"};
 open.Click+=delegate{try{System.Diagnostics.Process.Start(Path.Combine(Environment.SystemDirectory,"Taskmgr.exe"));}catch(System.ComponentModel.Win32Exception){Txt("RamResult","Use Ctrl + Shift + Esc");}};
 menu.Items.Add(open);return menu;}
 static void Meter(string name,int val,string color){
 var stack=new StackPanel();
 var ring=new Grid{Width=54,Height=54};
 ring.Children.Add(new Ellipse{Stroke=Color("#494A51"),StrokeThickness=5});
 if(val>0)ring.Children.Add(new Ellipse{Stroke=Color(color),StrokeThickness=5,StrokeDashArray=new DoubleCollection{Math.PI*49*val/500,40},RenderTransformOrigin=new Point(.5,.5),RenderTransform=new RotateTransform(-90)});
 ring.Children.Add(Label(val<0?"—":val+"%",14,"White"));
 stack.Children.Add(ring);var title=Label(name,12,"#D6D7DF");title.Margin=new Thickness(0,8,0,0);stack.Children.Add(title);
 if(name=="RAM"){
 stack.Background=Brushes.Transparent;stack.Cursor=Cursors.Hand;stack.ToolTip="Show top five memory users";
 stack.MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e){
 e.Handled=true;var menu=MemoryMenu();menu.PlacementTarget=Get<UniformGrid>("Meters");menu.Placement=PlacementMode.Bottom;menu.IsOpen=true;};}
 Get<UniformGrid>("Meters").Children.Add(stack);}
 static long minute=-1;
 static readonly DispatcherTimer clockTimer=new DispatcherTimer(DispatcherPriority.Normal);
 static void AlignClock(){
 clockTimer.Stop();
 var now=DateTime.Now;
 clockTimer.Interval=TimeSpan.FromMilliseconds(Math.Ceiling((TimeSpan.TicksPerMinute-now.Ticks%TimeSpan.TicksPerMinute)/(double)TimeSpan.TicksPerMillisecond));
 clockTimer.Start();
 Clock(now);}
 static string currentSky;
 static void PaintSky(int hour){
 string sky=hour<4||hour>=19?"NightSky":hour<9?"DawnSky":hour<16?"DaySky":"DuskSky";
 if(sky==currentSky)return;
 foreach(var name in new[]{"NightSky","DawnSky","DaySky","DuskSky"})
 Get<Canvas>(name).Visibility=name==sky?Visibility.Visible:Visibility.Collapsed;
 Get<Rectangle>("Shade").Visibility=sky=="NightSky"?Visibility.Collapsed:Visibility.Visible;
 string[] colors=sky=="DawnSky"?new[]{"#A56B86","#FFE5C1","#594E7E"}:
 sky=="DaySky"?new[]{"#4888AB","#E6FAFF","#185F7B"}:
 sky=="DuskSky"?new[]{"#994366","#FFB064","#492C60"}:
 new[]{"#284A7A","#6B92C0","#152F55"};
 Get<System.Windows.Shapes.Path>("Ridge").Fill=Color(colors[0]);
 Get<System.Windows.Shapes.Path>("Peaks").Fill=Color(colors[1]);
 Get<System.Windows.Shapes.Path>("Hills").Fill=Color(colors[2]);
 currentSky=sky;}
 static void Clock(DateTime now){
 long stamp=now.Ticks/TimeSpan.TicksPerMinute;
 if(minute==stamp)return;
 minute=stamp;
 PaintSky(now.Hour);
 Txt("Date",now.ToString("dddd, d MMMM"));
 Txt("Greeting",(now.Hour<4?"Late night":now.Hour<12?"Good morning":now.Hour<17?"Good afternoon":"Good evening")+(displayName.Length==0?"":", "+displayName));
 Txt("Time",now.ToString("h:mm",CultureInfo.InvariantCulture));Txt("Am",now.ToString("tt",CultureInfo.InvariantCulture));}
 static void Stats(){
 if((DateTime.UtcNow-trimmed).TotalSeconds>=30&&!Get<Button>("ClearRam").IsEnabled){Get<Button>("ClearRam").IsEnabled=true;Txt("RamResult","Mauve only");}
 var now=DateTime.Now;double sec=(DateTime.UtcNow-last).TotalSeconds;last=DateTime.UtcNow;
 if(day!=now.Date){day=now.Date;active=0;Calendar(0);}
 Clock(now);
 uint[] info={8,0};if(sec>0 && sec<20 && GetLastInputInfo(info) && unchecked((uint)Environment.TickCount-info[1])<60000)active+=sec;
 Txt("Screen",(int)(active/3600)+"h "+(int)(active/60)%60+"m");
 ulong idle,k,u;int cpu=-1;
 if(GetSystemTimes(out idle,out k,out u)){ulong total=k+u;if(pt!=0&&total>pt)cpu=(int)(100-100*(idle-pi)/(total-pt));pt=total;pi=idle;}
 ulong[] mem=new ulong[8];mem[0]=64;int ram=GlobalMemoryStatusEx(mem)?(int)(mem[0]>>32):-1;
 int disk=-1;try{var drive=new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory));disk=(int)(100-100*drive.TotalFreeSpace/drive.TotalSize);}catch(IOException){}
 var battery=System.Windows.Forms.SystemInformation.PowerStatus;
 int bat=battery.BatteryLifePercent>1 || battery.BatteryChargeStatus.HasFlag(System.Windows.Forms.BatteryChargeStatus.NoSystemBattery)?-1:(int)Math.Round(battery.BatteryLifePercent*100);
 Get<UniformGrid>("Meters").Children.Clear();Meter("CPU",cpu,"#409AFF");Meter("RAM",ram,"#BF72FF");Meter("Disk",disk,"#FFAA32");Meter("Battery",bat,"#41D667");
 try{long a=0,b=0;foreach(var nic in NetworkInterface.GetAllNetworkInterfaces().Where(n=>n.OperationalStatus==OperationalStatus.Up && n.NetworkInterfaceType!=NetworkInterfaceType.Loopback)){
 var st=nic.GetIPv4Statistics();a+=st.BytesReceived;b+=st.BytesSent;}
 bool valid=sec>0&&rx>0&&sec<=20;
 Txt("Down","↓ "+Rate(valid?(a-rx)/sec:-1));Txt("Up","↑ "+Rate(valid?(b-tx)/sec:-1));rx=a;tx=b;
 }catch(NetworkInformationException){Txt("Down","Offline");Txt("Up","");}}
 static void Persist(){Save("screen",day.ToString("yyyyMMdd")+" "+(int)active);}
 static bool preview,sample;
 static string Fetch(int i){
 string url=i==0?ForecastUrl():i==1?
 "https://github.com/users/"+Uri.EscapeDataString(githubUser)+"/contributions?from="+DateTime.Today.Year+"-01-01&to="+DateTime.Today.ToString("yyyy-MM-dd"):
 "https://leetcode.com/graphql/";
 var req=(HttpWebRequest)WebRequest.Create(url);
 req.UserAgent="MauveDesktop/1.0";req.Timeout=12000;req.ReadWriteTimeout=12000;req.AutomaticDecompression=DecompressionMethods.GZip;
 if(i==2){
 req.Method="POST";req.ContentType="application/json";req.Referer="https://leetcode.com/u/"+Uri.EscapeDataString(leetcodeUser)+"/";
 var query="query Activity($username: String!) { matchedUser(username:$username){submitStatsGlobal {acSubmissionNum { difficulty count }}} recentAcSubmissionList(username:$username, limit:100){timestamp titleSlug}}";
 var payload=new {query,variables=new {username=leetcodeUser}};
 using(var writer=new StreamWriter(req.GetRequestStream()))writer.Write(new JavaScriptSerializer().Serialize(payload));}
 using(var response=req.GetResponse())using(var reader=new StreamReader(response.GetResponseStream()))return reader.ReadToEnd();}
 static void Data(int i,string json){
 if(i==1){Github(json);return;}
 dynamic obj=new JavaScriptSerializer().DeserializeObject(json);
 if(i==0){dynamic c=obj["current"];int code=c["weather_code"];
 string desc=code==0?"Clear":code<3?"Partly cloudy":code==3?"Overcast":code<50?"Fog":code<60?"Drizzle":code<70?"Rain":code<80?"Snow":code<90?"Showers":"Storms";
 Txt("Sky",code==0?((int)c["is_day"]==0?"☾":"☀"):code<50?"☁":"☂");Txt("Temp",Math.Round((double)c["temperature_2m"])+"°C");Txt("Conditions",desc+"  ·  "+c["relative_humidity_2m"]+"% humidity");return;}
 dynamic data=obj["data"];
 foreach(dynamic row in data["matchedUser"]["submitStatsGlobal"]["acSubmissionNum"])if(row["difficulty"]=="All")Txt("Solved",row["count"]+" solved");
 var history=new HashSet<string>(Read(HistoryKey).Split('\n').Where(x=>x.Length>9));
 var epoch=new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc);
 object[] recent=data["recentAcSubmissionList"];
 foreach(dynamic sub in recent)history.Add(sub["timestamp"]+" "+sub["titleSlug"]);
 var dates=history.Select(x=>new{date=epoch.AddSeconds(double.Parse(x.Split(' ')[0])).ToLocalTime().Date,slug=x.Split(' ')[1],line=x}).OrderByDescending(x=>x.date).ToList();
 if(!preview)Save(HistoryKey,string.Join("\n",dates.Take(1000).Select(x=>x.line)));
 DateTime start=DateTime.Today.AddDays(-6);
 DateTime cutoff=recent.Length<20?DateTime.MinValue:epoch.AddSeconds(double.Parse((string)((dynamic)recent.Last())["timestamp"])).ToLocalTime().Date;
 int[] vals=Enumerable.Range(0,7).Select(j=>dates.Where(a=>a.date==start.AddDays(j)).Select(a=>a.slug).Distinct().Count()).ToArray();
 int unique=dates.Where(a=>a.date>=start&&a.date<=DateTime.Today).Select(a=>a.slug).Distinct().Count();
 Txt("Week",unique+(cutoff>=start?"+":"")+(unique==1?" distinct problem":" distinct problems")+"  ·  last 7 days");
 var bars=Get<UniformGrid>("Bars");bars.Children.Clear();
 for(int j=0;j<7;j++){
 var date=start.AddDays(j);int n=vals[j];bool partial=date<=cutoff;
 var bar=new StackPanel{VerticalAlignment=VerticalAlignment.Bottom,ToolTip=date.ToString("MMM d")+(partial?" · partial history":"")};
 bar.Children.Add(Label(partial&&n==0?"–":n+(partial?"+":""),12,"#D9DBE1"));
 bar.Children.Add(new Border{Height=3+36.0*n/Math.Max(1,vals.Max()),Width=22,CornerRadius=new CornerRadius(6),Margin=new Thickness(0,4,0,4),Background=Color(n==0?"#50525A":j==6?"#FFB338":"#DC9235")});
 bar.Children.Add(Label(date.ToString("ddd"),11,"#D9DBE1"));bars.Children.Add(bar);}}
 static void Github(string html){
 var total=Regex.Match(html,@"([\d,]+)\s+contributions?\s+in "+DateTime.Today.Year);
 var tips=Regex.Matches(html,@"for=""(contribution-day-component-[\d-]+)""[^>]*>\s*(No|[\d,]+) contributions?").Cast<Match>().ToDictionary(m=>m.Groups[1].Value,m=>m.Groups[2].Value.Replace("No","0"));
 var days=new Dictionary<DateTime,Tuple<int,string>>();
 foreach(Match m in Regex.Matches(html,@"data-date=""([\d-]+)""[^>]*id=""([^""]+)""[^>]*data-level=""([0-4])""")){
 string n;if(tips.TryGetValue(m.Groups[2].Value,out n))days[DateTime.ParseExact(m.Groups[1].Value,"yyyy-MM-dd",CultureInfo.InvariantCulture)]=Tuple.Create(int.Parse(m.Groups[3].Value),n);}
 if(!total.Success||days.Count<1)throw new FormatException("GitHub calendar unavailable");
 var today=DateTime.Today;var start=today.AddDays(-147-(int)today.DayOfWeek);
 Txt("Events",total.Groups[1].Value+" contributions this year");
 Txt("Today",days.ContainsKey(today)?days[today].Item2:"—");Txt("TodayLabel",days.ContainsKey(today)&&days[today].Item2=="1"?"contribution today":"contributions today");
 var grid=Get<UniformGrid>("Heat");grid.Children.Clear();
 string[] colors={"#2B2D32","#0E4429","#006D32","#26A641","#39D353"};
 for(int row=0;row<7;row++)for(int col=0;col<22;col++){
 var dt=start.AddDays(col*7+row);Tuple<int,string> cell;
 bool ok=days.TryGetValue(dt,out cell);
 grid.Children.Add(new Border{Margin=new Thickness(1),CornerRadius=new CornerRadius(2),Background=ok?Color(colors[cell.Item1]):null,ToolTip=ok?dt.ToString("MMM d")+" · "+cell.Item2+" contributions":null});}}
 static bool[] busy=new bool[3];
 static async Task Refresh(int i){
 if(busy[i]||!Configured(i))return;busy[i]=true;
 try{string body=await Task.Run(()=>Fetch(i));Data(i,body);}
 catch(InvalidDataException){Txt(new[]{"Conditions","Events","Week"}[i],i==0?"Check city name":"Update failed");}
 catch(Exception e){if(preview)Console.WriteLine(e.ToString());Txt(new[]{"Conditions","Events","Week"}[i],"Update failed · right-click to retry");}
 finally{busy[i]=false;}}
 static async Task Sync(){await Task.WhenAll(Refresh(0),Refresh(1),Refresh(2));}
 static void Setup(){
 w=(Window)System.Windows.Markup.XamlReader.Load(typeof(Mauve).Assembly.GetManifestResourceStream("Mauve.xaml"));
 Get<Button>("ClearRam").Click+=delegate{TrimMauve();};
 LoadProfile();SetupMedia();
 Get<Button>("Prev").Click+=delegate{Calendar(-1);};Get<Button>("Next").Click+=delegate{Calendar(1);};Get<Button>("Month").Click+=delegate{Calendar(0);};
 var input=Get<TextBox>("Input");input.TextChanged+=delegate{Get<TextBlock>("Hint").Visibility=input.Text.Length==0?Visibility.Visible:Visibility.Hidden;};
 input.KeyDown+=delegate(object sender,KeyEventArgs e){if(e.Key==Key.Enter)Add();};Get<Button>("Add").Click+=delegate{Add();};
 tasks=Read("tasks").Split('\n').Where(t=>t.Length>1).ToList();
 if(preview)tasks=new List<string>{"0Practice a graph problem","0Review pull requests","1Plan the week"};
 string[] saved=Read("screen").Split(' ');if(saved.Length==2&&saved[0]==day.ToString("yyyyMMdd"))double.TryParse(saved[1],out active);
 Calendar(0);ListTasks(false);Stats();}
 static void PreviewSkies(){
 var root=Get<Canvas>("Root");
 var size=new Size(578,606);
 var sheet=new DrawingVisual();
 using(var dc=sheet.RenderOpen()){
 dc.DrawRectangle(Color("#060C18"),null,new Rect(0,0,598,422));
 int index=0;
 foreach(int hour in new[]{4,9,16,19}){
 Clock(DateTime.Today.AddHours(hour));
 root.Measure(size);root.Arrange(new Rect(size));root.UpdateLayout();
 var card=new RenderTargetBitmap(568,392,192,192,PixelFormats.Pbgra32);
 card.Render(Get<Border>("Clock"));
 dc.DrawImage(card,new Rect(10+294*(index%2),10+206*(index/2),284,196));index++;}}
 var result=new RenderTargetBitmap(1196,844,192,192,PixelFormats.Pbgra32);result.Render(sheet);
 var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(result));
 using(var file=File.Create("Clock-skies.png"))png.Save(file);}
 static async void Render(){
 try{
 if(sample) SamplePreview();
 else {await MediaCheck();await Sync();Stats();
 foreach(string key in new[]{"Conditions","Events","Week"})Console.WriteLine(Get<TextBlock>(key).Text);}

 var root=Get<Canvas>("Root");var size=new Size(578,606);root.Measure(size);root.Arrange(new Rect(size));root.UpdateLayout();
 var img=new RenderTargetBitmap(867,909,144,144,PixelFormats.Pbgra32);img.Render(root);
 var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(img));using(var file=File.Create(sample?"Mauve-preview.png":"Mauve-local.png"))png.Save(file);
 Console.WriteLine("Preview rendered. Working set MiB: "+System.Diagnostics.Process.GetCurrentProcess().WorkingSet64/1048576);}catch(Exception e){Console.WriteLine(e);Environment.ExitCode=1;}finally{Dispatcher.CurrentDispatcher.InvokeShutdown();}}
 static List<Window> cards=new List<Window>();
 static Forms.NotifyIcon tray;
 static bool exiting,testing;
 static EventWaitHandle reopen;
 static IntPtr lastForeground;
 [DllImport("user32.dll")]static extern bool SetWindowPos(IntPtr hwnd,IntPtr after,int x,int y,int cx,int cy,uint flags);
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern int GetClassName(IntPtr hwnd,StringBuilder text,int max);
 [DllImport("user32.dll")]static extern int GetWindowLong(IntPtr hwnd,int index);
 [DllImport("user32.dll")]static extern int SetWindowLong(IntPtr hwnd,int index,int value);
 static IntPtr Handle(Window card){return new WindowInteropHelper(card).Handle;}
 static DateTime hideAfter;
 static void StartupLog(string message){
 if(preview)return;
 try{
 string path=Path.Combine(dir,"startup.log");
 if(File.Exists(path)&&new FileInfo(path).Length>65536)File.WriteAllText(path,"");
 File.AppendAllText(path,DateTime.Now.ToString("s")+" "+message+Environment.NewLine);
 }catch(IOException){}catch(UnauthorizedAccessException){}}
 static void Stack(bool reveal){
 hideAfter=reveal?DateTime.UtcNow.AddSeconds(5):DateTime.MaxValue;
 foreach(var card in cards){
 if(card.WindowState!=WindowState.Normal)card.WindowState=WindowState.Normal;
 SetWindowPos(Handle(card),new IntPtr(reveal?0:1),0,0,0,0,0x13);}
 lastForeground=GetForegroundWindow();}
 static void WatchDesktop(){
 var fg=GetForegroundWindow();if(fg==IntPtr.Zero||(fg==lastForeground&&DateTime.UtcNow<hideAfter))return;
 lastForeground=fg;
 if(cards.Any(c=>Handle(c)==fg))return;
 var cls=new StringBuilder(128);GetClassName(fg,cls,128);
 switch(cls.ToString()){
 case "Progman":case "WorkerW":Stack(true);hideAfter=DateTime.MaxValue;break;
 case "Shell_TrayWnd":case "NotifyIconOverflowWindow":case "#32768":break;
 default:Stack(false);break;}}
 static void Fit(Window card){
 var area=SystemParameters.WorkArea;
 card.Left=Math.Max(area.Left,Math.Min(card.Left,area.Right-card.Width));
 card.Top=Math.Max(area.Top,Math.Min(card.Top,area.Bottom-card.Height));}
 static void Layout(bool reset){
 var area=SystemParameters.WorkArea;
 var saved=reset?new string[0]:Read("layout").Split('\n');
 foreach(var card in cards){
 var element=(Border)((Viewbox)card.Content).Child;
 double scale=Math.Min(1,Math.Min((area.Height-16)/606,(area.Width-16)/578));
 card.Width=element.Width*scale;card.Height=element.Height*scale;
 card.Left=area.Left+Math.Min(18,(area.Width-578*scale)/2)+Canvas.GetLeft(element).OrZero()*scale;
 card.Top=area.Top+Math.Min(12,(area.Height-606*scale)/2)+Canvas.GetTop(element).OrZero()*scale;
 foreach(string line in saved){
 var fields=line.Split(' ');int x,y;
 if(fields.Length==3&&fields[0]==element.Name&&int.TryParse(fields[1],out x)&&int.TryParse(fields[2],out y)){card.Left=x;card.Top=y;}}
 Fit(card);}}
 static void SaveLayout(){
 Save("layout",string.Join("\n",cards.Select(c=>c.Name+" "+(int)Math.Round(c.Left)+" "+(int)Math.Round(c.Top))));}
 static void Exit(){
 exiting=true;Persist();SaveLayout();tray.Visible=false;tray.Dispose();Application.Current.Shutdown();}
 static void Reset(){Layout(true);SaveLayout();Stack(true);}
 static void Reveal(){Layout(false);Stack(true);}
 static void CreateCards(){
 var root=Get<Canvas>("Root");
 foreach(var element in root.Children.Cast<Border>().ToArray()){
 root.Children.Remove(element);
 var card=new Window{Name=element.Name,Title="Mauve · "+element.Name,WindowStyle=WindowStyle.None,AllowsTransparency=true,Background=Brushes.Transparent,ShowActivated=false,ShowInTaskbar=false,ResizeMode=ResizeMode.NoResize,Content=new Viewbox{Child=element},Opacity=testing?0:1};
 card.Resources=w.Resources;
 card.SourceInitialized+=delegate{var h=Handle(card);SetWindowLong(h,-20,GetWindowLong(h,-20)|0x80);};
 card.MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e){
 if(e.LeftButton!=MouseButtonState.Pressed)return;
 card.DragMove();Fit(card);SaveLayout();};
 card.Closing+=delegate(object sender,System.ComponentModel.CancelEventArgs e){if(!exiting){e.Cancel=true;Stack(false);}};
 var menu=new ContextMenu();
 var show=new MenuItem{Header="Show all widgets"};show.Click+=delegate{Reveal();};
 var reset=new MenuItem{Header="Reset layout"};reset.Click+=delegate{Reset();};
 var refresh=new MenuItem{Header="Refresh data"};refresh.Click+=async delegate{await Sync();};
 var quit=new MenuItem{Header="Exit Mauve"};quit.Click+=delegate{Exit();};
 var settings=new MenuItem{Header="Profile settings"};settings.Click+=delegate{EditProfile();};
 menu.Items.Add(settings);menu.Items.Add(show);menu.Items.Add(reset);menu.Items.Add(refresh);menu.Items.Add(quit);
 card.ContextMenu=menu;cards.Add(card);}
 Layout(false);foreach(var card in cards)card.Show();}
 static void TestClock(){
 int[] hours={4,9,16,19,24};
 string[] scenes={"NightSky","DawnSky","DaySky","DuskSky","NightSky","NightSky"};
 for(int i=0;i<hours.Length;i++){
 var cutoff=DateTime.Today.AddHours(hours[i]);
 foreach(var t in new[]{cutoff.AddTicks(-1),cutoff}){
 Clock(t);
 if(currentSky!=scenes[t==cutoff?i+1:i]||Get<Canvas>(currentSky).Visibility!=Visibility.Visible||
 Get<TextBlock>("Time").Text!=t.ToString("h:mm",CultureInfo.InvariantCulture))
 throw new Exception("Clock boundary failed at "+t.ToString("O"));}}
 Clock(DateTime.Now);Console.WriteLine("Clock boundaries and midnight passed.");}
 static void Run(){
 CreateCards();
 if(testing){
 try{
 TestClock();
 if(FirstRun())EditProfile();
 var inp=Get<TextBox>("Input");inp.Text="Test";Get<Button>("Add").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
 if(tasks[0]!="0Test"||Window.GetWindow(inp)!=cards[3])throw new Exception("Task binding");
 Get<Button>("Next").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
 if(month.Month!=day.AddMonths(1).Month)throw new Exception("Calendar");
 cards[0].Left+=48;SaveLayout();double expected=cards[0].Left;Layout(true);Layout(false);
 if(cards.Count!=9||Math.Abs(expected-cards[0].Left)>1||cards.Any(c=>c.ActualWidth<100))throw new Exception("Layout");
 if(Window.GetWindow(Get<Button>("PlayTrack"))!=cards[0]||!Get<StackPanel>("Transport").IsVisible)throw new Exception("Clock controls");
 if(MemoryMenu().Items.Count!=8)throw new Exception("RAM list");
 Get<Button>("ClearRam").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
 if(Get<Button>("ClearRam").IsEnabled)throw new Exception("RAM trim");
 Console.WriteLine(Get<TextBlock>("RamResult").Text);
 Stats();Console.WriteLine("RAM controls, inline player, nine independent windows, task and calendar bindings, and saved positions passed.");}
 finally{exiting=true;foreach(var c in cards)c.Close();}return;}
 var menu=new Forms.ContextMenuStrip();
 menu.Items.Add("Profile settings",null,delegate{EditProfile();});
 menu.Items.Add("Show widgets",null,delegate{Reveal();});
 menu.Items.Add("Reset layout",null,delegate{Reset();});
 menu.Items.Add("Refresh data",null,async delegate{await Sync();});
 menu.Items.Add("Exit Mauve",null,delegate{Exit();});
 tray=new Forms.NotifyIcon{Icon=System.Drawing.SystemIcons.Application,Text="Mauve desktop widgets",ContextMenuStrip=menu,Visible=true};
 tray.MouseClick+=delegate(object sender,Forms.MouseEventArgs e){if(e.Button==Forms.MouseButtons.Left)Reveal();};
 var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};int ticks=0;
 timer.Tick+=async delegate{
 if(reopen.WaitOne(0))Reveal();else WatchDesktop();
 int tick=++ticks;
 if(tick==2)StartupLog("Visible widgets: "+cards.Count(c=>c.IsVisible&&c.WindowState==WindowState.Normal&&c.ActualWidth>0));
 if(tick%5==0)Stats();if(tick%60==0)Persist();
 if(tick%900==0||tick==1)await Task.WhenAll(Sync(),MediaCheck());
 else if(tick%3==1)await MediaCheck();};
 SystemEventsSetup();
 Stack(true);timer.Start();
 if(FirstRun())EditProfile();
 Application.Current.Run();}
 static void SystemEventsSetup(){
 clockTimer.Tick+=delegate{AlignClock();};
 AlignClock();
 Microsoft.Win32.SystemEvents.TimeChanged+=delegate{w.Dispatcher.BeginInvoke(new Action(AlignClock));};
 Microsoft.Win32.SystemEvents.PowerModeChanged+=delegate(object sender,Microsoft.Win32.PowerModeChangedEventArgs e){
 if(e.Mode==Microsoft.Win32.PowerModes.Resume)w.Dispatcher.BeginInvoke(new Action(AlignClock));};
 Microsoft.Win32.SystemEvents.SessionSwitch+=delegate(object sender,Microsoft.Win32.SessionSwitchEventArgs e){
 if(e.Reason==Microsoft.Win32.SessionSwitchReason.SessionUnlock)w.Dispatcher.BeginInvoke(new Action(Reveal));};
 Microsoft.Win32.SystemEvents.DisplaySettingsChanged+=delegate{w.Dispatcher.BeginInvoke(new Action(()=>Layout(false)));};
 Application.Current.SessionEnding+=delegate{exiting=true;Persist();SaveLayout();tray.Dispose();};}
 static void Demo(){
 var root=Get<Canvas>("Root");root.Width=1180;root.Height=630;
 var scale=(FrameworkElement)w.Content;w.Content=null;
 var shell=new DockPanel{Background=Color("#101116")};
 var toolbar=new DockPanel{Height=40,Background=Color("#212329"),LastChildFill=false};
 var reset=new Button{Content="Reset layout",Margin=new Thickness(8,4,14,4),Padding=new Thickness(14,0,14,0),Background=Color("#454956"),Foreground=Brushes.White};
 DockPanel.SetDock(reset,Dock.Right);toolbar.Children.Add(reset);
 var text=Label("MAUVE   /   DEMO         Drag any card to rearrange it. Changes stay in this window.",13,"#D4D6E0");
 text.Margin=new Thickness(16,0,0,0);toolbar.Children.Add(text);DockPanel.SetDock(toolbar,Dock.Top);shell.Children.Add(toolbar);
 var grid=new DrawingBrush(new GeometryDrawing(null,new Pen(Color("#202127"),1),Geometry.Parse("M0,30 V0 H30"))){TileMode=TileMode.Tile,ViewportUnits=BrushMappingMode.Absolute,Viewport=new Rect(0,0,30,30)};
 root.Background=grid;
 var view=new Viewbox{Child=root};shell.Children.Add(view);w.Content=shell;
 w.Title="Mauve — Desktop demo";w.WindowState=WindowState.Maximized;w.MinWidth=640;w.MinHeight=420;
 int z=0;
 foreach(var card in root.Children.Cast<Border>()){
 double x=Canvas.GetLeft(card).OrZero()+18,y=Canvas.GetTop(card).OrZero()+12;
 Action home=delegate{Canvas.SetLeft(card,x);Canvas.SetTop(card,y);};
 home();reset.Click+=delegate{home();};
 Point offset=new Point();
 card.MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e){
 offset=e.GetPosition(card);Panel.SetZIndex(card,++z);card.CaptureMouse();e.Handled=true;};
 card.MouseMove+=delegate(object sender,MouseEventArgs e){
 if(!card.IsMouseCaptured||e.LeftButton!=MouseButtonState.Pressed)return;
 var pos=e.GetPosition(root);
 Canvas.SetLeft(card,Math.Max(0,Math.Min(root.Width-card.Width,pos.X-offset.X)));
 Canvas.SetTop(card,Math.Max(0,Math.Min(root.Height-card.Height,pos.Y-offset.Y)));};
 card.MouseLeftButtonUp+=delegate{if(card.IsMouseCaptured)card.ReleaseMouseCapture();};
 }
 var timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};int ticks=0;
 timer.Tick+=async delegate{if(reopen.WaitOne(0)){w.WindowState=WindowState.Maximized;w.Activate();}if(ticks%3==0)await MediaCheck();if(++ticks%5==0)Stats();if(ticks%900==0)await Sync();};
 w.Loaded+=async delegate{timer.Start();await Sync();};
 Application.Current.ShutdownMode=ShutdownMode.OnMainWindowClose;
 Application.Current.Run(w);}
 [STAThread]static void Main(string[] args){
 bool demo=typeof(Mauve).Assembly.GetName().Name.EndsWith("Demo")&&args.Length==0;
 sample=args.Contains("--sample")||args.Contains("--skies");testing=args.Contains("--test");preview=sample||demo||args.Contains("--preview")||testing;
 bool first;using(reopen=new EventWaitHandle(false,EventResetMode.AutoReset,"Local\\MauveDesktop2"+(demo?"Demo":preview?"Preview":""),out first)){
 if(!first){if(!args.Contains("--startup"))reopen.Set();return;}
 try{
 if(testing)dir=Path.Combine(Path.GetTempPath(),"Mauve-test-"+Guid.NewGuid());
 if(!preview||testing)Directory.CreateDirectory(dir);
 StartupLog(args.Contains("--startup")?"Sign-in launch":"Manual launch");
 ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
 new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
 Setup();
 if(args.Contains("--skies")){PreviewSkies();return;}
 if(demo){Demo();return;}
 if(preview&&!testing){Dispatcher.CurrentDispatcher.BeginInvoke(new Action(Render));Dispatcher.Run();return;}
 Run();
 }catch(Exception e){StartupLog("Failed: "+e.GetType().Name+" "+e.Message);if(preview&&!demo)Console.WriteLine(e);else if(!args.Contains("--startup"))MessageBox.Show(e.Message,"Mauve");Environment.ExitCode=1;}
 finally{if(tray!=null)tray.Dispose();if(testing&&File.Exists(Path.Combine(dir,"layout"))){File.Delete(Path.Combine(dir,"layout"));Directory.Delete(dir);}}}}
}
static class Offset {public static double OrZero(this double x){return double.IsNaN(x)?0:x;}}
