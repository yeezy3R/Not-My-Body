# Lições aprendidas

Erros que já aconteceram neste projeto e como evitá-los. Todos os agentes leem este ficheiro
antes de começar. Acrescenta uma linha por lição, com a data, sem repetir lições existentes.

<!-- Formato: - AAAA-MM-DD: <erro> -> <como evitar> -->
- 2026-12-04: mudar o valor por defeito de um [SerializeField] no código não muda as cenas já criadas -> afinar no Inspector, ou repor o componente na cena (as cenas guardam os valores).
- 2026-12-04: o Unity só corre o Play com a janela em primeiro plano, e o MCP pede confirmação para apagar ficheiros -> testes com o bot (Tools > Not My Body > Auto Play) e a janela do Unity à frente.
- 2026-12-04: vários MonoBehaviours num só ficheiro .cs -> a cena pode perder o script (Créditos ficou vazia). Um ficheiro por componente que vá para uma cena, com o mesmo nome da classe.
- 2026-12-04: arte nova gerada mas o catálogo GameAssets não foi refrescado -> a fase aparece sem fundo nem personagens. Agora o editor refresca sozinho ao abrir/recompilar; confirmar no log "Catálogo: N imagens".
