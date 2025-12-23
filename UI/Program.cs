using System;
using Avalonia;
using Sokoban.Architecture;

namespace Sokoban.UI;

class Program
{

	[STAThread]
	public static void Main(string[] args)
	{
		Game.Initialize();
		BuildAvaloniaApp()
			.StartWithClassicDesktopLifetime(args);
	}
	
	public static AppBuilder BuildAvaloniaApp()
		=> AppBuilder.Configure<App>()
			.UsePlatformDetect()
			.LogToTrace();
}