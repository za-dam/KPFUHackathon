using Godot;
using ZilantGodot.Game;

namespace ZilantGodot.UI;

/// <summary>Экран выбора формулировки закона. Используется у двери/терминала, не является инвентарём.</summary>
public partial class LawQuestionOverlay : CanvasLayer
{
    private Control _root = null!;
    private VBoxContainer _answers = null!;
    private Label _prompt = null!;
    private Action<int>? _onAnswered;

    public override void _Ready()
    {
        AddToGroup("law_question_overlay");
        Layer = 35;
        ProcessMode = ProcessModeEnum.Always;
        _root = new ColorRect { Color = new Color(0.02f, 0.02f, 0.045f, 0.92f), Visible = false };
        _root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(_root);

        var center = new CenterContainer();
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        _root.AddChild(center);

        var box = new VBoxContainer { CustomMinimumSize = new Vector2(450, 0) };
        box.AddThemeConstantOverride("separation", 10);
        center.AddChild(box);

        var title = new Label { Text = "ВОССТАНОВЛЕНИЕ ЗАКОНА", HorizontalAlignment = HorizontalAlignment.Center };
        title.AddThemeFontSizeOverride("font_size", 22);
        box.AddChild(title);
        _prompt = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart };
        box.AddChild(_prompt);
        _answers = new VBoxContainer();
        _answers.AddThemeConstantOverride("separation", 7);
        box.AddChild(_answers);
        var cancel = new Button { Text = "Отойти" };
        cancel.Pressed += HideQuestion;
        box.AddChild(cancel);
    }

    public void ShowQuestion(string prompt, IReadOnlyList<string> answers, Action<int> onAnswered)
    {
        if (_answers == null)
            return;

        _onAnswered = onAnswered;
        _prompt.Text = prompt;
        foreach (Node child in _answers.GetChildren())
        {
            _answers.RemoveChild(child);
            child.QueueFree();
        }

        for (int i = 0; i < answers.Count; i++)
        {
            int selected = i;
            var button = new Button
            {
                Text = $"{i + 1}. {answers[i]}",
                CustomMinimumSize = new Vector2(0, 42),
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
            };
            button.Pressed += () =>
            {
                SfxManager.PlayUi();
                _root.Visible = false;
                GetTree().Paused = false;
                _onAnswered?.Invoke(selected);
            };
            _answers.AddChild(button);
        }

        UiTextScale.ApplyTo(_root);
        _root.Visible = true;
        GetTree().Paused = true;
    }

    private void HideQuestion()
    {
        _root.Visible = false;
        GetTree().Paused = false;
        _onAnswered = null;
    }
}
