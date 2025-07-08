using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Globalization;

namespace DAV.Client.Shared
{
    public partial class CultureSelector
    {
        
        [Inject]
        public NavigationManager NavManager { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        //CultureInfo[] cultures = new[]
        //{
        //    new CultureInfo(name:"en-US"),
        //    new CultureInfo("am"),
        //    new CultureInfo("ti")
        //};
        (string Name, string DisplayName, string NativeName)[] cultures = new[]
        {
            ("en-US", "English", "English"),
            //("am", "Amharic", "አማርኛ"),
            //("ti", "Tigrinya", "ትግርኛ")
        };
        CultureInfo Culture
        {
            get => CultureInfo.CurrentCulture;
            set
            {
                if (CultureInfo.CurrentCulture != value)
                {
                    var js = (IJSInProcessRuntime)JSRuntime;
                    js.InvokeVoid("blazorCulture.set", value.Name);

                    NavManager.NavigateTo(NavManager.Uri, forceLoad: true);
                }
            }
        }
        
    }
}
