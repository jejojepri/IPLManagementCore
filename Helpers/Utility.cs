namespace IPLManagementCore.Helpers
{
    public static class Utility
    {
        public static string FormatRupiah(decimal angka)
        {
            return "Rp " + angka.ToString("N0");
        }
    }
}
