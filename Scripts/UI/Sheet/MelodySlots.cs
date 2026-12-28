using CampCheck.Game.Characters;
using CampCheck.Game.Combat;
using Godot;
using static CampCheck.UI.Folio;

namespace CampCheck.UI;

/// <summary>The bard's Melody rotation: click a slot to pick its song, right-click to clear it.</summary>
public partial class CharacterSheetUI
{
    private readonly Button[] _songs=new Button[CombatEngine.MelodySlotCount];
    private readonly string?[] _songsShown=new string?[CombatEngine.MelodySlotCount];
    private CombatEngine? _melody;
    private Button _play=null!;
    private Control _melodyPanel=null!;
    private int _songIcons;
    internal event Action? MelodyChanged;
    internal Button MelodySlotForTest(int i)=>_songs[i];
    internal Button MelodyPlayForTest=>_play;
    internal bool MelodyClearForTest=>_songs.Append(_play).All(b=>RowsForTest.All(r=>!r.GetGlobalRect().Intersects(b.GetGlobalRect())));

    internal void BindMelody(CombatEngine combat,SpellBookUI book)
    {
        _melody=combat;
        // Bards only, also while debug mode allows every ability.
        var p=_melodyPanel=At(_root.GetChild<Control>(0),new Control {MouseFilter=Control.MouseFilterEnum.Ignore},0,0,0,0);
        Section(p,"Melody",1378,812,250);
        _play=Btn(p,"",1642,802,110,52,()=>{ combat.ToggleMelody(); UpdateMelody(); },size:21);
        _play.TooltipText="Plays the songs in order until you stop it or start another song yourself.\nThe Melody ability and /melody do the same.";
        for(int i=0;i<_songs.Length;i++)
        {
            int slot=i;
            void Assign(string? id)
            {
                combat.SetMelodySlot(slot,id);
                UpdateMelody();
                MelodyChanged?.Invoke();
            }
            var button=_songs[i]=Btn(p,"",1378+i*76,868,70,70,()=>book.PickSong($"Pick a song for Melody slot {slot+1}",Assign));
            Txt(p,(i+1).ToString(),1378+i*76,940,70,28,18,Muted,align:HorizontalAlignment.Center);
            HoverCard.Attach(button,()=>AbilityDatabase.Get(combat.MelodySlots[slot]) is {} song ? AbilityCards.For(_character,song,"","Click to change  ·  Right-click to remove") : []);
            button.GuiInput+=e=>{
                if(e is not InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Right}) return;
                button.AcceptEvent();
                if(combat.MelodySlots[slot].Length>0) Assign(null);
            };
        }
        UpdateMelody();
    }

    private void UpdateMelody()
    {
        if(_melody==null) return;
        _melodyPanel.Visible=_character.Class==ClassId.Bard;
        if(_songIcons!=GameIcons.Version) { _songIcons=GameIcons.Version; Array.Fill(_songsShown,null); }
        _play.Text=_melody.IsMelodyEnabled ? "Stop" : "Play";
        _play.Disabled=!_melody.MelodySlots.Any(id=>id.Length>0);
        for(int i=0;i<_songs.Length;i++)
        {
            string id=_melody.MelodySlots[i];
            if(_songsShown[i]==id) continue;
            _songsShown[i]=id;
            Clear(_songs[i]);
            var song=AbilityDatabase.Get(id);
            _songs[i].TooltipText=song==null ? "Empty Melody slot\nClick to pick a song" : "";
            if(song==null) continue;
            var (symbol,tone)=SpellBookUI.Symbol(song);
            Icon(_songs[i],symbol,5,5,60,tone);
        }
    }
}
