// Língua do site (PT/EN). O botão no topo alterna; a escolha fica guardada no browser.
const CHAVE = 'nmb-lingua';
const ouvintes = [];

export const lingua = () => document.documentElement.lang === 'en' ? 'en' : 'pt';
export const t = (pt, en) => lingua() === 'en' ? en : pt;
export const aoMudar = f => ouvintes.push(f);

export function iniciarIdioma(meta) {
  const doBrowser = (navigator.language || 'pt').toLowerCase().startsWith('pt') ? 'pt' : 'en';
  aplicar(localStorage.getItem(CHAVE) || doBrowser, meta);
  const botao = document.getElementById('lang');
  if (botao) botao.onclick = () => {
    const nova = lingua() === 'pt' ? 'en' : 'pt';
    localStorage.setItem(CHAVE, nova);
    aplicar(nova, meta);
    ouvintes.forEach(f => f());
  };
}

function aplicar(l, meta) {
  document.documentElement.lang = l;
  const botao = document.getElementById('lang');
  if (botao) botao.textContent = l === 'pt' ? 'ENG' : 'PT';
  if (meta?.[l]) {
    document.title = meta[l].title;
    document.querySelector('meta[name="description"]')?.setAttribute('content', meta[l].desc);
  }
}
