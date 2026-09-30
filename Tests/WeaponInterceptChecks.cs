using System;
using UnityEngine;

// RunWeaponInterceptChecks.ps1 bu dosyayı gerçek ProjectileIntercept koduyla derleyip çalıştırır.
// Unity editörünü açmadan matematiği kontrol eder; fizik çarpışma veya PlayMode testi değildir.
internal static class WeaponInterceptChecks
{
    // Başarıyla tamamlanan kontrol sayısı; Main sonunda raporlanır.
    private static int checks;

    // Koşul yanlışsa testi hata ile bitir; doğruysa sayacı artır ve senaryonun adını yazdır.
    private static void Check(bool condition, string name)
    {
        if (!condition)
            throw new Exception("FAIL: " + name);
        checks++;
        Console.WriteLine("PASS: " + name);
    }

    // Testte dünya mesafesini bulur; merminin uçuş süresi = mesafe / sürat hesabında kullanılır.
    private static double Length(Vector3 value) => Math.Sqrt(
        (double)value.x * value.x + (double)value.y * value.y + (double)value.z * value.z);

    // Buluşma beklenen senaryo: gerçek çözücünün verdiği noktaya ulaşma süresini bağımsız hesaplar.
    // expectedTime verilirse bilinen çözümle de karşılaştırılır; -1 bu ek kontrolü kapatır.
    private static void Hit(string name, Vector3 origin, Vector3 position, Vector3 velocity,
        float speed, float lifetime, double expectedTime = -1.0)
    {
        bool found = ProjectileIntercept.TryGetPoint(origin, position, velocity, speed, lifetime, out Vector3 point);
        double time = Length(point - origin) / speed;
        // Mermi noktaya ulaştığında enemy de aynı yerde mi? Küçük float farklarına tolerans verilir.
        Vector3 enemyAtImpact = position + velocity * (float)time;
        Check(found && time > 0 && time <= lifetime && Length(point - enemyAtImpact) < 0.001 &&
            (expectedTime < 0 || Math.Abs(time - expectedTime) < 0.0001), name);
    }

    // Çözüm beklenmeyen senaryo: false dönmeli ve güvenli çıktı mevcut hedef konumu olarak kalmalı.
    private static void Miss(string name, Vector3 position, Vector3 velocity, float speed, float lifetime)
    {
        bool found = ProjectileIntercept.TryGetPoint(Vector3.zero, position, velocity, speed, lifetime, out Vector3 point);
        Check(!found && Length(point - position) < 0.0001, name);
    }

    // Derlenen test programının giriş noktasıdır; Unity'nin çağırdığı bir MonoBehaviour metodu değildir.
    private static void Main()
    {
        // Dünya başlangıcından uzakta bir namlu konumu seçerek offset hesabını da sınar.
        Vector3 origin = new Vector3(26.1f, 4.14f, 27.47f);
        Hit("stationary", origin, origin + new Vector3(0, 0, 50), Vector3.zero, 100, 5, 0.5);
        Hit("right lane approaching", origin, origin + new Vector3(25, 0, 65), new Vector3(0, 0, -25), 100, 5);
        Hit("left lane approaching", origin, origin + new Vector3(-25, 0, 65), new Vector3(0, 0, -25), 100, 5);
        Hit("crossing after collision", origin, origin + new Vector3(0, 0, 60), new Vector3(35, 0, -10), 100, 5);
        Hit("receding", origin, origin + new Vector3(10, 0, 60), new Vector3(0, 0, 25), 100, 5);
        Hit("rotated world axes", origin, origin + new Vector3(65, 0, -25), new Vector3(-25, 0, 0), 100, 5);
        // Doğrusal denklem, iki pozitif kök ve birbirine çok yakın hızlar sayısal uç durumları sınar.
        Hit("equal speed approaching / linear equation", Vector3.zero, new Vector3(0, 0, 100), new Vector3(0, 0, -100), 100, 5, 0.5);
        Hit("earliest of two positive roots", Vector3.zero, new Vector3(0, 0, 100), new Vector3(0, 0, -200), 100, 5, 1.0 / 3.0);
        Hit("near equal speed", Vector3.zero, new Vector3(0, 0, 100), new Vector3(0, 0, -99.99999f), 100, 5, 0.5);
        // Yetişilemeyen hedefler ve geçersiz hız/ömür için güvenli geri dönüş kontrol edilir.
        Miss("unreachable faster target", new Vector3(0, 0, 100), new Vector3(0, 0, 120), 100, 5);
        Miss("equal speed receding", new Vector3(0, 0, 100), new Vector3(0, 0, 100), 100, 5);
        Miss("no real intercept", new Vector3(0, 0, 100), new Vector3(200, 0, 0), 100, 5);
        Miss("outside projectile lifetime", new Vector3(0, 0, 100), Vector3.zero, 100, 0.5f);
        Miss("zero projectile speed", new Vector3(0, 0, 100), Vector3.zero, 0, 5);
        Miss("zero lifetime", new Vector3(0, 0, 100), Vector3.zero, 100, 0);
        Miss("coincident positions", Vector3.zero, Vector3.zero, 100, 5);

        // Eski merkeze nişanda hedefin geride bırakılmasını ve yeni önlemenin hareket yönünü kontrol et.
        Vector3 target = origin + new Vector3(25, 0, 65);
        Vector3 motion = new Vector3(0, 0, -25);
        double oldFlightTime = Length(target - origin) / 100;
        ProjectileIntercept.TryGetPoint(origin, target, motion, 100, 5, out Vector3 lead);
        Check(Length(motion * (float)oldFlightTime) > 10 && lead.z < target.z && lead.x == target.x,
            "lead corrects the old trailing aim in direction of travel");

        Console.WriteLine("Completed " + checks + " checks against the production intercept solver.");
    }
}
