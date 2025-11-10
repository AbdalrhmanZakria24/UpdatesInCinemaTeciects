using Stripe;
using UpdatesInCinemaTeciects.Reposatory;
using UpdatesInCinemaTeciects.Serviece;
using UpdatesInCinemaTeciects.Utility;
using UpdatesInCinemaTeciects.Utility.DbSeeder;

namespace UpdatesInCinemaTeciects
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // MVC
            builder.Services.AddControllersWithViews();

            // Database
            builder.Services.AddDbContext<ApplicationDbContext>();

            // Repositories & Services
            builder.Services.AddScoped<IRepository<Cinema>, Repository<Cinema>>();
            builder.Services.AddScoped<IRepository<Category>, Repository<Category>>();
            builder.Services.AddScoped<IRepository<Movie>, Repository<Movie>>();
            builder.Services.AddScoped<IRepository<Cart>, Repository<Cart>>();
            builder.Services.AddScoped<IRepository<Promotion>, Repository<Promotion>>();
            builder.Services.AddScoped<IActorImgRapositoy, ActorImgRapositoy>();
            builder.Services.AddScoped<IMovieImgRapositoy, MovieImgRapositoy>();
            builder.Services.AddScoped<IUnitOfWork, UpdatesInCinemaTeciects.UnitOfWork.UnitOfWork>();
            builder.Services.AddScoped<IMovieService, MovieService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<IAccountService, UpdatesInCinemaTeciects.Serviece.AccountService>();
            builder.Services.AddScoped<IRepository<ApplicationUserOTP>, Repository<ApplicationUserOTP>>();
            builder.Services.AddScoped<IDbinitializar, Dbinitializar>();

            builder.Services.AddTransient<IEmailSender, EmailSendr>();
            builder.Services.AddLogging();

            // Identity
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(option =>
            {
                option.Password.RequiredLength = 8;
                option.User.RequireUniqueEmail = true;
                option.SignIn.RequireConfirmedEmail = true;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Identity/Account/Login";
                options.AccessDeniedPath = "/Identity/Account/AccessDenied";
            });
            StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];
            // Google Authentication
            builder.Services.AddAuthentication()
                .AddGoogle(opt =>
                {
                    var googleAuth = builder.Configuration.GetSection("Authentication:Google");
                    opt.ClientId = googleAuth["ClientId"] ?? "";
                    opt.ClientSecret = googleAuth["ClientSecret"] ?? "";
                    opt.SignInScheme = IdentityConstants.ExternalScheme;
                });

            // Facebook Authentication
            builder.Services.AddAuthentication()
                .AddFacebook(facebookOptions =>
                {
                    facebookOptions.AppId = builder.Configuration["Authentication:Facebook:AppId"] ?? "";
                    facebookOptions.AppSecret = builder.Configuration["Authentication:Facebook:AppSecret"] ?? "";
                });

            var app = builder.Build();

            // DB Seeding
            using (var scope = app.Services.CreateScope())
            {
                var initializer = scope.ServiceProvider.GetRequiredService<IDbinitializar>();
                initializer.initializar();
            }

            // Middlewares
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            // Route for Admin Area first
            app.MapControllerRoute(
                name: "Admin",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            //Identity Area default
            app.MapControllerRoute(
                name: "default",
                pattern: "{area=Identity}/{controller=Account}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
