/// <summary>
/// نظام الطاقة (الميزة الأولى من ابتكارنا): بيحسب الإنتاج من الشمس والرياح والمية
/// حسب الطقس والوقت، وبيقارنه باستهلاك المدينة.
/// </summary>
public class EnergySystem
{
    public const float MaxSolar = 100f, MaxWind = 100f, MaxHydro = 60f;

    public float Solar, Wind, Hydro;   // الإنتاج الحالي (kW)
    public float Total => Solar + Wind + Hydro;
    public float Demand;               // استهلاك المدينة
    public float Ratio;                // الإنتاج ÷ الاستهلاك (0..1)

    public void Update(SceneState s, float dt)
    {
        float solarT = MaxSolar * s.SunElevation * (1f - 0.75f * s.CloudCover);
        float windT = MaxWind * Math.Clamp(s.Wind / 8f, 0f, 1f);
        float hydroT = 25f + 35f * s.Rain;

        float k = 1f - MathF.Exp(-dt * 2f);
        Solar += (solarT - Solar) * k;
        Wind += (windT - Wind) * k;
        Hydro += (hydroT - Hydro) * k;

        Demand = 80f + 70f * s.Night;   // الاستهلاك بيزيد بالليل
        Ratio = Math.Clamp(Total / Demand, 0f, 1f);
    }
}
