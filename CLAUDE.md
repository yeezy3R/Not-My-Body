# Not My Body · site

Site estático de apresentação + wiki do jogo Not My Body (github.com/yeezy3R/Not-My-Body). Sem build, sem dependências, sem área de dev.

- `index.html`: capa (ecrã dividido), ciclo, fases, controlos. `wiki.html` + `js/paginas.js`: páginas da wiki em PT/EN (HTML simples).
- `js/idioma.js`: botão ENG/PT; textos fixos usam `<span data-l="pt|en">`.
- `sprites/`: copiados do repo do jogo (estão em Git LFS lá). Personagens são tiras de 10 frames 24x32.
- Ver localmente: `python3 -m http.server` (os módulos JS não correm em file://).
