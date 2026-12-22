namespace BusinessObject.Helpers
{
    public static class PageQuery
    {
        public const int DefaultPageSize = 20;
        public const int MaxPageSize = 100;

        public static (int Page, int PageSize, int Skip, int Take) Normalize(int page, int pageSize)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);
            return (page, pageSize, (page - 1) * pageSize, pageSize);
        }
    }
}
