using System;
using System.IO;
using System.Text.Json;
using FrogBattleV4;

using var game = new FrorgBattle();
try
{
    Directory.SetCurrentDirectory("../../..");
    game.Run();
}
catch (JsonException e)
{
    Console.WriteLine($"Error while deserializing JSON: {e.Message}");
    Console.WriteLine(e);
}
catch (Exception e)
{
    Console.WriteLine(e);
}
// TODO: Everything lmao