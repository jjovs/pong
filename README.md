# Pong em C# (Windows Forms + POO + Threads)

Trabalho prático de Programação Orientada a Objetos — UNIFESP.

## Como executar

**Windows (Visual Studio 2022):** abra `PongSimples.sln` e pressione **F5**.

**Linux (VS Code + Wine):**
```bash
sudo apt install dotnet-sdk-10.0 wine
dotnet publish PongSimples/PongSimples.csproj -c Release -r win-x64 --self-contained true -o publicar
wine publicar/PongSimples.exe
```
No VS Code basta abrir a pasta e pressionar **Ctrl+Shift+B**.

## Controles
- Jogador 1: **W** (sobe) / **S** (desce)
- Jogador 2: **Seta para cima** / **Seta para baixo**
- Botões: **Iniciar Jogo**, **Pausar Jogo**, **Reiniciar Jogo**
- Vence quem fizer **5 pontos**.

## Classes
| Classe | Responsabilidade |
|---|---|
| `Bola` | posição, velocidade, movimento e inversão de direção |
| `Raquete` | posição e movimento vertical dentro dos limites do campo |
| `Jogador` | nome, pontuação e a raquete associada |
| `Jogo` | regras: colisões, pontos, vencedor, reinício |
| `FormPrincipal` | interface, teclado, botões e a thread do jogo |

## Threads
- A thread `threadJogo` executa `LoopDoJogo()`: atualiza o jogo ~60 vezes por segundo.
- `lock (trava)` impede que as duas threads mexam no jogo ao mesmo tempo.
- `pausado` e `rodando` (`volatile`) controlam pausa e encerramento.
- `BeginInvoke` faz a atualização da tela rodar na thread da interface.
- Ao fechar a janela: `rodando = false` e `Join()` espera a thread terminar.

## Autores
- Natã da Silva Messias de Almeida
- Douglas Vinícius Farias Rosa

## Vídeo
Demonstração: https://youtu.be/IPMyixiNEB8
