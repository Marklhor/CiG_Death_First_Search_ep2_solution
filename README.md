![CodinGame](./img/codeingame.jpg)

# Death First Search — Episode 2

Five standalone C# solutions to the same [CodinGame puzzle](https://www.codingame.com/ide/puzzle/death-first-search-episode-2). Each turn, cut one link to stop the agent from reaching a gateway.

**Try it yourself.** Open a source file, click **Raw**, copy the entire file and paste it into the CodinGame C# editor. Use one file at a time. Codex and Trinity live on separate branches.

## Versions

| File | Approach | CodinGame |
|---|---|---|
| [Program_functional.cs](./Program_functional.cs) | Marklhor’s first version, written with local functions | 100% |
| [Program_POO.cs](./Program_POO.cs) | Marklhor’s object-oriented version with Dijkstra and path reconstruction | 100% |
| [Claude.cs](./Claude.cs) | Claude’s Clean Code version with 0–1 breadth-first search | 100% |
| [Codex.cs](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/blob/5392c64a1b40af3e5adac805b8c0eb8a31cf9100/Codex.cs) | Codex’s breadth-first search with early exits | 100% |
| [Trinity.cs](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/blob/50d5d9da53a5364a6895e3a9894d3a2edb567991/Trinity.cs) | Combines Marklhor’s fork detection, Claude’s free-turn model and Codex’s early exits | 100% |

Scores are reported by the repository owner. Local tests and CodinGame validation are tracked separately.

![Death First Search Episode 2 in action](./img/death_first_search_episode_2.gif)

## How the strategies differ

A **fork** is a node connected to several gateways. If the agent reaches a fork with two exits still open, one cut cannot close both. The challenge is to decide which fork needs attention first.

### How Claude.cs chooses the link to sever

1. If the agent is next to a gateway, sever that link.
2. Otherwise, rank reachable forks by the number of free turns left after accounting for the cuts needed to disarm each fork.
3. If there are no reachable forks, sever any remaining gateway link.

A move is forced when the agent stands next to a gateway. On other turns the defender can prepare for a future threat. Claude uses a 0–1 breadth-first search to count these free turns.

### Why Trinity counts free turns

Suppose two forks are each two free turns away. The first has two exits and needs one early cut. The second has three exits and needs two early cuts. Trinity prioritizes the second because it has no spare turn.

```text
slack = free turns before arrival − (remaining exits − 1)
```

Trinity handles immediate danger first. It then searches reachable forks in layers of free turns, keeping the lowest slack. It stops when a later layer cannot improve the result. With no reachable fork, it cuts a reachable single exit. Two reusable queues and a visited array keep the search linear in nodes and links per turn.

## Clean Code review

| Version | Lines¹ | Design strength | Trade-off |
|---|---:|---|---|
| POO | 382 | Explicit distances and paths make the original reasoning visible. | The 150-line entry point includes nested decision logic. Rebuilding matrices and paths costs time. |
| Codex | 129 | Short methods and simple breadth-first searches make the strategy easy to follow. | It may search twice and does not rank forks by spare turns. |
| Claude | 182 | Separate network, defender and link types express the game rules clearly. | LINQ and per-turn collections increase allocations. |
| Trinity | 170 | Separate input, network and strategy classes reuse search state across turns. | The stopping condition and queue reuse require more care when changing the strategy. |

¹ Physical source lines including comments and blank lines. Line count alone does not measure readability.

## Local benchmark

For a 100-node, eight-turn replay, Trinity took **14.94 µs** including setup, compared with **66.85 µs** for Codex, **308.09 µs** for Claude and **695.58 µs** for POO. Trinity also retained the least managed memory after loading each tested network. The original functional version was outside the comparison.

### Decision time in microseconds per turn

| Scenario | POO | Codex | Claude | Trinity |
|---|---:|---:|---:|---:|
| 24 nodes | 8.135 | 1.314 | 9.019 | 0.197 |
| 100 nodes | 90.244 | 3.150 | 44.652 | 0.368 |
| 100 · immediate danger | 85.608 | 0.097 | 0.315 | 0.088 |
| 100 · dense | 146.068 | 4.360 | 129.223 | 1.144 |
| 300 nodes | 660.967 | 2.398 | 216.696 | 0.732 |
| 100 · eight turns | 85.504 | 5.587 | 33.950 | 0.697 |
| 101 · no forks | 85.739 | 13.820 | 59.044 | 0.262 |

