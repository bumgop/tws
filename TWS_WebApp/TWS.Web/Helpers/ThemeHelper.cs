using TWS.Web.Models;

namespace TWS.Web.Helpers
{
    public static class ThemeHelper
    {
        public static string GetBadgeClass(ThemeType type)
        {
            return type switch
            {
                ThemeType.TimePeriod => "bg-warning text-dark",
                ThemeType.Character => "bg-info text-dark", 
                ThemeType.General => "bg-primary",
                _ => "bg-primary"
            };
        }

        public static int GetSortOrder(ThemeType type)
        {
            return type switch
            {
                ThemeType.TimePeriod => 1,
                ThemeType.Character => 2,
                ThemeType.General => 3,
                _ => 3
            };
        }
    }
}