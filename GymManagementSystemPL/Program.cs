using GymManagementSystemBLL;
using GymManagementSystemBLL.Services.AttachmentService;
using GymManagementSystemBLL.Services.Classes;
using GymManagementSystemBLL.Services.Interfaces;
using GymManagementSystemDAL.Data.Context;
using GymManagementSystemDAL.Data.DataSeed;
using GymManagementSystemDAL.Entites;
using GymManagementSystemDAL.Repository.Classes;
using GymManagementSystemDAL.Repository.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemPL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Configuration
                   .SetBasePath(Directory.GetCurrentDirectory())
                   .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                   .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
                   .AddEnvironmentVariables();


            // Add services to the container.
            builder.Services.AddControllersWithViews();


            #region Dependancy Injection

            // 1. Make DbContext Class Public

            builder.Services.AddDbContext<GymSystemDbContext>(Options =>
            {
                //Options.UseSqlServer(builder.Configuration.GetSection("ConnectionString")["DefaultConnection"]);
                //Options.UseSqlServer(builder.Configuration["ConnectionString:DefaultConnection"]);
                Options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            #endregion

            builder.Services.AddScoped(typeof(IGenericRepository<>) , typeof(GenaricRepository<>));
            builder.Services.AddScoped(typeof(IMembershipRepository) , typeof(MembershipRepository));
            builder.Services.AddScoped(typeof(IBookingRepository) , typeof(BookingRepository));
            builder.Services.AddScoped<IPlanReository , PlanReopsitory>();
            builder.Services.AddScoped<IUnitOfWork , UnitOfWork>();
            builder.Services.AddScoped<ISessionRepositry , SessionRepository>();
            builder.Services.AddAutoMapper(X =>X.AddProfile(new MappingProfiles()));
            builder.Services.AddScoped<IMemberService , MemberService>();
            builder.Services.AddScoped<IAnalyticsService , AnalyticsService>();
            builder.Services.AddScoped<ITrainerService , TrainerService>();
            builder.Services.AddScoped<IPlanService , PlanService>();
            builder.Services.AddScoped<ISessionService , SessionService>();
            builder.Services.AddScoped<IAttachmentService , AttachmentService>();
            builder.Services.AddScoped<IAccountService , AccountService>();
            builder.Services.AddScoped<IMembershipServices , MembershipServices>();
            builder.Services.AddScoped<IBookingServices , BookingServices>();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(Options =>
            {
                Options.Password.RequiredLength = 6;
                Options.Password.RequireLowercase = true;
                Options.Password.RequireUppercase = true;
            }).AddEntityFrameworkStores<GymSystemDbContext>();

            builder.Services.ConfigureApplicationCookie(Options =>
            {
                Options.LoginPath = "/Account/Login";
                Options.AccessDeniedPath = "/Account/AccessDenied";
            });


            var app = builder.Build();

            #region Data Seed

            var Scope = app.Services.CreateScope();
            var dbContext = Scope.ServiceProvider.GetRequiredService<GymSystemDbContext>();

            // Check if there are any pending migrations

            var PendingMigrations = dbContext.Database.GetPendingMigrations();
            if (PendingMigrations?.Any() ?? false)
                dbContext.Database.Migrate();

            GymDbContextSeeding.SeedData(dbContext);

            var RoleManager = Scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var UserManager = Scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            IdentityDbContextSeeding.SeedData(RoleManager, UserManager);

            #endregion

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            //app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}");
            //.WithStaticAssets();


            app.Run();
        }
    }
}
