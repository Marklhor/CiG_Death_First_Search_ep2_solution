![CodinGame](./img/codeingame.jpg)

# Death First Search — Episode 2

Five standalone C# solutions to the same [CodinGame puzzle](https://www.codingame.com/ide/puzzle/death-first-search-episode-2). Each turn, cut one link to stop the agent from reaching a gateway.

**Try it yourself.** Open a source file, click **Raw**, copy the entire file and paste it into the CodinGame C# editor. Use one file at a time.

## Versions

| File | Approach | CodinGame |
|---|---|---|
| [Program_functional.cs](./Program_functional.cs) | Marklhor’s first version, written with local functions | 100% |
| [Program_POO.cs](./Program_POO.cs) | Marklhor’s object-oriented version with Dijkstra and path reconstruction | 100% |
| [Claude.cs](./Claude.cs) | Claude’s Clean Code version with 0–1 breadth-first search | 100% |
| [Codex.cs](./Codex.cs) | Codex’s breadth-first search with early exits | 100% |
| [Trinity.cs](./Trinity.cs) | Combines Marklhor’s fork detection, Claude’s free-turn model and Codex’s early exits | 100% |

Scores are reported by the repository owner. Local tests and CodinGame validation are tracked separately.

![Death First Search Episode 2 in action](./img/death_first_search_episode_2.gif)

## How the strategies differ

A **fork** is a node connected to several gateways. If the agent reaches a fork with two exits still open, one cut cannot close both. The challenge is to decide which fork needs attention first.

### From local functions to objects

Both Marklhor versions store links in an adjacency matrix, compute shortest paths with Dijkstra and reconstruct routes to gateways and forks. In `Program_functional.cs`, local functions share the state of the current search. In `Program_POO.cs`, a `Dijkstra` object holds the distances, predecessors and paths. Both versions use this information to choose a cut.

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
| Codex | 129 | Short methods and simple breadth-first searches make the strategy easy to follow. | It may search twice and does not rank forks by spare turns. |
| Claude | 182 | Separate network, defender and link types express the game rules clearly. | LINQ and per-turn collections increase allocations. |
| Trinity | 170 | Separate input, network and strategy classes reuse search state across turns. | The stopping condition and queue reuse require more care when changing the strategy. |

¹ Physical source lines include comments and blank lines. Method spans include nested functions. The POO version moves path construction out of `Main`, reducing its span from 254 to 150 lines. Both versions still mix two counts in the tie-breaker for equally distant forks. They compare the number of exits at a fork with a stored count of exposed nodes along a path. A focused test where those counts differ would help clarify the intended rule.

## Local benchmark

**Functional and POO chose the same link on all 168 checked turns**, ignoring endpoint order. On the 100-node, eight-turn replay, Functional took **1,201.93 µs** including setup versus **1,391.18 µs** for POO, a 13.6% reduction. Both retained about **39.51 KiB** after loading. Functional allocated 64 fewer bytes per turn in this replay. The timing gap includes the internal stopwatch in POO, so it cannot be attributed to the programming style alone.

