global using Godot;
public partial class Menue_buttons : Button{
    public override void _Ready()  {
        Pressed += ButtonPressed;
    }

    private new void ButtonPressed() {
        GD.Print(Name + " wurde gedrückt!");

        if (Name == "Singelplayer") {
            GetTree().ChangeSceneToFile("res://Packed_Scenes/menue/singelpalyer.tscn");
        }
        else if (Name == "Multiplayer") {
            GetTree().ChangeSceneToFile("res://Packed_Scenes/menue/singelpalyer.tscn");
        }
        else if (Name == "Settings") {

            GetTree().ChangeSceneToFile("res://Packed_Scenes/menue/settings.tscn");
        }
        else if (Name == "Mods") {

            GetTree().ChangeSceneToFile("res://Packed_Scenes/menue/mods.tscn");
        }
        else if (Name == "Quit"){
            GetTree().Quit();
        }

        else if (Name == "world") {

            GetTree().ChangeSceneToFile("res://scenes/world_movement.tscn");
        }
    }
}
