using Microsoft.AspNetCore.Components;

namespace JiwaCustomerPortal_FluentUI.Components.Pages.Account
{
    public class PersonDetails
    {
        private static readonly string _longDescription = "This is some text";

        public string Age { get; set; } = "";

        public MarkupString VeryLongDescription => (MarkupString)_longDescription;

        public override string ToString() => $"Age: {Age}";
    }
}
