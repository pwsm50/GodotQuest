using CampCheck.Game;
using CampCheck.Game.Content;
using CampCheck.Game.Items;
using CampCheck.Player;
using CampCheck.Shared;
using Godot;

namespace CampCheck.World;

public partial class ContentWorldRenderer
{
    // Keep the spawn actor available to respawn independently of this kill.
    private readonly Dictionary<string,Actor> _corpses=new();
    internal int CorpseCount=>_corpses.Count;
    internal Node3D? CorpseOf(string id)=>_corpses.GetValueOrDefault(id)?.Holder;
    /// <summary>Shows or hides each corpse, by its id and name.</summary>
    internal void ShowCorpses(Func<string,string,bool> shown)
    {
        foreach(var (id,body) in _corpses)
            if(shown(id,body.Npc.Name) is var show && body.Holder.Visible!=show) body.Holder.Visible=show;
    }
    private CorpseBeacon? _beacon;
    internal CorpseBeacon? BeaconForTest=>_beacon;
    /// <summary>The corpse that the player has asked to be shown.</summary>
    internal string? MarkedCorpse=>_beacon?.Id;
    /// <summary>Makes a corpse stand out for a minute. Null ends that.</summary>
    internal void MarkCorpse(string? id)
    {
        if(_beacon==null) AddChild(_beacon=new(CorpseOf));
        _beacon.Mark(id);
    }

    /// <summary>The body that a creature without loot left, while it lies there.</summary>
    internal Node3D? UnclaimedCorpseOf(string npc)=>_fading.TryGetValue(npc,out var lying) ? CorpseOf(lying.Id) : null;

    /// <summary>How a body was posed and how high it was when a corpse took its place. Down: it was already falling or lying.</summary>
    internal readonly record struct LastPose(string Clip,double At,bool Down,float Y)
    {
        internal static LastPose Of(AnimationPlayer player,string? falls,float y)
        {
            // A clip that has ended is no longer the current one, only the assigned one.
            bool runs=player.CurrentAnimation!="", down=falls!=null && (runs ? player.CurrentAnimation : player.AssignedAnimation)==falls;
            return new(runs ? player.CurrentAnimation : "",runs ? player.CurrentAnimationPosition : double.MaxValue,down,y);
        }
    }

    /// <summary>How another player's body is posed now.</summary>
    internal LastPose? PoseOf(string npc)
        =>_actors.TryGetValue(npc,out var a) && a.AnimPlayers.FirstOrDefault() is {} ap ? LastPose.Of(ap.Player,ap.Clips.GetValueOrDefault(AvatarAnimState.Death),a.Holder.Position.Y) : null;

    /// <summary>How far a corpse has fallen, in seconds of its clip, or null without such a clip. For checks.</summary>
    internal double? FallOf(string id)
        =>_corpses.GetValueOrDefault(id)?.AnimPlayers.FirstOrDefault(a=>a.Clips.ContainsKey(AvatarAnimState.Death))?.Player is {} p ? p.CurrentAnimation!="" ? p.CurrentAnimationPosition : double.MaxValue : null;

    internal void ShowCorpse(PlayerCorpse corpse,bool restored,LastPose? from=null)
        =>ShowCorpse(new Remains {Id=corpse.Id,Name=corpse.Name,Model=corpse.Model,Height=corpse.Height,X=corpse.X,Y=corpse.Y,Z=corpse.Z,Yaw=corpse.Yaw,
            Worn=WornGear.Of(corpse).Items,Face=corpse.Face},restored,named:true,from);

    /// <summary>Bodies that would fade by themselves, by the creature they were.</summary>
    private readonly Dictionary<string,(string Id,Tween Fade)> _fading=new();

    /// <summary>Another player's corpse or kill. A kill that already lies there is kept from fading.</summary>
    internal void ShowBody(Remains record,bool named,string source,LastPose? from=null)
    {
        if(source.Length>0 && _fading.Remove(source,out var lying) && _corpses.Remove(lying.Id,out var body))
        {
            lying.Fade.Kill();
            _corpses.Add(record.Id,body);
        }
        else
        {
            if(record.Source.Length==0) record.Source=source;
            ShowCorpse(record,from==null,named,from);
        }
    }

    internal void ShowCorpse(Remains record,bool restored)=>ShowCorpse(record,restored,named:false);

