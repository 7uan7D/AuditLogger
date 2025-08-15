using System;

namespace AuditLogger
{
    [AttributeUsage(AttributeTargets.Property)]
    public class AuditDisplayAttribute : Attribute
    {
        public string DisplayName { get; }

        public AuditDisplayAttribute(string displayName)
        {
            DisplayName = displayName;
        }
    }
}
