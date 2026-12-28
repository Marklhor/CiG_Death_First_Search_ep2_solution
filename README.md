![CodinGame](./img/codeingame.jpg)

# Death First Search — Episode 2

Six standalone C# solutions to the same [CodinGame puzzle](https://www.codingame.com/ide/puzzle/death-first-search-episode-2). Each turn, cut one link to stop the agent from reaching a gateway.

**Try it yourself.** Open a source file, click **Raw**, copy the entire file and paste it into the CodinGame C# editor. Use one file at a time.

## Versions

| File | Approach | CodinGame |
|---|---|---|
| [Program_functional.cs](./Program_functional.cs) | Marklhor’s first version, written with local functions | 100% |
| [Program_POO.cs](./Program_POO.cs) | Marklhor’s object-oriented version with Dijkstra and path reconstruction | 100% |
| [Program_POO_Optimized.cs](./Program_POO_Optimized.cs) | Marklhor’s Dijkstra strategy with local array references, fewer allocations and iterative path reconstruction | 100% |
| [Claude.cs](./Claude.cs) | Claude’s Clean Code version with 0–1 breadth-first search | 100% |
| [Codex.cs](./Codex.cs) | Codex’s breadth-first search with early exits | 100% |
| [Trinity.cs](./Trinity.cs) | Combines Marklhor’s fork detection, Claude’s free-turn model and Codex’s early exits | 100% |

Scores are reported by the repository owner. Local tests and CodinGame validation are tracked separately.

![Death First Search Episode 2 in action](./img/death_first_search_episode_2.gif)

## How the strategies differ

A **fork** is a node connected to several gateways. If the agent reaches a fork with two exits still open, one cut cannot close both. The challenge is to decide which fork needs attention first.

### From local functions to objects

All three Marklhor versions store links in an adjacency matrix, compute shortest paths with Dijkstra and reconstruct routes to gateways and forks. In `Program_functional.cs`, local functions share the state of the current search. In `Program_POO.cs`, a `Dijkstra` object holds the distances, predecessors and paths. The optimized version keeps the same class and cut selection rules.

### What changes in the optimized POO version

- **OPT01–03** remove the internal stopwatch and keep local references to the existing matrix and arrays. No arrays are copied.
- **OPT04** uses the zeroes in a new matrix to mark unused off-diagonal entries during the search. Every link costs one, so a recorded distance to another node is positive. The final matrix state is preserved.
- **OPT05** creates path lists only for gateways and forks.
- **OPT06** follows the predecessor chain directly. For a path of length L in a network of V nodes, reconstruction falls from O(V × L) to O(L). The adjacency matrix still takes O(V²) space.

### How Codex identifies an urgent fork

Codex uses a different shortcut. It first looks for a fork along paths where every intermediate node forces a cut. If none is found, it searches the reachable network for a fork, falling back to the nearest single exit.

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
| Functional | 276 | Local functions keep the steps of the original algorithm together and limit their scope. | The 254-line `Main` contains seven local functions. Shared arrays and captured variables make it hard to test the search and the cut selection independently. |
| POO | 382 | Explicit distances and paths make the original reasoning visible. | The 150-line entry point includes nested decision logic. Rebuilding matrices and paths costs time. |
| POO Optimized | 384 | Following predecessors in a loop makes path reconstruction explicit and removes recursion. | The matrix still gets rebuilt every turn. The zero marker assumes positive link costs. |
| Codex | 129 | Short methods and simple breadth-first searches make the strategy easy to follow. | It may search twice and does not rank forks by spare turns. |
| Claude | 182 | Separate network, defender and link types express the game rules clearly. | LINQ and per-turn collections increase allocations. |
| Trinity | 170 | Separate input, network and strategy classes reuse search state across turns. | The stopping condition and queue reuse require more care when changing the strategy. |

¹ Physical source lines include comments and blank lines. Method spans include nested functions. The POO version moves path construction out of `Main`, reducing its span from 254 to 150 lines. All three Marklhor versions still mix two counts in the tie-breaker for equally distant forks. They compare the number of exits at a fork with a stored count of exposed nodes along a path. A focused test where those counts differ would help clarify the intended rule.

## Local benchmark

**Functional, POO and POO Optimized chose the same link on all 168 checked turns**, ignoring endpoint order. On the 100-node, eight-turn replay, POO Optimized took **1,810.05 µs** including setup, down from **2,547.55 µs** for POO and **2,210.81 µs** for Functional. That reduced total time by **28.9%** versus POO and **18.1%** versus Functional. All three retained about **39.51 KiB** after loading. POO Optimized allocated **11.5% fewer bytes per turn** than POO.

Trinity was fastest on the same replay at **55.45 µs**, followed by Codex at **232.12 µs** and Claude at **1,023.99 µs**. Absolute timings varied across runs. For example, POO Optimized ranged from 1.12 to 2.08 ms on the eight-turn replay. Compare versions within this campaign.

