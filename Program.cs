using JiwaCustomerPortal_FluentUI.Components;
using Microsoft.FluentUI.AspNetCore.Components;
using ServiceStack;

namespace JiwaCustomerPortal_FluentUI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            ConfigurationManager configuration = builder.Configuration;
            Config.ShowDiagnostics = configuration.GetValue<bool>("ShowDiagnostics");
            Config.JiwaAPIURL = configuration.GetValue<string>("JiwaAPIURL");
            Config.JiwaAPIKey = configuration.GetValue<string>("JiwaAPIKey");
            Config.AllowCustomerLogin = configuration.GetValue<bool>("AllowCustomerLogin");
            Config.AllowStaffLogin = configuration.GetValue<bool>("AllowStaffLogin");
            Config.CustomFieldsToDisplay = configuration.GetSection("CustomFieldsToDisplay").Get<JiwaCustomerPortal_FluentUI.CustomFieldsToDisplay>();

            builder.Services.AddSingleton(new Services.StaffLoginWhitelist(configuration));
            builder.Services.AddScoped<Services.StaffLoginAccess>();
            builder.Services.AddScoped<Microsoft.AspNetCore.Components.Server.Circuits.CircuitHandler>(sp =>
                sp.GetRequiredService<Services.StaffLoginAccess>());

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();
            builder.Services.AddFluentUIComponents();

            // We want to read some config settings and we should wait until thats' finished before proceediing
            // if it fails, it will throw an exception and we'll not be able to start - which is what we want because
            // we can't do anything without the API, and if the call to the API to get some config values fails then we cannot go on.
            try
            {
                Task readConfigTask = Task.Run(async () =>
                {
                    await Config.ReadSettingsFromAPI();
                });
                readConfigTask.Wait();
            }
            catch (Exception ex)
            {
                // wrap the exception with something more obvious to the operator what the problem is.
                throw new Exception($"Could not read the Config settings from the API - ensure the Jiwa API is running and you have configured in appsettings.json the correct value for JiwaAPIURL and JiwaAPIKey. Also ensure route permissions are set appropriately. {ex.GetInnerMostException().Message}", ex);
            }

            builder.Services.AddScoped<WebPortalUserSessionStateContainer>();
            // BrowserService is what we use to look at what the preferred browser dark mode is - we'll fall back to that
            // if we didn't find the colourmode in the browser local storage, and we also use that to determine the users date format
            builder.Services.AddScoped<BrowserService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
