using ECommece.Core.ServiceContracts;
using ECommerce.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ECommece.Core
{
    public static class DependencyInjecion
    { 
        public static IServiceCollection AddCore(this IServiceCollection services)
        {
            services.AddTransient<IUserService, UserService>();
            return services;
        }
    }
}
