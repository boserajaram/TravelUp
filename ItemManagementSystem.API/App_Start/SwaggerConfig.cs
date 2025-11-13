using System.Web.Http;
using WebActivatorEx;
using ItemManagementSystem.API;
using Swashbuckle.Application;

[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]

namespace ItemManagementSystem.API
{
    public class SwaggerConfig
    {
        public static void Register()
        {
            var thisAssembly = typeof(SwaggerConfig).Assembly;

            GlobalConfiguration.Configuration
                .EnableSwagger(c =>
                    {
                        c.SingleApiVersion("v1", "ItemManagementSystem.API");
                    })
                .EnableSwaggerUi(c =>
                    {
                    });
        }
    }
}
