namespace WashTrack.Application;

// Built-in symbol decoder, also used by the manual lookup in the Fabric Care screen.
public static class CareGuide
{
    public static readonly List<CareSymbolExplanation> All = new()
    {
        new("Wash tub", "Machine wash allowed. The number is the hottest water in °C. A hand in the tub means hand wash only."),
        new("Triangle", "Empty triangle: bleach allowed. Crossed-out triangle: no bleach at all."),
        new("Square with circle", "Tumble dry allowed. One dot is low heat, two dots is medium heat. Crossed out means air dry."),
        new("Iron", "Ironing allowed. One dot is cool, two is warm, three is hot. Crossed out means do not iron."),
        new("Circle", "Professional dry clean only. A crossed-out circle means never dry clean."),
    };
}
