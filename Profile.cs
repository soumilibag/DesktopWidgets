using System;
using System.IO;
using System.Net;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

partial class Mauve {
    static string displayName, githubUser, leetcodeUser, city, country, forecast;
    static string HistoryKey { get { return "accepted-" + leetcodeUser.ToLowerInvariant(); } }

    static void LoadProfile() {
        var file = File.Exists(ExternalProfile) ? ExternalProfile : LocalProfile;
        var values = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        if (File.Exists(file)) {
            foreach (var line in File.ReadAllLines(file)) {
                int eq = line.IndexOf('=');
                if (eq < 1 || line.TrimStart().StartsWith("#")) continue;
                string value = line.Substring(eq+1).Trim();
                if (value.Length >= 2 && (value[0] == '"' || value[0] == (char)39)
                    && value[0] == value[value.Length-1])
                    value = value.Substring(1,value.Length-2).Trim();
                values[line.Substring(0,eq).Trim()] = value;
            }
        }
        Func<string,string> setting = key => {
            string fallback;
            values.TryGetValue(key, out fallback);
            return (Environment.GetEnvironmentVariable(key) ?? fallback ?? "").Trim();
        };
        displayName = setting("MAUVE_NAME");
        githubUser = setting("MAUVE_GITHUB").TrimStart('@');
        leetcodeUser = setting("MAUVE_LEETCODE").TrimStart('@');
        var parts = setting("MAUVE_LOCATION").Split(',');
        city = parts[0].Trim();
        country = parts.Length == 2 ? parts[1].Trim().ToUpperInvariant() : parts.Length > 2 ? "invalid" : "";
        if (sample) {
            displayName = "Alex"; githubUser = "pixel-demo"; city = "Oslo";
        }
        Txt("GithubName", githubUser.Length == 0 ? "GitHub" : githubUser);
        Txt("City", city.Length == 0 ? "Weather" : city);
        Get<System.Windows.Controls.TextBlock>("GithubName").ToolTip = githubUser;
        Get<System.Windows.Controls.TextBlock>("City").ToolTip = city;
    }

    static bool Configured(int i) {
        if (i == 0 && (city.Length == 0 || (country.Length > 0 && !Regex.IsMatch(country,"^[A-Z]{2}$")))) {
            Txt("Conditions",city.Length == 0 ? "Set MAUVE_LOCATION" : "Use City, CC");
            return false;
        }
        if (i == 1 && !Regex.IsMatch(githubUser,@"^[a-zA-Z0-9-]{1,39}$")) {
            Txt("Events",githubUser.Length == 0 ? "Set MAUVE_GITHUB" : "Check MAUVE_GITHUB");
            return false;
        }
        if (i == 2 && !Regex.IsMatch(leetcodeUser,@"^[a-zA-Z0-9_-]{1,80}$")) {
            Txt("Week",leetcodeUser.Length == 0 ? "Set MAUVE_LEETCODE" : "Check MAUVE_LEETCODE");
            return false;
        }
        return true;
    }

    static string ForecastUrl() {
        if (forecast != null) return forecast;
        string url = "https://geocoding-api.open-meteo.com/v1/search?count=1&name=" + Uri.EscapeDataString(city);
        if (country.Length > 0) url += "&countryCode=" + country;
        var request = (HttpWebRequest)WebRequest.Create(url);
        request.Timeout = request.ReadWriteTimeout = 12000;
        using (var response = request.GetResponse())
        using (var reader = new StreamReader(response.GetResponseStream())) {
            var result = new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(reader.ReadToEnd());
            object raw;
            var matches = result.TryGetValue("results", out raw) ? raw as System.Collections.IList : null;
            if (matches == null || matches.Count == 0)
                throw new InvalidDataException("City not found");
            var place = (Dictionary<string,object>)matches[0];
            forecast = String.Format(CultureInfo.InvariantCulture,
                "https://api.open-meteo.com/v1/forecast?latitude={0}&longitude={1}&current=temperature_2m,weather_code,relative_humidity_2m,is_day&timezone=auto",
                place["latitude"],place["longitude"]);
            return forecast;
        }
    }
}
