using System;
using System.Collections.Generic;

class Game
{
    private Story _story;
    private PlayerState _playerState;

    public Game(Story story)
    {
        _story = story;
        _playerState = new PlayerState();
    }

    public static void Main()
    {
        Story story = new Story();
        Game game = new Game(story);
        game.Run();
    }

    public void Run()
    {
        string currentSceneId = _story.GetStartingId();

        while (true)
        {
            Scene currentScene = _story.FindScene(currentSceneId);
            if (currentScene == null)
            {
                Ending ending = _story.FindEnding(currentSceneId);
                if (ending != null)
                {
                    ending.Display();
                }
                break;
            }

            currentScene.Display();
            Decision decision = currentScene.GetDecision();
            List<Choice> choices = decision.GetAvailableChoices(_playerState);

            for (int i = 0; i < choices.Count; i++)
            {
                Console.WriteLine($"{i}. {choices[i].GetText()}");
            }

            int choiceIndex = ReadChoice();
            if (choiceIndex >= 0 && choiceIndex < choices.Count)
            {
                Choice choice = choices[choiceIndex];
                choice.Apply(_playerState);
                currentSceneId = choice.GetDestinationId();
            }
            Console.WriteLine();
        }
    }

    private int ReadChoice()
    {
        Console.Write("Choose an option: ");
        string input = Console.ReadLine();
        if (int.TryParse(input, out int choice))
        {
            return choice;
        }
        return -1;
    }
}