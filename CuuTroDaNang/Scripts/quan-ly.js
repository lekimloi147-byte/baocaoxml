/* Trang quản lý: gửi thao tác, hộp thoại, tìm kiếm, sắp xếp, phân trang, tin báo */
(() => {
  const mau = document.getElementById('mauChinh');
  let dangGui = false;
  /* Mọi nút thao tác đều đi qua đây: ghi tên việc và mã bản ghi rồi gửi form */
  window.guiViec = (viec, khoa) => {
    if (dangGui) return;
    dangGui = true; hanhDong.value = viec; document.getElementById('khoa').value = khoa || ''; mau.submit();
  };
  mau.addEventListener('submit', e => e.preventDefault());     // bấm Enter trong ô tìm kiếm không gửi form
  addEventListener('pageshow', () => { dangGui = false; });

  /* ---- Tin báo ---- */
  window.baoTin = (chu, den) => {
    const t = document.createElement(den ? 'a' : 'p'); t.textContent = chu; if (den) { t.href = den; t.className = 'moi'; }
    if (khayTin.showPopover) { if (khayTin.matches(':popover-open')) khayTin.hidePopover(); khayTin.showPopover(); }   // luôn nổi trên hộp thoại
    khayTin.append(t); setTimeout(() => { t.classList.add('di'); setTimeout(() => t.remove(), 350); }, den ? 9000 : 4800);
  };

  /* ---- Hộp hỏi lại trước khi làm việc khó hoàn tác ---- */
  let viecCho = null;
  hoiCo.onclick = () => { hopHoi.close(); if (viecCho) guiViec(...viecCho); };
  document.addEventListener('click', e => {
    const n = e.target.closest('button,a'); if (!n) return;
    if (n.hasAttribute('data-dong')) n.closest('dialog').close();
    if (n.dataset.lam) {
      if ("kiem" in n.dataset && ![...mau.elements].every(x => x.reportValidity())) return;
      if (!n.dataset.hoi) { guiViec(n.dataset.lam, n.dataset.khoa); return; }
      viecCho = [n.dataset.lam, n.dataset.khoa]; hoiTieuDe.textContent = n.dataset.hoi; hoiNoiDung.textContent = n.dataset.hoiNd; hoiCo.textContent = n.dataset.hoiCo; hopHoi.showModal();
    }
  });
  document.querySelectorAll('dialog').forEach(d => d.addEventListener('mousedown', e => { if (e.target === d) { const r = d.getBoundingClientRect(); if (e.clientX < r.left || e.clientX > r.right || e.clientY < r.top || e.clientY > r.bottom) d.close(); } }));
  document.querySelectorAll('dialog[data-mo-ngay]').forEach(d => d.showModal());
  if (khayTin.dataset.tin) baoTin(khayTin.dataset.tin);     // sau khi mở hộp thoại, để tin nằm trên cùng

  /* ---- Form thêm và sửa ---- */
  const hop = document.getElementById('hopForm');
  if (hop) {
    const o = () => [...hop.querySelectorAll('[name^=f_]')];
    const mo = (khoa, duLieu, giuLoi) => {
      o().forEach(x => { const t = x.name.slice(2), v = duLieu ? duLieu[t] ?? '' : x.dataset.md ?? ''; if (x.type === 'checkbox') x.checked = v === 'true'; else if (x.tagName === 'SELECT' && !v) x.selectedIndex = 0; else x.value = v; });
      hop.dataset.khoa = khoa; formTieuDe.textContent = khoa ? `Sửa ${hop.dataset.ten} ${khoa}` : `Thêm ${hop.dataset.ten}`;
      if (!giuLoi) hop.querySelector('[data-loi]')?.remove();
      hop.showModal();
    };
    document.addEventListener('click', e => {
      if (e.target.closest('[data-mo-form]')) mo('', null);
      const s = e.target.closest('[data-sua]'); if (s) mo(s.dataset.sua, JSON.parse(s.dataset.banGhi));
      if (e.target.closest('[data-luu]') && o().every(x => x.reportValidity())) guiViec('luu', hop.dataset.khoa);
    });
    hop.addEventListener('keydown', e => { if (e.key === 'Enter' && e.target.tagName === 'INPUT') { e.preventDefault(); hop.querySelector('[data-luu]').click(); } });
    if (hop.dataset.moLai) mo(hop.dataset.khoaCu, JSON.parse(hop.dataset.moLai), true);
  }

  /* ---- Bảng: tìm không dấu, lọc, sắp xếp, phân trang ---- */
  const khongDau = s => s.toLowerCase().normalize('NFD').replace(/[̀-ͯ]/g, '').replace(/đ/g, 'd');
  document.querySelectorAll('[data-bang]').forEach(k => {
    const than = k.querySelector('tbody'), tim = k.querySelector('[data-tim]'), loc = k.querySelector('[data-loc]'), chan = k.querySelector('[data-trang]'), trong = k.querySelector('[data-trong]'), MOI = 10;
    let dong = [...than.rows], trang = 0; const chu = new Map(dong.map(d => [d, khongDau(d.textContent)]));
    const ve = () => {
      const q = khongDau(tim.value.trim()), hop = dong.filter(d => (!q || chu.get(d).includes(q)) && (!loc || !loc.value || d.dataset.locGt === loc.value));
      const so = Math.max(1, Math.ceil(hop.length / MOI)); trang = Math.min(trang, so - 1);
      than.replaceChildren(...hop.slice(trang * MOI, (trang + 1) * MOI)); trong.hidden = hop.length > 0; chan.replaceChildren();
      if (so > 1) { const b = (t, d, tat) => { const n = document.createElement('button'); n.type = 'button'; n.className = 'nut phu nho'; n.textContent = t; n.disabled = tat; n.onclick = () => { trang += d; ve(); }; return n; }; chan.append(b('Trước', -1, !trang), `Trang ${trang + 1} trên ${so}`, b('Sau', 1, trang === so - 1)); }
    };
    tim.oninput = () => { trang = 0; ve(); }; if (loc) loc.onchange = tim.oninput;
    k.querySelectorAll('[data-xep]').forEach(n => n.onclick = () => {
      const cot = n.closest('th').cellIndex, giam = n.dataset.chieu === 'tang'; k.querySelectorAll('[data-xep]').forEach(x => delete x.dataset.chieu); n.dataset.chieu = giam ? 'giam' : 'tang';
      const gt = d => d.cells[cot].dataset.gt ?? d.cells[cot].textContent.trim();
      dong.sort((a, b) => gt(a).localeCompare(gt(b), 'vi', {numeric: true}) * (giam ? -1 : 1)); ve();
    });
    ve();
  });
})();
