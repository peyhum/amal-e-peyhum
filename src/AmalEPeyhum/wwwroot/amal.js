// What Blazor cannot do alone: moving the focus, and keys and clicks that work anywhere on the page.
(() => {
  const FIELDS = 'input:not([type=hidden]), select, textarea, button, a[href]';
  const visible = e => e.offsetParent && !e.disabled;
  const last = selector => [...document.querySelectorAll(selector)].filter(e => e.offsetParent || getComputedStyle(e).position === 'fixed').at(-1);
  const openers = [];

  document.addEventListener('click', e => {
    const inside = e.target.closest?.('.pop');
    document.querySelectorAll('[data-menu][aria-expanded=true]').forEach(b => { if (b.parentElement !== inside) b.click(); });
  });

  document.addEventListener('keydown', e => {
    if (e.defaultPrevented || !e.target.closest?.('.amal')) return;
    const overlay = last('.amal-overlay');
    if (e.key === 'Escape') {
      const menu = last('[data-menu][aria-expanded=true]');
      if (menu) { menu.click(); menu.focus(); } else overlay?.querySelector('[data-esc]')?.click();
      return;
    }
    const go = (items, step) => { e.preventDefault(); items[(items.indexOf(document.activeElement) + step + items.length) % items.length]?.focus(); };
    const menu = e.target.closest('.pop')?.querySelector('.amal-menu');
    if (menu && (e.key === 'ArrowDown' || e.key === 'ArrowUp')) {
      const items = [...menu.querySelectorAll('button, a')];
      return go(items, e.key === 'ArrowDown' ? 1 : items.includes(document.activeElement) ? -1 : 0);
    }
    const bar = e.target.closest('.amal-toolbar, .amal-tabs, .amal-section');
    const step = bar && !menu && !e.shiftKey ? (bar.matches('.amal-section') ? { ArrowDown: 1, ArrowUp: -1 } : { ArrowRight: 1, ArrowLeft: -1 })[e.key] : 0;
    if (step) return go([...bar.querySelectorAll('button')].filter(visible), step);
    if (e.key === 'Tab' && overlay) {
      const items = [...overlay.querySelectorAll(FIELDS)].filter(visible), at = items.indexOf(document.activeElement);
      if (e.shiftKey ? at <= 0 : at < 0 || at === items.length - 1) { e.preventDefault(); items.at(e.shiftKey ? -1 : 0)?.focus(); }
    }
  });

  // Firefox drags nothing unless the drag carries something.
  document.addEventListener('dragstart', e => { if (e.target.closest?.('.amal-boardcard')) e.dataTransfer.setData('text/plain', ''); });

  window.amal = {
    opened: el => { openers.push(document.activeElement); const f = [...el.querySelectorAll(FIELDS)].filter(visible); (f.find(e => !e.matches('button, a')) || f[0])?.focus(); },
    closed: () => { const o = openers.pop(); if (o?.isConnected) o.focus(); },
    top: el => { const b = el.querySelector('.body'); if (b) b.scrollTop = 0; },
    focusItem: id => document.querySelector(`.amal-boardcard[data-item="${CSS.escape(id)}"]`)?.focus(),
    small: () => innerWidth < 768,
  };
})();
