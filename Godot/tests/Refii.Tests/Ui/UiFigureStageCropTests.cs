namespace Refii.Tests.Ui;

using GdUnit4;
using static GdUnit4.Assertions;
using Godot;
using Refii.Ui;

/// <summary>
/// The part of the canvas a single previewed model is drawn at (<see cref="Engine_UiFigureStage.CropFor"/>).
/// Pure arithmetic — no Godot node is built.
/// </summary>
[TestSuite]
public class UiFigureStageCropTests
{
	private static readonly Vector2I Screen = new(3840, 2160);

	/// <summary>The visible canvas in canvas units, square pixels: 3 pixels to a unit.</summary>
	private static readonly Vector2 Canvas = new(1280f, 720f);

	private const float Plane = Engine_UiFigureStage.CanvasPlaneDistance;

	/// <summary>An item card's model needs a small share of a 4K view, not all of it.</summary>
	[TestCase]
	public void AnItemTakesASmallPartOfTheScreen()
	{
		Rect2I part = Engine_UiFigureStage.CropFor(new Vector3(0f, 0f, -Plane), 1.5f, Canvas, Screen);
		AssertThat((long)part.Size.X * part.Size.Y * 6L).IsLess((long)Screen.X * Screen.Y);
	}

	/// <summary>Every corner of the sphere's box, near and far, lands inside the part on both axes.</summary>
	[TestCase]
	public void ThePartHoldsTheWholeModel()
	{
		foreach (Vector3 centre in new[]
		{
			new Vector3(0f, 0f, -Plane), new Vector3(3f, 2f, -Plane), new Vector3(-4f, -1f, -36f),
			new Vector3(0.5f, -2f, -44f), new Vector3(-6f, 3f, -Plane),
		})
		{
			foreach (float radius in new[] { 0.2f, 1f, 1.7f })
			{
				Rect2I part = Engine_UiFigureStage.CropFor(centre, radius, Canvas, Screen);
				for (int corner = 0; corner < 8; ++corner)
				{
					Vector3 at = centre + new Vector3(
						(corner & 1) == 0 ? radius : -radius,
						(corner & 2) == 0 ? radius : -radius,
						(corner & 4) == 0 ? radius : -radius);
					Vector2 pixel = Pixel(at);
					AssertThat(pixel.X).IsBetween(part.Position.X, part.End.X);
					AssertThat(pixel.Y).IsBetween(part.Position.Y, part.End.Y);
				}
			}
		}
	}

	/// <summary>A model as large as the screen, or one reaching the camera, takes the whole view.</summary>
	[TestCase]
	public void TooLargeFallsBackToTheWholeView()
	{
		var whole = new Rect2I(Vector2I.Zero, Screen);
		AssertThat(Engine_UiFigureStage.CropFor(new Vector3(0f, 0f, -Plane), 12f, Canvas, Screen)).IsEqual(whole);
		AssertThat(Engine_UiFigureStage.CropFor(new Vector3(0f, 0f, -1f), 1f, Canvas, Screen)).IsEqual(whole);
		AssertThat(Engine_UiFigureStage.CropFor(new Vector3(0f, 0f, -Plane), 0f, Canvas, Screen)).IsEqual(whole);
	}

	/// <summary>Where a stage point falls on the whole view: 100 units a metre at the canvas plane.</summary>
	private static Vector2 Pixel(Vector3 at)
	{
		float units = Plane / -at.Z / Engine_UiFigureStage.MetresPerCanvasUnit;
		return new Vector2(Screen.X * 0.5f + at.X * units * 3f, Screen.Y * 0.5f - at.Y * units * 3f);
	}
}
