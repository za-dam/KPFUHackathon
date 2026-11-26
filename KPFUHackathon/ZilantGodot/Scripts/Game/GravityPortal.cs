using Godot;
using ZilantGodot.UI;

namespace ZilantGodot.Game;

/// <summary>Портал уровня 2: синий включает лунную гравитацию, красный — земную.</summary>
public partial class GravityPortal : Area2D
{
    [Export] public bool Moon { get; set; } = true;

    public override void _Ready()
    {
        CollisionLayer = 0;
        CollisionMask = 1;
        Monitoring = true;
        ZIndex = 8;

        AddChild(new Sprite2D
        {
            Texture = GD.Load<Texture2D>(Moon
                ? "res://Assets/portals/portal_moon_blue.png"
                : "res://Assets/portals/portal_earth_red.png"),
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest
        });
        AddChild(new CollisionShape2D { Shape = new RectangleShape2D { Size = new Vector2(24, 96) } });
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (!body.IsInGroup("player"))
            return;

        bool alreadyMoon = GravityService.IsMoonMode;
        if (Moon)
            GravityService.SetMoon();
        else
            GravityService.SetEarth();

        if (alreadyMoon != Moon)
        {
            SfxManager.PlayPortal();
            SubtitleOverlay.ShowGlobal(Moon ? "Портал: лунная гравитация (g ≈ 1,62 м/с²)" : "Портал: земная гравитация (g ≈ 9,81 м/с²)", 1.6f);
        }
    }
}