    private void ShowCorpse(Remains record,bool restored,bool named,LastPose? from=null)
    {
        if(_corpses.ContainsKey(record.Id)) return;
        if(record.Chest) { ShowChest(record); return; }
        // Older saves did not note the armor. Whoever has the same name here wears the same.
        (int,int)? look=record.Skin is {} skin ? (skin,record.Head)
            : _runtime.Npcs.FirstOrDefault(n=>n.Name==record.Name && n.Def.ModelCode==record.Model) is {} alike ? ActorModels.LookOf(_models.Zone,alike.Def) : null;
        var actor=BuildActor(new SpawnedNpc {
            Def=new NpcDef { Id=record.Id,Name=record.Name,ModelCode=record.Model,HeightFeet=record.Height,Look=look,Face=record.Face,GearType=record.Kind },
            WorldX=record.X,WorldY=record.Y,WorldZ=record.Z,Yaw=record.Yaw,IsAlive=false },record.Held ?? []);
        if(record.Worn is {} worn) Dress(actor,new(worn,record.Face));
        actor.Label.Visible=named;
        if(named) { actor.Label.Text=record.Name; actor.Label.Position=Vector3.Up*1.2f; }
        var holder=actor.Holder;
        _corpses.Add(record.Id,actor);
        if(actor.Legs is {} legs)
        {
            legs.Collapse(restored ? null : _actors.Values.FirstOrDefault(a=>a.Legs!=null && a.Npc.Name==record.Name && a.Npc.WorldX==record.X && a.Npc.WorldZ==record.Z)?.Legs,restored);
            if(!restored) holder.SetMeta("death_end",(long)Time.GetTicksMsec()+(long)(SpiderLegs.DeathSeconds*1000)+40);
            return;
        }
        float duration=0;
        var last=from!=null ? null : _actors.Values.FirstOrDefault(a=>a.Npc.Name==record.Name && a.Npc.WorldX==record.X && a.Npc.WorldZ==record.Z)?.AnimPlayers.FirstOrDefault();
        var pose=from ?? (last is {Player: var body} ? LastPose.Of(body,null,record.Y) : default);
        foreach(var ap in actor.AnimPlayers)
        {
            var player=ap.Player;
            player.Pause();
            if(!ap.Clips.TryGetValue(AvatarAnimState.Death,out var clip)) continue;
            double end=NearMobTemplate.ConfigureClip(player,clip,loop:false);
            if(end<=0) continue;
            if(!restored && last is {} winged && winged.Player.CurrentAnimation.ToString().StartsWith("flight/",StringComparison.Ordinal)) DragonFlight.Teach(player,actor.Rig);
            // Fall from whatever the creature was doing.
            if(!restored && !pose.Down && !string.IsNullOrEmpty(pose.Clip) && pose.Clip!=clip && player.HasAnimation(pose.Clip))
            {
                player.Play(pose.Clip,0);
                player.Seek(pose.At,true);
                player.Play(clip,.1);
            }
            else player.Play(clip,0);
            player.SpeedScale=PlayerController.AnimationSpeedMultiplier;
            duration=Math.Max(duration,(float)end/player.SpeedScale);
            void Freeze()
            {
                player.Seek(end,true);
                player.Pause();
            }
            if(restored || pose.Down && pose.At>=end) Freeze();
            else
            {
                // The rest of a fall that had already begun.
                if(pose.Down) player.Seek(pose.At,true);
                player.AnimationFinished+=_=>Freeze();
            }
        }
        if(duration>0 && EqModelSizes.CorpseOrigin(Path.GetFileNameWithoutExtension(actor.Template.SourcePath),record.Height) is {} origin)
        {
            // It is down after half of the clip.
            var lying=Vector3.Up*origin;
            if(restored) actor.Model.Position=lying;
            else holder.CreateTween().TweenProperty(actor.Model,"position",lying,duration*.5f);
        }
        if(duration==0)
        {
            // A missing clip still gets a visible collapse, including on static meshes.
            duration=.55f;
            var pivot=new Node3D();
            holder.AddChild(pivot);
            pivot.Position=Vector3.Up*actor.CenterY;
            actor.Model.Reparent(pivot);
            void Fall(float t)
            {
                pivot.Rotation=Vector3.Right*(t*Mathf.Pi*.5f);
                pivot.Position=Vector3.Up*Mathf.Lerp(actor.CenterY,actor.HeightMeters*.14f,t);
            }
            if(restored) Fall(1);
            else holder.CreateTween().TweenMethod(Callable.From<float>(Fall),0f,1f,duration).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        }
        if(!restored && ArenaFight.Flies(record.Source) && _runtime.FindNpc(record.Source) is {Hover: > 0} flew)
        {
            holder.Position+=Vector3.Up*flew.Hover;
            holder.CreateTween().TweenProperty(holder,"position:y",record.Y,.85f).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        }
        // Whoever died in the air comes down to where the corpse lies.
        if(from is {} high && high.Y-record.Y is >.3f and var drop)
        {
            holder.Position=new Vector3(record.X,high.Y,record.Z);
            holder.CreateTween().TweenProperty(holder,"position:y",record.Y,Math.Min(1.2f,MathF.Sqrt(drop/4.9f))).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        }
        // Even instant auto-loot should let the death animation finish.
        if(!restored) holder.SetMeta("death_end",(long)Time.GetTicksMsec()+(long)(duration*1000)+40);
    }

    /// <summary>A body nobody can loot. It fades from the world by itself.</summary>
    internal void ShowUnclaimedCorpse(SpawnedNpc npc)
    {
        // Only whoever may loot it finds something that it left.
        if(ArenaFight.Escapes(npc)) return;
        var record=Remains.Of(_models.Zone,npc);
        ShowCorpse(record,false);
        var tween=_corpses[record.Id].Holder.CreateTween();
        tween.TweenInterval(GameplaySession.GuardCorpseSeconds);
        tween.TweenCallback(Callable.From(()=>{ _fading.Remove(npc.Id); RemoveCorpse(record.Id); }));
        _fading[npc.Id]=(record.Id,tween);
    }

    internal void RemoveCorpse(string id)
    {
        if(!_corpses.Remove(id,out var body)) return;
        var holder=body.Holder;
        double delay=(holder.GetMeta("death_end",0L).AsInt64()-(long)Time.GetTicksMsec())/1000.0;
        if(delay<=0) holder.QueueFree();
        else
        {
            var tween=holder.CreateTween();
            tween.TweenInterval(delay);
            tween.TweenCallback(Callable.From(holder.QueueFree));
        }
    }
}
