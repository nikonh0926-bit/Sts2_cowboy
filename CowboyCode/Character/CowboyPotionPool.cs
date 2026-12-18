using BaseLib.Abstracts;
using Cowboy.CowboyCode.Extensions;
using Godot;

namespace Cowboy.CowboyCode.Character;

public class CowboyPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Cowboy.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}