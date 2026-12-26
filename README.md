![codeingame](./img/codeingame.jpg)

My solution in C# for 
https://www.codingame.com/ide/puzzle/death-first-search-episode-2

* Use https://app.diagrams.net/ for visualisation the flow chart (death_first_search_episode_2.drawio)

## Versions

| File | Description |
|---|---|
| [Program_functional.cs](./Program_functional.cs) | First version, written with local functions, 100% on CodinGame |
| [Program_POO.cs](./Program_POO.cs) | Object-oriented version, 100% on CodinGame |
| [Claude.cs](./Claude.cs) | Clean code version written by Claude, 100% on CodinGame |

Each file is a complete solution: paste only one of them into the CodinGame editor.

### How Claude.cs chooses the link to sever

1. If the agent is next to a gateway, sever that link.
2. Otherwise, protect the node linked to several gateways that leaves the fewest free turns before the agent gets there.
3. If there is no such node, sever any remaining gateway link.

The flow chart below describes the first two versions.


![gif](img/death_first_search_episode_2.gif)

![logigramme](./img/logigramme.jpg)

*Marklhor*
