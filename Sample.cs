using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

// Offline artwork for the README. Never query real profiles or media here.
partial class Mauve {
    static void SamplePreview() {
        Clock(DateTime.Today.AddHours(20).AddMinutes(15));
        Txt("Screen","1h 24m"); Txt("Down","↓ 84 KB/s"); Txt("Up","↑ 12 KB/s");
        Get<UniformGrid>("Meters").Children.Clear();
        Meter("CPU",12,"#409AFF"); Meter("RAM",48,"#BF72FF");
        Meter("Disk",35,"#FFAA32"); Meter("Battery",83,"#41D667");
        Txt("Temp","8°C"); Txt("Conditions","Clear  ·  67% humidity"); Txt("Sky","☾");
        Txt("Events","238 contributions this year");
        Txt("Today","2"); Txt("TodayLabel","contributions today");
        var random = new Random(7);
        var colors = new[]{"#2B2D32","#0E4429","#006D32","#26A641","#39D353"};
        var grid = Get<UniformGrid>("Heat");
        for (int j=0;j<154;j++)
            grid.Children.Add(new Border{Margin=new Thickness(1), CornerRadius=new CornerRadius(2),
                Background=Color(colors[random.Next(3)==0?random.Next(1,5):0])});
        Txt("Solved","156 solved"); Txt("Week","12 distinct problems  ·  last 7 days");
        var values = new[]{1,3,0,2,1,3,2};
        for(int j=0;j<7;j++){
            var bar = new StackPanel{VerticalAlignment=VerticalAlignment.Bottom};
            bar.Children.Add(Label(values[j].ToString(),12,"#D9DBE1"));
            bar.Children.Add(new Border{Height=3+12*values[j],Width=22,CornerRadius=new CornerRadius(6),
                Margin=new Thickness(0,4,0,4),Background=Color(j==6?"#FFB338":"#DC9235")});
            bar.Children.Add(Label(DateTime.Today.AddDays(j-6).ToString("ddd"),11,"#D9DBE1"));
            Get<UniformGrid>("Bars").Children.Add(bar);
        }
    }
}
