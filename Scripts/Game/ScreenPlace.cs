namespace CampCheck.Game;

/// <summary>Where a player put a window, and on what screen. The rules for other screens are in Scripts/UI/ScreenPlaces.cs.</summary>
public sealed class ScreenPlace
{
    /// <summary>The screen it was put on. Zero in what was saved before screens were noted.</summary>
    public float ScreenWide {get;set;}
    public float ScreenHigh {get;set;}
    /// <summary>
    /// The place is a part of the whole screen. Before that, a HUD with another UI Scale than 100% covered less or more than the
    /// screen, and its windows were placed within that.
    /// </summary>
    public bool Whole {get;set;}
    /// <summary>A part of the room that the window leaves free, from 0 (left, top) to 1.</summary>
    public float X {get;set;}
    public float Y {get;set;}
    public float Scale {get;set;}=1;
    public int Columns {get;set;}
    public int Rows {get;set;}
    public float Width {get;set;}
    public float Height {get;set;}

    /// <summary>The size is that of the window it was snapped to, so it is not rounded to the grid.</summary>
    public bool Exact {get;set;}

    internal ScreenPlace Copy()=>(ScreenPlace)MemberwiseClone();
}