Trinity was fastest in the eight-turn replay at **27.85 µs**, followed by Codex at **120.57 µs** and Claude at **530.97 µs**. All five solutions were measured together. The [earlier four-way results](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/blob/6f6c6733131b45d5b690fa8c5749a10eaa2e6683/README.md#local-benchmark) are available for reference.

### Decision time in microseconds per turn

| Scenario | Functional | POO | Codex | Claude | Trinity |
|---|---:|---:|---:|---:|---:|
| 24 nodes | 11.839 | 14.079 | 2.628 | 13.824 | 0.307 |
| 100 nodes | 138.492 | 159.535 | 5.897 | 70.851 | 0.709 |
| 100 · immediate danger | 133.419 | 159.429 | 0.234 | 0.845 | 0.202 |
| 100 · dense | 207.978 | 236.950 | 8.571 | 210.925 | 2.029 |
| 300 nodes | 935.000 | 1113.317 | 5.171 | 368.871 | 1.681 |
| 100 · eight turns | 143.465 | 169.883 | 9.531 | 57.923 | 1.401 |
| 101 · no forks | 132.826 | 155.779 | 24.298 | 93.525 | 0.510 |

The immediate-danger timings for Codex and Trinity are close enough that their order should be treated as a tie. More nodes do not always mean longer searches. Early exits depend on where the forks are.

<details>
<summary>Full replay times and memory measurements</summary>

### Total time in microseconds, including network setup

Each replay lasts one turn except the eight-turn scenario.

| Scenario | Functional | POO | Codex | Claude | Trinity |
|---|---:|---:|---:|---:|---:|
| 24 nodes | 18.04 | 19.20 | 12.60 | 26.64 | 4.28 |
| 100 nodes | 167.28 | 185.95 | 42.97 | 128.59 | 16.44 |
| 100 · immediate danger | 164.08 | 184.66 | 37.96 | 58.57 | 16.48 |
| 100 · dense | 348.20 | 400.28 | 256.38 | 587.12 | 80.16 |
| 300 nodes | 1087.93 | 1222.92 | 179.85 | 563.49 | 53.79 |
| 100 · eight turns | 1201.93 | 1391.18 | 120.57 | 530.97 | 27.85 |
| 101 · no forks | 154.45 | 184.17 | 59.96 | 151.90 | 16.10 |

### Managed memory retained after loading the network in KiB

| Scenario | Functional | POO | Codex | Claude | Trinity |
|---|---:|---:|---:|---:|---:|
| 24 nodes | 2.41 | 2.41 | 4.38 | 5.32 | 1.99 |
| 100 nodes | 39.51 | 39.51 | 18.07 | 21.47 | 7.28 |
| 100 · immediate danger | 39.51 | 39.51 | 18.07 | 21.46 | 7.28 |
| 100 · dense | 39.52 | 39.52 | 42.05 | 66.14 | 15.97 |
| 300 nodes | 352.79 | 352.79 | 54.60 | 65.59 | 21.84 |
| 100 · eight turns | 39.51 | 39.51 | 18.07 | 21.47 | 7.28 |
| 101 · no forks | 40.31 | 40.31 | 17.93 | 21.23 | 6.59 |

### Managed allocations per turn in bytes

| Scenario | Functional | POO | Codex | Claude | Trinity |
|---|---:|---:|---:|---:|---:|
| 24 nodes | 5197 | 5261 | 1391 | 10004 | 152 |
| 100 nodes | 50727 | 50791 | 2983 | 35896 | 371 |
| 100 · immediate danger | 50065 | 50129 | 32 | 392 | 32 |
| 100 · dense | 49777 | 49841 | 2146 | 41316 | 923 |
| 300 nodes | 392070 | 392258 | 2194 | 113562 | 697 |
| 100 · eight turns | 50430 | 50494 | 4524 | 28640 | 148 |
| 101 · no forks | 50803 | 50867 | 8465 | 38576 | 269 |

Retained memory estimates use 240 loaded instances and the median of three runs after garbage collection. Allocation figures measure managed bytes allocated on the executing thread during a turn. Neither measure represents peak process memory.

</details>

### Test conditions and limits

- Intel Core i7-12700H, .NET 11, optimized in-memory compilation, tiered compilation disabled.
- Seven scenarios with 12 deterministic inputs each, seeds 4701–4712. All five programs received the same starting graphs and agent positions. Different cuts can produce different network states on later turns.
- The harness redirected console I/O in memory and allowed the Functional and POO loops to finish at end of input. Decision logic was unchanged. For timing and allocation measurements, each of three runs used 15 warmed-up batches per scenario and version, rotating the order of the five programs. Tables show the median of the three run medians. On the 24-node case, Functional and POO traded places in one run.
- Each validation pass checked 168 cuts per program (840 total). Every cut removed a live gateway link and no immediate threat was missed. Trinity also passed 12,000 decision checks on 1,000 additional generated networks against an independent free-turn calculation. These tests do not establish a win rate.
- All five files were tested at [6f6c673](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/tree/6f6c6733131b45d5b690fa8c5749a10eaa2e6683). The original source revisions were [Functional, POO and Claude](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/tree/c632827fb0f50331848c811e55656da3b43e2596), [Codex](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/commit/5392c64a1b40af3e5adac805b8c0eb8a31cf9100) and [Trinity](https://github.com/Marklhor/CiG_Death_First_Search_ep2_solution/commit/50d5d9da53a5364a6895e3a9894d3a2edb567991). The benchmark harness ran in memory and is not included in the repository.

## Original flow chart

The diagram covers the first two versions, `Program_functional.cs` and `Program_POO.cs`. Download [death_first_search_episode_2.drawio](./death_first_search_episode_2.drawio) and open it in [diagrams.net](https://app.diagrams.net/) to explore or edit it.

![Flow chart for Marklhor’s original solutions](./img/logigramme.jpg)

[Mozilla Public License 2.0](./LICENSE.txt)

*Marklhor*
