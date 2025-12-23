using Godot;
using System;

namespace Game.Core
{
		public partial class Global : Node
	{
		public static Global Instance {get; private set;}
		
		[ExportCategory("Gameplay")]
		[Export] public int GRID_SIZE = 16;

		public override void _Ready()
		{
			Instance = this;
			
			Logger.Info("Loading Globals...");
		}
	}
}

