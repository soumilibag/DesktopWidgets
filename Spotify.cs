using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System;
using Windows.Media.Control;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
partial class Mauve {
 static Task<T> WinTask<T>(Windows.Foundation.IAsyncOperation<T> op){return (Task<T>)typeof(WindowsRuntimeSystemExtensions).GetMethods().Single(m=>m.Name=="AsTask" && m.IsGenericMethod && m.GetGenericArguments().Length==1 && m.GetParameters().Length==1 && m.GetParameters()[0].ParameterType.Name.StartsWith("IAsyncOperation`")).MakeGenericMethod(typeof(T)).Invoke(null,new object[]{op});}
 static GlobalSystemMediaTransportControlsSessionManager mediaManager;
 static bool reading;
 static string lastSong;
 static void ShowSpotify(string title,string artist,bool live,bool playing){
 Txt("Song",title);Txt("Artist",artist);
 Get<TextBlock>("Song").ToolTip=title;Get<TextBlock>("Artist").ToolTip=artist;
 var controls=Get<StackPanel>("Transport");
 controls.IsEnabled=live;controls.Opacity=live?1:.74;
 controls.ToolTip=live?null:"Waiting for Spotify playback";
 ToolTipService.SetShowOnDisabled(controls,true);
 Get<Button>("PlayTrack").Content=playing?"\uE769":"\uE768";
 if(!live){lastSong=null;Get<ImageBrush>("Cover").ImageSource=null;}}
 static GlobalSystemMediaTransportControlsSession SpotifySession(){
 return mediaManager.GetSessions().FirstOrDefault(m=>m.SourceAppUserModelId.StartsWith("Spotify",StringComparison.OrdinalIgnoreCase));}
 static async Task MediaCheck(){
 if(reading)return;reading=true;
 try{
 if(mediaManager==null)mediaManager=await WinTask(GlobalSystemMediaTransportControlsSessionManager.RequestAsync());
 var session=SpotifySession();
 if(session==null){ShowSpotify("Spotify","No track playing",false,false);return;}
 var props=await WinTask(session.TryGetMediaPropertiesAsync());
 if(props==null||string.IsNullOrWhiteSpace(props.Title)){ShowSpotify("Spotify","No track playing",false,false);return;}
 var playback=session.GetPlaybackInfo();
 ShowSpotify(props.Title,props.Artist,true,playback!=null&&playback.PlaybackStatus==GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing);
 var key=props.Title+"\n"+props.Artist+"\n"+props.AlbumTitle;
 if(key==lastSong)return;
 var cover=Get<ImageBrush>("Cover");cover.ImageSource=null;
 if(props.Thumbnail==null)return;
 try{
 using(var stream=await WinTask(props.Thumbnail.OpenReadAsync())){
 if(stream.Size==0||stream.Size>8388608)return;
 using(var reader=new Windows.Storage.Streams.DataReader(stream.GetInputStreamAt(0))){
 uint n=await WinTask<uint>(reader.LoadAsync((uint)stream.Size));var bytes=new byte[n];reader.ReadBytes(bytes);
 using(var image=new MemoryStream(bytes)){
 var bmp=new BitmapImage();bmp.BeginInit();bmp.CacheOption=BitmapCacheOption.OnLoad;bmp.DecodePixelWidth=88;bmp.StreamSource=image;bmp.EndInit();bmp.Freeze();
 cover.ImageSource=bmp;lastSong=key;}}}
 }catch(Exception){lastSong=key;}
 }catch(Exception e){mediaManager=null;ShowSpotify("Spotify","Session unavailable",false,false);if(preview)Console.WriteLine(e);}
 finally{reading=false;}}
 static async void Transport(int action){
 try{
 var session=SpotifySession();if(session==null){await MediaCheck();return;}
 bool ok=await WinTask(action<0?session.TrySkipPreviousAsync():action>0?session.TrySkipNextAsync():session.TryTogglePlayPauseAsync());
 if(!ok){Txt("Artist","Control unavailable");return;}
 await Task.Delay(350);await MediaCheck();
 }catch(Exception){Txt("Artist","Spotify unavailable");}}
 static void SetupMedia(){
 ShowSpotify("Spotify","No track playing",false,false);
 Get<Button>("BackTrack").Click+=delegate{Transport(-1);};
 Get<Button>("PlayTrack").Click+=delegate{Transport(0);};
 Get<Button>("ForwardTrack").Click+=delegate{Transport(1);};
 if(testing){
 ShowSpotify("A long track title","Artist",true,true);
 if(Get<Button>("PlayTrack").Content.ToString()!="\uE769")throw new Exception("Pause state");
 ShowSpotify("Song","Artist",true,false);
 if(Get<Button>("PlayTrack").Content.ToString()!="\uE768")throw new Exception("Play state");
 ShowSpotify("Spotify","No track playing",false,false);}}
}
