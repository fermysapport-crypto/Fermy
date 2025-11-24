using Fermy_BackEnd.Models.Data;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

public static class PermissionSeeder
{
    public static void SeedPermissions(DbEntity context)
    {
        var controllers = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t.IsSubclassOf(typeof(ControllerBase)));

        var adminRole = context.Roles.FirstOrDefault(r => r.Name == "Admin");
        if (adminRole == null)
        {
            adminRole = new Role
            {
                Name = "Admin",
                Description = "Full administrative access to the system"
            };
            context.Roles.Add(adminRole);
            context.SaveChanges();
        }

        foreach (var controller in controllers)
        {
            var methods = controller.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(m => m.IsPublic && !m.IsDefined(typeof(NonActionAttribute)));

            foreach (var method in methods)
            {
                string endpoint = $"/{controller.Name.Replace("Controller", "")}/{method.Name}";
                string httpMethod = "GET";
                if (method.GetCustomAttribute<HttpPostAttribute>() != null) httpMethod = "POST";
                if (method.GetCustomAttribute<HttpPutAttribute>() != null) httpMethod = "PUT";
                if (method.GetCustomAttribute<HttpDeleteAttribute>() != null) httpMethod = "DELETE";
                if (method.GetCustomAttribute<HttpPatchAttribute>() != null) httpMethod = "PATCH";

                if (context.Permissions.Any(p => p.Endpoint == endpoint && p.Method == httpMethod))
                    continue;

                var permission = new Permission
                {
                    Name = $"{controller.Name.Replace("Controller", "")}.{method.Name}",
                    Endpoint = endpoint,
                    Method = httpMethod,
                    Description = $"Auto generated permission for {endpoint}"
                };

                permission.Roles = new List<Role> { adminRole };

                context.Permissions.Add(permission);
            }
        }

        context.SaveChanges();
    }
}
