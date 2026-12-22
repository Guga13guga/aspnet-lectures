namespace Lectures.Services;

/// <summary>Interface strings in Georgian and English.</summary>
public static class UiText
{
    private static readonly Dictionary<string, (string Ka, string En)> Values = new()
    {
        ["SiteName"] = ("ASP.NET სილაბუსი", "ASP.NET Syllabus"),
        ["Lectures"] = ("ლექცია", "lectures"),
        ["Lecture"] = ("ლექცია", "Lecture"),
        ["Module"] = ("მოდული", "Module"),
        ["Slides"] = ("სლაიდი", "slides"),
        ["All"] = ("ყველა", "All"),
        ["Search"] = ("ძებნა — თემა, ლექცია…", "Search — topic, lecture…"),
        ["NothingFound"] = ("ვერაფერი მოიძებნა", "Nothing found"),
        ["Continue"] = ("გაგრძელება", "Continue"),
        ["LastOpened"] = ("ბოლოს გახსნილი", "Last opened"),
        ["Syllabus"] = ("სილაბუსი", "Syllabus"),
        ["Home"] = ("მთავარი", "Home"),
        ["Theme"] = ("თემის შეცვლა", "Toggle theme"),
        ["Previous"] = ("წინა", "Previous"),
        ["Next"] = ("შემდეგი", "Next"),
        ["PreviousLecture"] = ("წინა ლექცია", "Previous lecture"),
        ["NextLecture"] = ("შემდეგი ლექცია", "Next lecture"),
        ["ShowAll"] = ("ყველა სლაიდი", "All slides"),
        ["KeyboardHint"] = ("გამოიყენეთ ← → კლავიშები", "Use the ← → keys"),
        ["Duration"] = ("36 სალექციო ერთეული · 8 მოდული", "36 lecture units · 8 modules"),
        ["LabBadge"] = ("ინტერაქტიული ლაბორატორია", "Interactive lab"),
        ["LabLead"] = (
            "ააწყე ASP.NET Core-ის request pipeline ბარათებით. ნახე ნაბიჯ-ნაბიჯ, რა გზას გადის მოთხოვნა და რა C# კოდი გამოდის.",
            "Assemble an ASP.NET Core request pipeline from cards. Watch each step of the request and see the C# it produces."),
        ["OpenLab"] = ("გახსენი Flowlab", "Open Flowlab"),
    };

    public static string Get(string key, string lang)
    {
        var value = Values[key];
        return lang == "en" ? value.En : value.Ka;
    }
}
