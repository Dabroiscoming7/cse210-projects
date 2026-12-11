using System.Collections.Generic;

class Story
{
    private string _startingSceneId;
    private List<Scene> _scenes;
    private List<Ending> _endings;

    public Story()
    {
        _scenes = new List<Scene>();
        _endings = new List<Ending>();
        BuildStory();
    }

    private void BuildStory()
    {
        // ENDINGS
        AddEnding(new Ending("good_ending", "You found the treasure!"));
        AddEnding(new Ending("bad_ending", "Someone else beat you to the treasure."));

        // SCENE 1
        StandardDecision decision1 = new StandardDecision();
        decision1.AddChoice(new Choice("Start your journey", null, "journey_started", "scene_2"));
        decision1.AddChoice(new Choice("Prepare for the journey", null, "prepared", "scene_2"));
        AddScene(new Scene(
            "scene_1",
            "You are a pirate and have found a map leading to a big X on a far away island it must be treasure or something of value.",
            decision1));

        // SCENE 2
        StandardDecision decision2 = new StandardDecision();
        decision2.AddChoice(new Choice("Investigate the raft?", null, "delayed", "scene_3"));
        decision2.AddChoice(new Choice("Use a net to pull it in", "prepared", "not_delayed", "scene_4"));
        decision2.AddChoice(new Choice("Ignore it", null, "not_delayed", "scene_4"));
        AddScene(new Scene(
            "scene_2",
            "You are on your ship towards the next island but there is a raft with supplies on it?",
            decision2));

        // SCENE 3
        StandardDecision decision3 = new StandardDecision();
        decision3.AddChoice(new Choice("Leave", null, "delayed", "scene_4"));
        AddScene(new Scene(
            "scene_3",
            "There are supplies, but the raft is sinking and you need to leave immediately.",
            decision3));

        // SCENE 4
        ConditionalDecision decision4 = new ConditionalDecision();
        decision4.AddChoice(new Choice("Find the X spot.", "delayed", null, "bad_ending"));
        decision4.AddChoice(new Choice("Search the empty island", "not_delayed", null, "scene_5"));
        AddScene(new Scene(
            "scene_4",
            "You arrive at the island and it is empty.",
            decision4));

        // SCENE 5
        StandardDecision decision5 = new StandardDecision();
        decision5.AddChoice(new Choice("Dig up the treasure", null, null, "good_ending"));
        AddScene(new Scene(
            "scene_5",
            "After searching the island, you find a place to dig.",
            decision5));

        SetStartingSceneId("scene_1");
    }

    private void SetStartingSceneId(string sceneId)
    {
        _startingSceneId = sceneId;
    }

    private void AddScene(Scene scene)
    {
        _scenes.Add(scene);
    }

    private void AddEnding(Ending ending)
    {
        _endings.Add(ending);
    }

    public string GetStartingId()
    {
        return _startingSceneId;
    }

    public Scene FindScene(string id)
    {
        foreach (Scene scene in _scenes)
        {
            if (scene.GetId() == id)
            {
                return scene;
            }
        }
        return null;
    }

    public Ending FindEnding(string id)
    {
        foreach (Ending ending in _endings)
        {
            if (ending.GetId() == id)
            {
                return ending;
            }
        }
        return null;
    }
}