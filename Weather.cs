/// <summary>أنواع الطقس</summary>
public enum WeatherType { Clear, Cloudy, Windy, Rainy }

/// <summary>
/// الطقس: بيحدد الرياح والسحاب والمطر، والتغيير بيحصل بالتدريج (Smooth Transition).
/// </summary>
public class Weather
{
    public WeatherType Type { get; private set; } = WeatherType.Clear;
    public float WindSpeed { get; private set; } = 2f;
    public float CloudCover { get; private set; } = 0.1f;
    public float Rain { get; private set; } = 0f;

    public float WindBoost = 1f;   // مضاعف الرياح من المستخدم
    public float EffectiveWind => Math.Clamp(WindSpeed * WindBoost, 0f, 10f);
    public string Name => Type.ToString();

    private float targetWind = 2f, targetCloud = 0.1f, targetRain = 0f;

    // الانتقال للطقس اللي بعده
    public void Next()
    {
        Type = (WeatherType)(((int)Type + 1) % 4);
        switch (Type)
        {
            case WeatherType.Clear: targetWind = 2f; targetCloud = 0.10f; targetRain = 0f; break;
            case WeatherType.Cloudy: targetWind = 3f; targetCloud = 0.75f; targetRain = 0f; break;
            case WeatherType.Windy: targetWind = 8f; targetCloud = 0.35f; targetRain = 0f; break;
            case WeatherType.Rainy: targetWind = 5f; targetCloud = 0.95f; targetRain = 1f; break;
        }
    }

    // تغيير ناعم ناحية القيم المطلوبة
    public void Update(float dt)
    {
        float k = 1f - MathF.Exp(-dt * 0.9f);
        WindSpeed += (targetWind - WindSpeed) * k;
        CloudCover += (targetCloud - CloudCover) * k;
        Rain += (targetRain - Rain) * k;
    }
}
