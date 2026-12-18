using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Cowboy.CowboyCode.Character;
using Cowboy.CowboyCode.Extensions;

namespace Cowboy.CowboyCode.Potions;

[Pool(typeof(CowboyPotionPool))]
public abstract class CowboyPotion : CustomPotionModel
{
	public override string? CustomPackedImagePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
	public override string? CustomPackedOutlinePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}