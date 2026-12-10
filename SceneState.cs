/// <summary>
/// حالة المشهد الحالية: الوقت، الشمس، الطقس، الإضاءة. كل الكلاسات بتقرا منها.
/// </summary>
public class SceneState
{
    public float Time;          // 0..1  (0 = منتصف الليل، 0.25 = شروق، 0.5 = ضهر، 0.75 = غروب)
    public float Night;         // 0 = نهار كامل ، 1 = ليل كامل
    public float SunElevation;  // 0..1 ارتفاع الشمس
    public float SunX, SunY;    // مكان الشمس
    public float MoonX, MoonY;  // مكان القمر
    public float Wind;          // سرعة الرياح الحالية
    public float CloudCover;    // كثافة السحاب 0..1
    public float Rain;          // شدة المطر 0..1
    public float Light = 1f;    // إضاءة عامة للمشهد (بتقل بالليل والغيم)
    public float LitRatio;      // نسبة شبابيك المدينة المنورة
    public float Anim;          // زمن حقيقي للأنيميشن (مستمر حتى لو الوقت واقف)
}
