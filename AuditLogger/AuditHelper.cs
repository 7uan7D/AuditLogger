using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.ComponentModel.DataAnnotations.Schema;

namespace AuditLogger
{
    public static class AuditHelper
    {
        public static AuditContext BuildContext<T>(T entity, string userId, string originIp)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            var entityType = entity.GetType();
            if (entityType.Namespace != null && entityType.Namespace.Contains("System.Data.Entity.DynamicProxies"))
            {
                entityType = entityType.BaseType;
            }
            var tableAttr = entityType.GetCustomAttribute<TableAttribute>();
            var tableName = tableAttr?.Name ?? entityType.Name;

            return new AuditContext
            {
                UserId = userId,
                TableName = tableName,
                OriginIp = originIp
            };
        }

        public static Dictionary<string, Change> DiffObjects<T>(T oldObj, T newObj, string prefix = "")
        {
            var changes = new Dictionary<string, Change>();

            if (oldObj == null || newObj == null)
                return changes;

            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in props)
            {
                if (!prop.CanRead || prop.GetIndexParameters().Length > 0)
                    continue;

                if (prop.GetCustomAttribute<AuditIgnoreAttribute>() != null)
                    continue;

                var displayAttr = prop.GetCustomAttribute<AuditDisplayAttribute>();
                var displayName = displayAttr?.DisplayName ?? prop.Name;

                var oldValue = prop.GetValue(oldObj);
                var newValue = prop.GetValue(newObj);

                if (prop.PropertyType.IsClass && prop.PropertyType != typeof(string))
                {
                    var nestedChanges = DiffObjects(oldValue, newValue, prefix + displayName + ".");
                    foreach (var kv in nestedChanges)
                    {
                        changes[kv.Key] = kv.Value;
                    }
                }
                else
                {
                    var oldStr = oldValue?.ToString();
                    var newStr = newValue?.ToString();

                    if (oldStr != newStr)
                    {
                        changes[prefix + displayName] = new Change
                        {
                            Old = oldStr,
                            New = newStr
                        };
                    }
                }
            }

            return changes;
        }
        public static string DetectAction<T>(T oldObj, T newObj)
        {
            if (oldObj == null && newObj != null)
                return "Create";
            if (oldObj != null && newObj == null)
                return "Delete";

            var changes = DiffObjects(oldObj, newObj);
            return changes.Count > 0 ? "Update" : "NoChange";
        }
    }
}
