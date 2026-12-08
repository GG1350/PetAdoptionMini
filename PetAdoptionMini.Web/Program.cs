using Microsoft.EntityFrameworkCore;
using PetAdoptionMini.Data;
using PetAdoptionMini.Services;
using PetAdoptionMini.Services.DTOs.Pets;
using PetAdoptionMini.Services.Interfaces;
using PetAdoptionMini.Web.Mapping;

namespace PetAdoptionMini.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<PetAdoptionMiniDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Add services to the container.
            builder.Services.AddControllersWithViews();


            //Services
            builder.Services.AddScoped<IPetSpeciesServices, PetSpeciesServices>();
            builder.Services.AddScoped<IShelterServices, ShelterServices>();
            builder.Services.AddScoped<IAdopterServices, AdopterServices>();
            builder.Services.AddScoped<IPetServices, PetServices>();

            builder.Services.AddAutoMapper(typeof(MappingProfile));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
