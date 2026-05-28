using BusinessService.EComm.Implementation;
using BusinessService.EComm.Interface;
using BusinessService.UserManagement.Implementation;
using BusinessService.UserManagement.Interface;
using Repositories.EComm.Implementation;
using Repositories.EComm.Interface;
using Repositories.UserManagement.Implementation;
using Repositories.UserManagement.Interface;

namespace ToshWebAPI.Helpers
{
    public static class ServiceConfig
    {
            public static void AddServiceConfig(this IServiceCollection services)
            {
            //Dependency Injection for Repositories
            services.AddScoped<ISizeMasterRepository, SizeMasterRepository>();
            services.AddScoped<IColorMasterRepository, ColorMasterRepository>();
            services.AddScoped<IUserTypeMasterRepository, UserTypeMasterRepository>();
            services.AddScoped<IBrandLogoMasterRepository, BrandLogoMasterRepository>();
            services.AddScoped<ICategoryMasterRepository, CategoryMasterRepository>();
            //services.AddScoped<IPageMasterRepository, PageMasterRepository>();




            //Dependency Injection for Business Services
            services.AddScoped<ISizeMasterService, SizeMasterService>();
            services.AddScoped<IColorMasterService, ColorMasterService>();
            services.AddScoped<IUserTypeMasterService, UserTypeMasterService>();
            services.AddScoped<IBrandLogoMasterService,BrandLogoMasterService>();
            services.AddScoped<ICategoryMasterService, CategoryMasterService>();
            //services.AddScoped<IPageMasterService, PageMasterService>();

        }

        public static void AddConfigure(this IApplicationBuilder app,IWebHostEnvironment env)
        {
                if (env.IsDevelopment() || env.IsProduction())
                {
                    app.UseRouting();
                    app.UseSwagger();
                    app.UseSwaggerUI(c =>
                    {
                        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Tosh Web API V1");
                    });
                
                
            }
            app.UseCors("CorsPolicy");
            app.UseStaticFiles();



        }
}
}
