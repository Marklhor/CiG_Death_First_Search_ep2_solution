// https://www.codingame.com/ide/puzzle/death-first-search-episode-2

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>Entry point required by CodinGame: translates the console protocol into domain calls.</summary>
class Player
{
    static void Main()
    {
        Network network = ReadNetwork();
        var defender = new Defender(network);

        string line;
        while ((line = Console.ReadLine()) != null)
        {
            int agentNode = int.Parse(line);
            GatewayLink link = defender.ChooseLinkToSever(agentNode);
            network.Sever(link);
            Console.WriteLine(link);
        }
    }

    private static Network ReadNetwork()
    {
        int[] header = ReadIntegers();
        int nodeCount = header[0];
        int linkCount = header[1];
        int gatewayCount = header[2];

        var network = new Network(nodeCount);
        for (int i = 0; i < linkCount; i++)
        {
            int[] ends = ReadIntegers();
            network.Connect(ends[0], ends[1]);
        }
        for (int i = 0; i < gatewayCount; i++)
        {
            network.DeclareGateway(ReadIntegers()[0]);
        }
        return network;
    }

    private static int[] ReadIntegers() =>
        Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
}

/// <summary>A link between an ordinary node and a gateway.</summary>
readonly struct GatewayLink
{
    public GatewayLink(int node, int gateway)
    {
        Node = node;
        Gateway = gateway;
    }

    public int Node { get; }
    public int Gateway { get; }

    public override string ToString() => $"{Node} {Gateway}";
}

/// <summary>The nodes, the links still intact and the gateways to protect.</summary>
class Network
{
    private readonly HashSet<int>[] neighbors;
    private readonly HashSet<int> gateways = new HashSet<int>();

    public Network(int nodeCount)
    {
        neighbors = Enumerable.Range(0, nodeCount).Select(_ => new HashSet<int>()).ToArray();
    }

    public IEnumerable<int> OrdinaryNodes =>
        Enumerable.Range(0, neighbors.Length).Where(node => !gateways.Contains(node));

    public void Connect(int firstNode, int secondNode)
    {
        neighbors[firstNode].Add(secondNode);
        neighbors[secondNode].Add(firstNode);
    }

    public void DeclareGateway(int node) => gateways.Add(node);

    public void Sever(GatewayLink link)
    {
        neighbors[link.Node].Remove(link.Gateway);
        neighbors[link.Gateway].Remove(link.Node);
    }

    public IEnumerable<int> OrdinaryNeighborsOf(int node) =>
        neighbors[node].Where(neighbor => !gateways.Contains(neighbor));

    public IEnumerable<GatewayLink> GatewayLinksOf(int node) =>
        neighbors[node].Where(gateways.Contains).Select(gateway => new GatewayLink(node, gateway));

    public int CountGatewayLinksOf(int node) => neighbors[node].Count(gateways.Contains);

    public bool IsExposed(int node) => neighbors[node].Overlaps(gateways);
}

/// <summary>Decides which link to sever so that the agent never reaches a gateway.</summary>
class Defender
{
    private readonly Network network;

    public Defender(Network network)
    {
        this.network = network;
    }

    public GatewayLink ChooseLinkToSever(int agentNode)
    {
        int nodeToProtect = network.IsExposed(agentNode)
            ? agentNode
            : FindMostUrgentTrap(agentNode) ?? FindAnyExposedNode();

        return network.GatewayLinksOf(nodeToProtect).First();
    }

    /// <summary>
    /// A trap is a node linked to several gateways: once the agent stands on it,
    /// severing a single link is no longer enough.
    /// </summary>
    private int? FindMostUrgentTrap(int agentNode)
    {
        Dictionary<int, int> freeTurns = CountFreeTurnsToReachableNodes(agentNode);

        return freeTurns.Keys
            .Where(IsTrap)
            .OrderBy(trap => freeTurns[trap] - CountCutsToDisarm(trap))
            .Select(trap => (int?)trap)
            .FirstOrDefault();
    }

    private bool IsTrap(int node) => CountCutsToDisarm(node) > 0;

    private int CountCutsToDisarm(int node) => network.CountGatewayLinksOf(node) - 1;

    private int FindAnyExposedNode() => network.OrdinaryNodes.First(network.IsExposed);

    /// <summary>
    /// Counts, for each reachable node, the fewest turns the defender can spend freely before the
    /// agent gets there. A turn is free unless the agent stands next to a gateway, which forces the cut.
    /// This is a 0-1 breadth-first search: nodes reached at no cost are explored first.
    /// </summary>
    private Dictionary<int, int> CountFreeTurnsToReachableNodes(int agentNode)
    {
        var freeTurns = new Dictionary<int, int> { [agentNode] = 0 };
        var nodesToExplore = new LinkedList<int>();
        nodesToExplore.AddFirst(agentNode);

        while (nodesToExplore.Count > 0)
        {
            int node = nodesToExplore.First.Value;
            nodesToExplore.RemoveFirst();

            bool isForcedTurn = network.IsExposed(node);
            int freeTurnsAfterNode = freeTurns[node] + (isForcedTurn ? 0 : 1);

            foreach (int neighbor in network.OrdinaryNeighborsOf(node))
            {
                if (freeTurns.TryGetValue(neighbor, out int known) && known <= freeTurnsAfterNode)
                {
                    continue;
                }

                freeTurns[neighbor] = freeTurnsAfterNode;
                if (isForcedTurn)
                {
                    nodesToExplore.AddFirst(neighbor);
                }
                else
                {
                    nodesToExplore.AddLast(neighbor);
                }
            }
        }
        return freeTurns;
    }
}
