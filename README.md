\# 🧟‍♂️ Invasão Zumbi na Chapada Diamantina



Jogo 2D isométrico de ação e sobrevivência, ambientado em uma vila rural da Chapada Diamantina, e desenvolvido na \*\*Unity (URP 2D)\*\* como projeto avaliativo da disciplina de Programação de Jogos do Curso de Jogos Digitais da UNEB ministrada pelo Prof. Murilo Boratto.



🔗 \*\*Jogue online no Unity Play:\*\* https://play.unity.com/en/games/e521b447-aa98-4777-a82d-947d983c501f/invasao-zumbi-na-chapada-karen

YOUTUBE: https://www.youtube.com/watch?v=lCncZ7g-bg8

👤 \*\*Desenvolvido por:\*\* Karen Valadares Trippo



\---



\## 🎯 Objetivo do Jogo

Atravessar a vila rural infestada, gerenciar munição e saúde ao coletar suprimentos pelo caminho, eliminar a \*\*Horda Final\*\* de Zumbis que cerca a zona de extração e embarcar no \*\*Helicóptero de Evacuação\*\* para escapar com a maior pontuação possível.



\---



\## 🎮 Controles e Mecânicas

\* \*\*Movimentação (8 direções isométricas):\*\* `W, A, S, D` ou `Setas Direcionais`

\* \*\*Disparar Rifle:\*\* `Barra de Espaço` ou `Clique Esquerdo do Mouse`

\* \*\*Personagens Jogáveis:\*\* Escolha na tela inicial entre \*\*Capitã Silva\*\* e \*\*Capitão Silva\*\*, ambos com animações completas em 8 direções (`Idle` e `Run` via `Blend Tree 2D`).



\---



\## 🧟 Tipos de Inimigos e Pontuação



| Inimigo | Comportamento | Resistência | Pontuação |

| :--- | :--- | :---: | :---: |

| \*\*Andarilho (`Zombie1`)\*\* | Movimentação lenta em patrulha e perseguição próxima | 50 HP (2 tiros) | \*\*100 pts\*\* |

| \*\*Turista Infectado (`Zombie2`)\*\* | Alta velocidade de perseguição e ataque ágil | 50 HP (2 tiros) | \*\*150 pts\*\* |

| \*\*Trabalhador Rural (`Zombie3`)\*\* | Alta resistência e dano elevado no contato | 125 HP (5 tiros) | \*\*300 pts\*\* |



\* \*\*Horda Final:\*\* Grupo de 6 infectados posicionados ao redor do helicóptero, os quais bloqueiam a extração até serem completamente eliminados.



\---



\## 🎒 Itens Coletáveis Implementados

Para equilibrar a progressão e recompensar a exploração do cenário, foram criados e distribuídos pelo mapa:

\* \*\*Caixa de Munição (`+20 balas`):\*\* Restaura a capacidade de munição do rifle (até o limite de 60 balas).

\* \*\*Kit Médico (`+30 HP`):\*\* Recupera pontos de vida do personagem (até o máximo de 100 HP).



\---



\## 🛠️ Estrutura Técnica do Projeto

\* \*\*Cenas (`Assets/Scenes`):\*\*

&#x20; 1. `MenuInicial`: Apresentação do jogo, regras, controles e seleção de personagem (`PlayerPrefs`).

&#x20; 2. `MainScene`: Fase principal com cenário isométrico, HUD dinâmica em tempo real (`TextMeshPro`), sistema de combate, coletáveis e horda final.

&#x20; 3. `TelaFinal`: Exibição dinâmica de \*\*Vitória\*\* ou \*\*Derrota\*\*, da pontuação final alcançada e opção de retorno ao menu.

\* \*\*Scripts Principais (`Assets/Scripts`):\*\*

&#x20; \* `PlayerController.cs`: Movimentação física (`Rigidbody2D`), controle do `Blend Tree 2D` em 8 direções, disparos com rotação direcional e gerenciamento de vida/munição.

&#x20; \* `ZumbiController.cs`: Detecção de proximidade, perseguição ao jogador, dano contínuo por contato e contabilização da horda final.

&#x20; \* `Projetil.cs`: Detecção de colisão com inimigos, aplicação de dano e instanciação de partículas de impacto.

&#x20; \* `ItemColetavel.cs`: Lógica modular para coleta de munição e kits médicos.

&#x20; \* `HelicopteroEvacuacao.cs`: Verificação da eliminação da horda final e transição para a cena de vitória.

&#x20; \* `GameManager.cs`, `MenuController.cs` e `TelaFinalController.cs`: Controle de estado global, pontuação, HUD e fluxo entre cenas.

\* \*\*Efeitos Visuais, Prefabs e Colisões:\*\*

&#x20; \* Prefabs reutilizáveis para `Bala`, `ClaraoDisparo` e `ParticulaSangue` (`Particle System` com \*Texture Sheet Animation\* e materiais URP 2D).

&#x20; \* Bloqueio físico das construções e dos veículos configurado via `Tilemap Collider 2D`, mantendo as estradas e as entradas das casas navegáveis.



