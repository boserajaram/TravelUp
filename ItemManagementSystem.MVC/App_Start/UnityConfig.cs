using ItemManagementSystem.Service.Services;
using ItemManagementSystem.Service.Interface;
using System.Web.Mvc;
using Unity.AspNet.Mvc;
using Unity;

namespace ItemManagementSystem.MVC.App_Start
{
    public static class UnityConfig
    {
        private static IUnityContainer _container;

        public static void RegisterComponents()
        {
            _container = new UnityContainer();

            // Register dependencies
            _container.RegisterType<IItemService, ItemService>();
            _container.RegisterType<IApiClientService, ApiClientService>(
                new Unity.Injection.InjectionConstructor("https://localhost:44340/"));

            // Set MVC dependency resolver
            DependencyResolver.SetResolver(new UnityDependencyResolver(_container));
        }

        public static IUnityContainer GetConfiguredContainer()
        {
            return _container;
        }
    }
}
