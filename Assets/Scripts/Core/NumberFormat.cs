using System.Globalization;

namespace ChronoSavior.Core
{
    /// <summary>
    /// 화면에 띄우는 큰 수 줄임 표기 — 원본 `fmtNum`(project_test.html:988)·`NUM_UNITS`(:987) 그대로.
    /// 1만 미만은 정수 그대로, 그 위로는 1000 단위로 K·M·B·T·Qa·Qi를 붙인다(100 이상 소수 0자리, 10 이상 1자리, 그 밑 2자리).
    /// </summary>
    public static class NumberFormat
    {
        static readonly string[] Units = { "K", "M", "B", "T", "Qa", "Qi" };

        public static string Short(double n)
        {
            n = System.Math.Floor(n);
            if (double.IsInfinity(n) || double.IsNaN(n)) return "∞";
            string neg = n < 0 ? "-" : "";
            double v = System.Math.Abs(n);
            if (v < 10000) return neg + v.ToString("0", CultureInfo.InvariantCulture);
            int u = -1;
            while (v >= 1000 && u < Units.Length - 1) { v /= 1000; u++; }
            if (v >= 1000) return neg + System.Math.Abs(n).ToString("0.00e+0", CultureInfo.InvariantCulture);
            string s = v >= 100 ? v.ToString("F0", CultureInfo.InvariantCulture)
                     : v >= 10 ? v.ToString("F1", CultureInfo.InvariantCulture)
                     : v.ToString("F2", CultureInfo.InvariantCulture);
            return neg + s + Units[u];
        }
    }
}
