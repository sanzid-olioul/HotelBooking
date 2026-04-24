using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Common.Extensions
{
    public static class EnumExtensions
    {
        public static string GetDisplayName(this Enum enumValue)
        {
            if (enumValue == null)
                return string.Empty;

            var memberInfo = enumValue.GetType()
                                      .GetMember(enumValue.ToString());

            if (memberInfo.Length > 0)
            {
                var attribute = memberInfo[0]
                    .GetCustomAttribute<DisplayAttribute>();

                if (attribute != null)
                    return attribute.Name ?? enumValue.ToString();
            }

            return enumValue.ToString();
        }
    }
}
