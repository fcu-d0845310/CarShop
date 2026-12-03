namespace CarShop.Infrastructure.Security
{
    public static class IDMasker
    {
        public static string Mask(string id)
        {
            if(id.Length != 10)
            {
                throw new InvalidOperationException("身分證長度錯誤");
            }

            return id[..3] + "****" + id[^3..];
        }
    }
}
