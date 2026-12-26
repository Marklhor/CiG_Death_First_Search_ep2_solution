// Trinity — Death First Search, Episode 2
// https://www.codingame.com/training/hard/death-first-search-episode-2
using System;
using System.Collections.Generic;

class Player
{
    static void Main()
    {
        Network network = ReadNetwork();
        var defender = new Defender(network);

        string line;
        while ((line = Console.ReadLine()) != null)
        {
            int target = defender.ChooseTarget(int.Parse(line));
            if (target < 0)
                break;

            int gateway = network.CutGateway(target);
            Console.WriteLine($"{target} {gateway}");
        }
    }

    static Network ReadNetwork()
    {
        string[] header = Console.ReadLine().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        int nodeCount = int.Parse(header[0]);
        int linkCount = int.Parse(header[1]);
        int gatewayCount = int.Parse(header[2]);

        // Gateway identities arrive after the links in the game protocol.
        var links = new (int A, int B)[linkCount];
        for (int i = 0; i < linkCount; i++)
        {
            string line = Console.ReadLine();
            int split = line.IndexOf(' ');
            links[i] = (int.Parse(line.AsSpan(0, split)), int.Parse(line.AsSpan(split + 1)));
        }

        var isGateway = new bool[nodeCount];
        for (int i = 0; i < gatewayCount; i++)
            isGateway[int.Parse(Console.ReadLine())] = true;

        return new Network(links, isGateway);
    }
}

sealed class Network
{
    readonly int[][] neighbors;
    readonly Queue<int>[] exits;

    public int NodeCount => neighbors.Length;
    public int MaxInitialExits { get; }

    public Network((int A, int B)[] links, bool[] isGateway)
    {
        var routes = new List<int>[isGateway.Length];
        exits = new Queue<int>[isGateway.Length];
        for (int i = 0; i < routes.Length; i++)
            routes[i] = new List<int>();

        foreach (var (a, b) in links)
        {
            if (!isGateway[a] && !isGateway[b])
            {
                routes[a].Add(b);
                routes[b].Add(a);
            }
            else if (isGateway[a] != isGateway[b])
            {
                int node = isGateway[a] ? b : a;
                int gateway = isGateway[a] ? a : b;
                exits[node] ??= new Queue<int>();
                exits[node].Enqueue(gateway);
                MaxInitialExits = Math.Max(MaxInitialExits, exits[node].Count);
            }
        }
        neighbors = Array.ConvertAll(routes, route => route.ToArray());
    }

    public ReadOnlySpan<int> Neighbors(int node) => neighbors[node];
    public int ExitCount(int node) => exits[node]?.Count ?? 0;
    public int CutGateway(int node) => exits[node].Dequeue();
}

sealed class Defender
{
    readonly Network network;
    readonly bool[] seen;
    Queue<int> current = new Queue<int>();
    Queue<int> next = new Queue<int>();

    public Defender(Network network)
    {
        this.network = network;
        seen = new bool[network.NodeCount];
    }

    public int ChooseTarget(int agent)
    {
        if (network.ExitCount(agent) > 0)
            return agent;

        ResetSearch(agent);
        int fallback = -1;
        int target = -1;
        int bestSlack = int.MaxValue;

        // The first turn is free. Each new layer grants one additional free cut.
        for (int freeTurns = 1; current.Count > 0; freeTurns++)
        {
            while (current.Count > 0)
            {
                int node = current.Dequeue();
                int exits = network.ExitCount(node);
                if (exits == 1 && fallback < 0)
                {
                    if (network.MaxInitialExits == 1)
                        return node;
                    fallback = node;
                }

                // At a fork, all but one exit must be cut before the agent arrives.
                int slack = Slack(freeTurns, exits);
                if (exits > 1 && slack < bestSlack)
                {
                    target = node;
                    bestSlack = slack;
                    if (exits == network.MaxInitialExits)
                        return node;
                }

                ExploreNeighbors(node);
            }

            // Stop when even the largest possible fork in the next layer cannot improve the score.
            if (bestSlack <= Slack(freeTurns + 1, network.MaxInitialExits))
                break;
            (current, next) = (next, current);
        }
        return target >= 0 ? target : fallback;
    }

    static int Slack(int freeTurns, int exits) => freeTurns - (exits - 1);

    void ResetSearch(int agent)
    {
        Array.Clear(seen, 0, seen.Length);
        current.Clear();
        next.Clear();
        seen[agent] = true;
        current.Enqueue(agent);
    }

    void ExploreNeighbors(int node)
    {
        foreach (int neighbor in network.Neighbors(node))
        {
            if (seen[neighbor])
                continue;

            // Entry cost depends only on the destination, so the first visit is optimal.
            seen[neighbor] = true;
            bool forcedCut = network.ExitCount(neighbor) > 0;
            (forcedCut ? current : next).Enqueue(neighbor);
        }
    }
}
