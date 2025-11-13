using ItemManagementSystem.Service;
using ItemManagementSystem.Service.Interface;
using ItemManagementSystem.Service.Services;
using System.Web.Http;
using Unity;

public static class UnityConfig
{
    public static void RegisterComponents()
    {
        var container = new UnityContainer();
        container.RegisterType<IItemService, ItemService>();
        container.RegisterType<IItemSqlService, ItemSqlService>();
        GlobalConfiguration.Configuration.DependencyResolver =
            new Unity.WebApi.UnityDependencyResolver(container);
    }
}