Previous comparisons are preserved in the [five-way results](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/blob/408f08fa7b97c1cd4a12ba1b9f4d7df457b4e718/README.md#local-benchmark) and [four-way results](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/blob/6f6c6733131b45d5b690fa8c5749a10eaa2e6683/README.md#local-benchmark).

### Decision time in microseconds per turn

| Scenario | Functional | POO | POO Optimized | Codex | Claude | Trinity |
|---|---:|---:|---:|---:|---:|---:|
| 24 nodes | 27.854 | 32.446 | 22.447 | 5.452 | 28.588 | 0.700 |
| 100 nodes | 250.989 | 303.928 | 203.405 | 12.001 | 131.825 | 1.693 |
| 100 · immediate danger | 286.327 | 325.779 | 222.622 | 0.780 | 2.660 | 0.535 |
| 100 · dense | 443.538 | 493.946 | 362.525 | 22.310 | 474.875 | 6.055 |
| 300 nodes | 2051.871 | 2459.100 | 1722.546 | 12.008 | 728.825 | 4.781 |
| 100 · eight turns | 269.737 | 311.901 | 216.701 | 19.785 | 113.529 | 2.803 |
| 101 · no forks | 200.150 | 233.139 | 166.228 | 39.466 | 163.332 | 0.839 |

Codex and Trinity both handled immediate danger in under a microsecond in the median results. Interpret differences at this scale cautiously. More nodes do not always mean longer searches. Early exits depend on where the forks are.

<details>
<summary>Full replay times and memory measurements</summary>

### Total time in microseconds, including network setup

Each replay lasts one turn except the eight-turn scenario.

| Scenario | Functional | POO | POO Optimized | Codex | Claude | Trinity |
|---|---:|---:|---:|---:|---:|---:|
| 24 nodes | 38.62 | 44.60 | 34.32 | 25.30 | 58.76 | 8.71 |
| 100 nodes | 293.99 | 348.86 | 248.22 | 80.44 | 237.88 | 31.84 |
| 100 · immediate danger | 349.91 | 387.19 | 287.20 | 79.41 | 130.51 | 35.65 |
| 100 · dense | 739.45 | 815.06 | 644.39 | 541.87 | 1337.60 | 204.18 |
| 300 nodes | 2346.16 | 2679.87 | 1990.22 | 260.36 | 1110.76 | 106.62 |
| 100 · eight turns | 2210.81 | 2547.55 | 1810.05 | 232.12 | 1023.99 | 55.45 |
| 101 · no forks | 240.19 | 266.37 | 197.54 | 88.29 | 260.11 | 22.35 |

### Managed memory retained after loading the network in KiB

| Scenario | Functional | POO | POO Optimized | Codex | Claude | Trinity |
|---|---:|---:|---:|---:|---:|---:|
| 24 nodes | 2.41 | 2.41 | 2.41 | 4.38 | 5.32 | 1.99 |
| 100 nodes | 39.51 | 39.51 | 39.51 | 18.07 | 21.47 | 7.28 |
| 100 · immediate danger | 39.51 | 39.51 | 39.51 | 18.07 | 21.46 | 7.28 |
| 100 · dense | 39.52 | 39.52 | 39.52 | 42.05 | 66.14 | 15.97 |
| 300 nodes | 352.79 | 352.79 | 352.79 | 54.60 | 65.59 | 21.84 |
| 100 · eight turns | 39.51 | 39.51 | 39.51 | 18.07 | 21.47 | 7.28 |
| 101 · no forks | 40.31 | 40.31 | 40.31 | 17.93 | 21.23 | 6.59 |

### Managed allocations per turn in bytes

| Scenario | Functional | POO | POO Optimized | Codex | Claude | Trinity |
|---|---:|---:|---:|---:|---:|---:|
| 24 nodes | 5197 | 5261 | 3885 | 1391 | 10004 | 152 |
| 100 nodes | 50727 | 50791 | 45033 | 2983 | 35896 | 371 |
| 100 · immediate danger | 50065 | 50129 | 44371 | 32 | 392 | 32 |
| 100 · dense | 49777 | 49841 | 44083 | 2146 | 41316 | 923 |
| 300 nodes | 392135 | 392265 | 375113 | 2194 | 113562 | 697 |
| 100 · eight turns | 50430 | 50494 | 44703 | 4524 | 28640 | 148 |
| 101 · no forks | 50803 | 50867 | 44875 | 8465 | 38576 | 269 |

Retained memory estimates use 240 loaded instances and the median of three runs after garbage collection. Allocation figures measure managed bytes allocated on the executing thread during a turn. Neither measure represents peak process memory.

</details>

### Test conditions and limits

- Intel Core i7-12700H, .NET 11, optimized in-memory compilation, tiered compilation disabled.
- Seven scenarios with 12 deterministic inputs each, seeds 4701–4712. All six programs received the same starting graphs and agent positions. Different cuts can produce different network states on later turns.
- The harness redirected console I/O in memory and allowed the Functional and POO loops to finish at end of input. Decision logic was unchanged. For timing and allocation measurements, each of three runs used 18 warmed-up batches per scenario and version, rotating the order of the six programs. Tables show the median of the three run medians.
- Each validation pass checked 168 cuts per program (1,008 total). Every cut removed a live gateway link and no immediate threat was missed. A separate comparison of POO and POO Optimized verified distances, predecessors, node degrees, paths and final matrix contents on those 168 turns and 8,000 more turns across 1,000 generated networks. Trinity also passed 12,000 decision checks on 1,000 additional generated networks against an independent free-turn calculation. These tests do not establish a win rate.
- All six files were tested at [9989099](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/tree/9989099422b5742b03fee5e5c8b4355b32de318a). The [previous five source files](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/tree/6f6c6733131b45d5b690fa8c5749a10eaa2e6683) were unchanged. The original source revisions were [Functional, POO and Claude](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/tree/c632827fb0f50331848c811e55656da3b43e2596), [Codex](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/commit/5392c64a1b40af3e5adac805b8c0eb8a31cf9100) and [Trinity](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/commit/50d5d9da53a5364a6895e3a9894d3a2edb567991). The benchmark harness ran in memory and is not included in the repository.

## Original flow chart

The diagram covers the two original versions, `Program_functional.cs` and `Program_POO.cs`. Download [death_first_search_episode_2.drawio](./death_first_search_episode_2.drawio) and open it in [diagrams.net](https://app.diagrams.net/) to explore or edit it.

![Flow chart for Marklhor’s original solutions](./img/logigramme.jpg)

[Mozilla Public License 2.0](./LICENSE.txt)

*Marklhor*
