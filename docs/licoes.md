# Lições aprendidas

Erros que já aconteceram neste projeto e como evitá-los. Todos os agentes leem este ficheiro
antes de começar. Acrescenta uma linha por lição, com a data, sem repetir lições existentes.

<!-- Formato: - AAAA-MM-DD: <erro> -> <como evitar> -->
- 2026-12-04: mudar o valor por defeito de um [SerializeField] no código não muda as cenas já criadas -> afinar no Inspector, ou repor o componente na cena (as cenas guardam os valores).
- 2026-12-04: o Unity só corre o Play com a janela em primeiro plano, e o MCP pede confirmação para apagar ficheiros -> testes com o bot (Tools > Not My Body > Auto Play) e a janela do Unity à frente.
