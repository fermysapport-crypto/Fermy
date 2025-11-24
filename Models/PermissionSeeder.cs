using Fermy_BackEnd.Models.Data;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Text.RegularExpressions;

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
            var controllerRoute = controller.GetCustomAttribute<RouteAttribute>()?.Template
                                  ?? controller.Name.Replace("Controller", "").ToLower();

            var methods = controller.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(m => m.IsPublic && !m.IsDefined(typeof(NonActionAttribute)));

            foreach (var method in methods)
            {
                string httpMethod = "GET";
                string methodRoute = null!;

                var postAttr = method.GetCustomAttribute<HttpPostAttribute>();
                var getAttr = method.GetCustomAttribute<HttpGetAttribute>();
                var putAttr = method.GetCustomAttribute<HttpPutAttribute>();
                var deleteAttr = method.GetCustomAttribute<HttpDeleteAttribute>();
                var patchAttr = method.GetCustomAttribute<HttpPatchAttribute>();

                if (postAttr != null) { httpMethod = "POST"; methodRoute = postAttr.Template ?? method.Name; }
                else if (getAttr != null) { httpMethod = "GET"; methodRoute = getAttr.Template ?? method.Name; }
                else if (putAttr != null) { httpMethod = "PUT"; methodRoute = putAttr.Template ?? method.Name; }
                else if (deleteAttr != null) { httpMethod = "DELETE"; methodRoute = deleteAttr.Template ?? method.Name; }
                else if (patchAttr != null) { httpMethod = "PATCH"; methodRoute = patchAttr.Template ?? method.Name; }

                if (methodRoute == null) continue;

                var endpoint = $"/{controllerRoute}/{methodRoute}".Replace("//", "/").ToLower();

                if (context.Permissions.Any(p => p.Endpoint == endpoint && p.Method == httpMethod))
                    continue;

                var friendlyName = ToFriendlyName(method.Name);

                var permission = new Permission
                {
                    Name = friendlyName,
                    Endpoint = endpoint,
                    Method = httpMethod,
                    Description = friendlyName,
                    Roles = new List<Role> { adminRole }
                };

                context.Permissions.Add(permission);
            }
        }

        context.SaveChanges();
    }

    private static string ToFriendlyName(string methodName)
    {
        var result = Regex.Replace(methodName, "([a-z])([A-Z])", "$1 $2");
       
        result = result.Replace("_", " ");
        var words = result.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                          .Select(w => char.ToUpper(w[0]) + w.Substring(1));
        return string.Join(" ", words);
    }
}