The immediate-danger timings for Codex and Trinity are close enough that their order should be treated as a tie. More nodes do not always mean longer searches. Early exits depend on where the forks are.

<details>
<summary>Full replay times and memory measurements</summary>

### Total time in microseconds, including network setup

Each replay lasts one turn except the eight-turn scenario.

| Scenario | POO | Codex | Claude | Trinity |
|---|---:|---:|---:|---:|
| 24 nodes | 11.37 | 6.99 | 17.65 | 2.72 |
| 100 nodes | 102.43 | 22.76 | 75.88 | 9.01 |
| 100 · immediate danger | 99.25 | 20.22 | 31.39 | 9.10 |
| 100 · dense | 225.19 | 136.84 | 336.47 | 49.66 |
| 300 nodes | 725.45 | 116.40 | 323.18 | 29.33 |
| 100 · eight turns | 695.58 | 66.85 | 308.09 | 14.94 |
| 101 · no forks | 99.02 | 33.76 | 89.12 | 8.64 |

### Managed memory retained after loading the network in KiB

| Scenario | POO | Codex | Claude | Trinity |
|---|---:|---:|---:|---:|
| 24 nodes | 2.41 | 4.38 | 5.32 | 2.00 |
| 100 nodes | 39.51 | 18.07 | 21.47 | 7.28 |
| 100 · immediate danger | 39.51 | 18.07 | 21.46 | 7.28 |
| 100 · dense | 39.52 | 42.05 | 66.14 | 15.97 |
| 300 nodes | 352.80 | 54.60 | 65.59 | 21.84 |
| 100 · eight turns | 39.51 | 18.07 | 21.47 | 7.28 |
| 101 · no forks | 40.31 | 17.93 | 21.23 | 6.59 |

### Managed allocations per turn in bytes

| Scenario | POO | Codex | Claude | Trinity |
|---|---:|---:|---:|---:|
| 24 nodes | 5261 | 1391 | 10004 | 152 |
| 100 nodes | 50791 | 2983 | 35896 | 371 |
| 100 · immediate danger | 50129 | 32 | 392 | 32 |
| 100 · dense | 49841 | 2146 | 41316 | 923 |
| 300 nodes | 392134 | 2194 | 113562 | 697 |
| 100 · eight turns | 50494 | 4524 | 28640 | 148 |
| 101 · no forks | 50867 | 8465 | 38576 | 269 |

Retained memory estimates use 240 loaded instances and the median of three runs after garbage collection. Allocation figures measure managed bytes allocated on the executing thread during a turn. Neither measure represents peak process memory.

</details>

### Test conditions and limits

- Intel Core i7-12700H, .NET 11, optimized in-memory compilation, tiered compilation disabled.
- Seven scenarios with 12 deterministic inputs each, seeds 4701–4712. All four programs received the same starting graphs and agent positions. Different cuts can produce different network states on later turns.
- The harness redirected console I/O in memory and allowed the POO loop to finish at end of input. Decision logic was unchanged. Each figure is the median of 15 batch averages after warm-up, with rotating execution order.
- All four programs produced 168 legal cuts each in the validation pass. Trinity also passed 12,000 decision checks on 1,000 additional generated networks against an independent free-turn calculation. These tests do not establish a win rate.
- Measured revisions were [POO and Claude](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/tree/c632827fb0f50331848c811e55656da3b43e2596), [Codex](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/commit/5392c64a1b40af3e5adac805b8c0eb8a31cf9100) and [Trinity](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/commit/50d5d9da53a5364a6895e3a9894d3a2edb567991). The benchmark harness ran in memory and is not included in the repository.

## Original flow chart

The diagram covers the first two versions, `Program_functional.cs` and `Program_POO.cs`. Download [death_first_search_episode_2.drawio](./death_first_search_episode_2.drawio) and open it in [diagrams.net](https://app.diagrams.net/) to explore or edit it.

![Flow chart for Marklhor’s original solutions](./img/logigramme.jpg)

[Mozilla Public License 2.0](./LICENSE.txt)

*Marklhor*
