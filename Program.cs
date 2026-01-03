namespace _9_aspnetcore_configuration2_http_client
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews(); //added
            var app = builder.Build();

            app.MapGet("/", () => "Hello World!");

            app.UseStaticFiles(); //added
            app.UseRouting(); //added
            app.MapControllers(); //added

            app.Run();

            //...to finish lessons  159-160-161
        }
    }
}
