using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

[assembly: System.Reflection.AssemblyVersion("1.1.0.0")]
[assembly: System.Reflection.AssemblyProduct("Mauve Desktop Widgets")]
[assembly: System.Reflection.AssemblyTitle("Mauve")]

partial class Mauve {
    static readonly string[] keys = {"MAUVE_NAME","MAUVE_GITHUB","MAUVE_LEETCODE","MAUVE_LOCATION"};
    static string LocalProfile { get { return Path.Combine(dir,"profile.env"); } }
    static string ExternalProfile { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,".env"); } }
    static Window editor;
    static bool FirstRun() {
        return !File.Exists(LocalProfile) && !File.Exists(ExternalProfile) &&
            keys.All(key => string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key)));
    }
    static void WriteProfile(string[] values) {
        string temp=LocalProfile+".tmp";
        File.WriteAllLines(temp,keys.Select((key,i)=>key+"="+values[i]),new UTF8Encoding(false));
        if(File.Exists(LocalProfile)) File.Replace(temp,LocalProfile,null);
        else File.Move(temp,LocalProfile);
    }
    static void EditProfile() {
        if(editor!=null){editor.WindowState=WindowState.Normal;editor.Activate();return;}
        if(File.Exists(ExternalProfile)){
            MessageBox.Show("This copy uses a .env file. Edit the file beside the app, then exit and reopen Mauve.\n\n"+ExternalProfile,"Mauve profile");
            return;
        }
        var panel=new StackPanel{Margin=new Thickness(26,20,26,22)};
        var dialog=new Window{Title="Mauve  ·  Profile settings",Width=420,SizeToContent=SizeToContent.Height,
            WindowStartupLocation=WindowStartupLocation.CenterScreen,ResizeMode=ResizeMode.NoResize,
            Background=Color("#10192C"),Foreground=Color("#F1F6FF"),Content=panel,FontSize=14};
        editor=dialog;
        dialog.Closed+=delegate{editor=null;};
        panel.Children.Add(new TextBlock{Text="Make Mauve yours",FontSize=24,FontWeight=FontWeights.SemiBold});
        panel.Children.Add(new TextBlock{Text="All fields are optional. You can change these later by right-clicking any widget.",
            TextWrapping=TextWrapping.Wrap,Foreground=Color("#B7C9EA"),Margin=new Thickness(0,5,0,5)});
        string[] titles={"Display name","GitHub username","LeetCode username","City and optional country code (Oslo, NO)"};
        string[] values={displayName,githubUser,leetcodeUser,city+(country.Length==0?"":", "+country)};
        var fields=new TextBox[4];
        for(int i=0;i<4;i++){
            bool locked=Environment.GetEnvironmentVariable(keys[i])!=null;
            var field=new TextBox{Text=values[i],MaxLength=100,Padding=new Thickness(8,5,8,5),
                Background=Color("#1D2C46"),Foreground=Color("#FFFFFF"),CaretBrush=Color("#FFFFFF"),
                BorderBrush=Color("#435D86"),IsReadOnly=locked};
            panel.Children.Add(new Label{Content=titles[i]+(locked?" (environment variable)":""),Target=field,
                Padding=new Thickness(0,10,0,4),Foreground=Color("#DDEBFF")});
            panel.Children.Add(field);fields[i]=field;
        }
        var status=new TextBlock{Text="Your profile stays on this PC. Online widgets send the relevant username or city to GitHub, LeetCode or Open-Meteo.",
            TextWrapping=TextWrapping.Wrap,FontSize=12,Foreground=Color("#B7C9EA"),Margin=new Thickness(0,14,0,16)};
        panel.Children.Add(status);
        var buttons=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};
        var cancel=new Button{Content=FirstRun()?"Skip":"Cancel",IsCancel=true,Padding=new Thickness(15,6,15,6)};
        cancel.Click+=delegate{dialog.Close();};
        var save=new Button{Content="Save profile",IsDefault=true,Margin=new Thickness(10,0,0,0),Padding=new Thickness(15,6,15,6),
            Background=Color("#B8D8FF"),Foreground=Color("#081329")};
        buttons.Children.Add(cancel);buttons.Children.Add(save);panel.Children.Add(buttons);
        save.Click+=async delegate{
            var input=fields.Select(f=>f.Text.Trim()).ToArray();
            input[1]=input[1].TrimStart('@');input[2]=input[2].TrimStart('@');
            if(!Regex.IsMatch(input[1],"^[a-zA-Z0-9-]{0,39}$")||!Regex.IsMatch(input[2],"^[a-zA-Z0-9_-]{0,80}$")){
                status.Text="Enter usernames only, without a profile URL.";return;}
            if(input[3].Length>0&&!Regex.IsMatch(input[3],@"^[^,]+(,\s*[a-zA-Z]{2})?$")){
                status.Text="Enter a city or a city and two-letter country code.";return;}
            save.IsEnabled=false;
            status.Text="Finishing the current refresh…";
            while(busy.Any(value=>value)) {await Task.Delay(150);if(editor!=dialog)return;}
            try{
                WriteProfile(input);
            }catch(Exception ex){
                status.Text="Could not save your profile. "+ex.Message;save.IsEnabled=true;return;
            }
            forecast=null;LoadProfile();minute=-1;Clock(DateTime.Now);
            foreach(var id in new[]{"Temp","Sky","Today","TodayLabel","Solved","Conditions","Events","Week"})Txt(id,"");
            Get<System.Windows.Controls.Primitives.UniformGrid>("Heat").Children.Clear();
            Get<System.Windows.Controls.Primitives.UniformGrid>("Bars").Children.Clear();
            dialog.Close();
            if(!testing)await Sync();
        };
        if(testing){dialog.Opacity=0;dialog.ShowActivated=false;}
        dialog.Show();
        if(!testing)fields[0].Focus();
        else {
            string[] testValues={"Casey","demo-name","demo_code","Oslo, NO"};
            for(int i=0;i<4;i++)fields[i].Text=testValues[i];
            save.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            if(editor!=null||!File.Exists(LocalProfile)||displayName!="Casey"||githubUser!="demo-name"||
               leetcodeUser!="demo_code"||city!="Oslo"||country!="NO")throw new Exception("Profile save and reload failed");
            File.Delete(LocalProfile);
            Console.WriteLine("First-run profile and reload passed.");
        }
    }
}
