namespace Orchard.Glimpse {
    // Glimpse 1.x (TimelineCategoryItem) is not compatible with .NET 8.0.
    // TimelineCategories now holds plain string category names as a migration stub.
    public class TimelineCategories {
        public static string Cache => "Cache";
        public static string Layers => "Layers";
        public static string Parts => "Parts";
        public static string ContentManager => "Content Manager";
        public static string Shapes => "Shapes";
        public static string Authorizer => "Authorizer";
        public static string Widgets => "Widgets";
    }
}