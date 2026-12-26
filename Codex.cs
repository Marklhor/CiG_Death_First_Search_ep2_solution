// Codex — Death First Search, Episode 2
// https://www.codingame.com/training/hard/death-first-search-episode-2
using System;
using System.Collections.Generic;

class Player
{
    static void Main()
    {
        Node[] network = ReadNetwork();
        string line;
        while ((line = Console.ReadLine()) != null)
        {
            Node target = ChooseTarget(network[int.Parse(line)]);
            if (target == null)
                break; // No reachable gateway remains.

            int gateway = target.CutGateway();
            Console.WriteLine($"{target.Id} {gateway}");
        }
    }

    static Node ChooseTarget(Node agent)
    {
        if (agent.GatewayCount > 0)
            return agent;

        // Each intermediate node beside a gateway consumes our next move.
        // A fork at the end of such a path must be defused now.
        foreach (Node node in BreadthFirst(agent, exposedOnly: true))
            if (node.GatewayCount > 1)
                return node;

        // With time to spare, reduce the nearest fork before cutting single exits.
        Node nearestExit = null;
        foreach (Node node in BreadthFirst(agent, exposedOnly: false))
        {
            if (node.GatewayCount > 1)
                return node;
            if (node.GatewayCount == 1 && nearestExit == null)
                nearestExit = node;
        }
        return nearestExit;
    }

    static IEnumerable<Node> BreadthFirst(Node start, bool exposedOnly)
    {
        var visited = new HashSet<Node> { start };
        var pending = new Queue<Node>();
        pending.Enqueue(start);

        while (pending.Count > 0)
        {
            Node current = pending.Dequeue();
            yield return current;

            foreach (Node neighbor in current.Neighbors)
            {
                if (exposedOnly && neighbor.GatewayCount == 0)
                    continue;
                if (visited.Add(neighbor))
                    pending.Enqueue(neighbor);
            }
        }
    }

    static Node[] ReadNetwork()
    {
        int[] header = ReadNumbers();
        int nodeCount = header[0], linkCount = header[1], gatewayCount = header[2];

        // The input identifies gateways only after all links have been read.
        var links = new int[linkCount][];
        for (int i = 0; i < links.Length; i++)
            links[i] = ReadNumbers();

        var nodes = new Node[nodeCount];
        for (int i = 0; i < gatewayCount; i++)
        {
            int id = int.Parse(Console.ReadLine());
            nodes[id] = new Node(id, isGateway: true);
        }
        for (int id = 0; id < nodeCount; id++)
            nodes[id] ??= new Node(id);

        foreach (int[] link in links)
        {
            Node a = nodes[link[0]], b = nodes[link[1]];
            a.Connect(b);
            b.Connect(a);
        }
        return nodes;
    }

    static int[] ReadNumbers()
    {
        return Array.ConvertAll(Console.ReadLine().Split(
            new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries), int.Parse);
    }

    sealed class Node
    {
        readonly Queue<int> gateways = new Queue<int>();
        readonly List<Node> neighbors = new List<Node>();
        readonly bool isGateway;

        public int Id { get; }
        public IEnumerable<Node> Neighbors => neighbors;
        public int GatewayCount => gateways.Count;

        public Node(int id, bool isGateway = false)
        {
            Id = id;
            this.isGateway = isGateway;
        }

        public void Connect(Node other)
        {
            if (isGateway)
                return;
            if (other.isGateway)
                gateways.Enqueue(other.Id);
            else
                neighbors.Add(other);
        }

        public int CutGateway() => gateways.Dequeue();
    }
}
