namespace RbacDemo.Models
{
    public static class Role
    {
        public const string Admin = "Admin";
        public const string Editor = "Editor";
        public const string Viewer = "Viewer";

        public static string[] All => new[] { Admin, Editor, Viewer };
    }
}
