using Microsoft.Extensions.Logging;
using StudentREST.Services;
using StudentREST.Views;

namespace StudentREST
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<IRestService, RestService>();
            builder.Services.AddSingleton<IStudentService, StudentService>();

            builder.Services.AddSingleton<StudentListPage>();
            builder.Services.AddSingleton<StudentPage>();

            return builder.Build();
        }
    }
}
