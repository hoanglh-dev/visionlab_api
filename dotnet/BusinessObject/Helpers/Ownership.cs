namespace BusinessObject.Helpers
{
    public static class Ownership
    {
        // Admins moderate everything; everyone else only their own rows.
        public static bool CanModify(string? ownerId, string userId, bool isAdmin) =>
            isAdmin || (!string.IsNullOrEmpty(ownerId) && ownerId == userId);
    }
}
