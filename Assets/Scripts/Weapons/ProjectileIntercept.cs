using System;
using UnityEngine;

// TurretAim'in kullandığı önleme matematiği. Component değildir; objeye eklenmez ve durum saklamaz.
// Hedefin güncel hızını koruyacağını ve merminin sabit süratle düz uçacağını varsayar.
public static class ProjectileIntercept
{
    // origin namlu konumu, targetVelocity dünya hız vektörü, projectileSpeed merminin süratidir.
    // true: mermi ömrü içinde buluşma var, out point önleme noktasıdır.
    // false: çözüm yok; out point mevcut hedef konumu olarak kalır.
    public static bool TryGetPoint(Vector3 origin, Vector3 targetPosition, Vector3 targetVelocity,
        float projectileSpeed, float maxFlightTime, out Vector3 point)
    {
        // Tüm erken çıkışlarda TurretAim'in kullanabileceği mevcut hedef konumunu hazır tut.
        point = targetPosition;
        // Hızı veya ömrü olmayan mermi için gelecekte bir buluşma hesaplama.
        if (projectileSpeed <= 0f || maxFlightTime <= 0f)
            return false;

        // Namlu ile hedefin başlangıç farkı. Kareli terimlerde hassasiyet için double kullanılır.
        Vector3 offset = targetPosition - origin;
        double speedSquared = (double)projectileSpeed * projectileSpeed;
        double velocitySquared = (double)targetVelocity.x * targetVelocity.x +
            (double)targetVelocity.y * targetVelocity.y + (double)targetVelocity.z * targetVelocity.z;
        // |offset + hedefHızı*t|² = mermiSürati²*t² açılırsa a*t² + b*t + c = 0 elde edilir.
        // a hız karelerinin farkı, b yön/hız iç çarpımının iki katı, c mesafenin karesidir.
        double a = velocitySquared - speedSquared;
        double b = 2.0 * ((double)offset.x * targetVelocity.x +
            (double)offset.y * targetVelocity.y + (double)offset.z * targetVelocity.z);
        double c = (double)offset.x * offset.x + (double)offset.y * offset.y + (double)offset.z * offset.z;
        // Namlu ve hedef zaten neredeyse aynı noktadaysa anlamlı bir önleme yönü yoktur.
        if (c <= 0.000001)
            return false;

        // Aradığımız t, atıştan buluşmaya kadar geçen saniyedir.
        double flightTime;
        // Hızlar eşit/yakınsa a yaklaşık sıfırdır; ikinci derece yerine b*t + c = 0 çözülür.
        if (Math.Abs(a) <= 0.00000001 * Math.Max(1.0, velocitySquared + speedSquared))
        {
            // b de sıfırsa bölme yapılamaz ve bu mesafeyi kapatan çözüm yoktur.
            if (Math.Abs(b) <= 0.00000001)
                return false;
            flightTime = -c / b;
        }
        else
        {
            // Diskriminant negatifse denklemin gerçek zaman çözümü yoktur: mermi yetişemez.
            double discriminant = b * b - 4.0 * a * c;
            if (discriminant < 0.0)
                return false;

            // q, birbirine yakın sayıları çıkarırken oluşan hassasiyet kaybını azaltır.
            // Aynı denklemin iki kökü first = q/a ve second = c/q olarak hesaplanır.
            double root = Math.Sqrt(discriminant);
            double q = -0.5 * (b + (b >= 0.0 ? root : -root));
            // Sonraki c/q hesabında sıfıra bölmeyi engelle.
            if (Math.Abs(q) <= 0.00000001)
                return false;
            double first = q / a;
            double second = c / q;
            // Negatif kök geçmiş zamanı anlatır; yalnızca gelecekteki en erken buluşmayı seç.
            // İlk kök uygun değilse sonsuz, ikinci pozitif kökün seçilebilmesini sağlar.
            flightTime = first > 0.0 ? first : double.PositiveInfinity;
            if (second > 0.0 && second < flightTime)
                flightTime = second;
        }

        // Geçersiz/geçmiş zamanı veya mermi yok olduktan sonraki buluşmayı kabul etme.
        if (double.IsNaN(flightTime) || double.IsInfinity(flightTime) ||
            flightTime <= 0.0 || flightTime > maxFlightTime)
            return false;

        // Mevcut konuma hız × süre eklenerek gelecekteki nişan noktası bulunur.
        // Projectile araç hızını miras almaz; bu yüzden burada atıcının hızı çıkarılmaz.
        // Sonuç yalnızca kuleyi yönlendirir, uçuş halindeki mermiyi takip ettirmez.
        point = targetPosition + targetVelocity * (float)flightTime;
        return true;
    }
}
