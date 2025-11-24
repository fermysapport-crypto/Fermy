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
                string endpoint = null!;
                string httpMethod = "GET";

                var postAttr = method.GetCustomAttribute<HttpPostAttribute>();
                var getAttr = method.GetCustomAttribute<HttpGetAttribute>();
                var putAttr = method.GetCustomAttribute<HttpPutAttribute>();
                var deleteAttr = method.GetCustomAttribute<HttpDeleteAttribute>();
                var patchAttr = method.GetCustomAttribute<HttpPatchAttribute>();

                if (postAttr != null) { httpMethod = "POST"; endpoint = postAttr.Template ?? method.Name; }
                else if (getAttr != null) { httpMethod = "GET"; endpoint = getAttr.Template ?? method.Name; }
                else if (putAttr != null) { httpMethod = "PUT"; endpoint = putAttr.Template ?? method.Name; }
                else if (deleteAttr != null) { httpMethod = "DELETE"; endpoint = deleteAttr.Template ?? method.Name; }
                else if (patchAttr != null) { httpMethod = "PATCH"; endpoint = patchAttr.Template ?? method.Name; }

                if (context.Permissions.Any(p => p.Endpoint == endpoint && p.Method == httpMethod))
                    continue;

                // اسم و description من الـ method name
                var friendlyName = SplitCamelCase(method.Name);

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

    // تحويل "CreateNewCompany" → "Create New Company"
    private static string SplitCamelCase(string input)
    {
        return System.Text.RegularExpressions.Regex.Replace(input, "([a-z])([A-Z])", "$1 $2");
    }
}
