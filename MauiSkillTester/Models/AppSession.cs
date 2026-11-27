namespace Models
{
    /// <summary>
    /// שמירת מצב המשתמש המחובר (Session) במשתנה סטטי גלובלי,
    /// כדי שכל מסך באפליקציה יוכל לדעת מי מחובר ומה ההרשאה שלו.
    /// </summary>
    public static class AppSession
    {
        // המשתמש המחובר כרגע (null = אף אחד לא מחובר)
        public static User? CurrentUser { get; set; }

        public static bool IsLoggedIn => CurrentUser != null;

        // האם המשתמש המחובר הוא מנהל מערכת
        public static bool IsAdmin => CurrentUser?.UserRole == "Admin";
    }
}
