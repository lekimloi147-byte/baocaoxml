/* Gửi yêu cầu khi mạng chập chờn: yêu cầu được cất trong máy trước, gửi được mới xóa.
   Mỗi yêu cầu có một mã gốc, nên lỡ gửi lại thì máy chủ vẫn chỉ ghi một lần. */
(() => {
  if ('serviceWorker' in navigator) navigator.serviceWorker.register('sw.js').catch(() => {});
  const KHOA = 'yeuCauTrenMay', mau = document.getElementById('mauGui'), o = document.getElementById('trenMay'), bao = document.getElementById('baoMang');
  const doc = () => { try { return JSON.parse(localStorage.getItem(KHOA)) || []; } catch { return []; } };
  const ghi = ds => { try { localStorage.setItem(KHOA, JSON.stringify(ds)); return true; } catch { return false; } };
  const sua = (maGoc, moi) => ghi(doc().map(x => x.maGoc === maGoc ? {...x, ...moi} : x));
  const gio = s => new Date(s).toLocaleString('vi-VN', {hour: '2-digit', minute: '2-digit', day: '2-digit', month: '2-digit'});
  const the = (ten, chu, lop) => { const n = document.createElement(ten); if (chu) n.textContent = chu; if (lop) n.className = lop; return n; };
  const maMoi = () => [...crypto.getRandomValues(new Uint8Array(16))].map(x => x.toString(16).padStart(2, '0')).join('');

  /* Trả về: 'xong', 'sai' (nội dung bị từ chối) hoặc 'cho' (chưa tới được máy chủ) */
  async function gui(x) {
    const dung = new AbortController(), hen = setTimeout(() => dung.abort(), 15000);
    try {
      const b = new URLSearchParams(x.o); b.append('maGoc', x.maGoc); b.append('luc', x.luc);
      const tra = await fetch('NhanYeuCau.ashx', {method: 'POST', headers: {'X-Requested-With': 'fetch'}, body: b, signal: dung.signal});
      const kq = await tra.json();
      if (kq.ok) { sua(x.maGoc, {tt: 'xong', ma: kq.ma, o: [], loi: ''}); return 'xong'; }
      sua(x.maGoc, {tt: kq.cho ? 'cho' : 'sai', loi: kq.loi}); return kq.cho ? 'cho' : 'sai';
    } catch { return 'cho'; }
    finally { clearTimeout(hen); }
  }

  let dang = false;
  async function guiHet() {
    if (dang) return; dang = true;
    try { for (const x of doc().filter(x => x.tt === 'cho')) if (await gui(x) === 'cho') break; } finally { dang = false; ve(); }
  }

  function ve() {
    const ds = doc(), cho = ds.filter(x => x.tt === 'cho').length, luu = document.body.dataset.banLuu;
    bao.replaceChildren();
    if (luu) bao.append(the('span', `Đang mất mạng. Bạn đang xem bản lưu lúc ${gio(luu)}, thông tin có thể đã thay đổi.`));
    if (cho && !o) { const a = the('a', `${cho} yêu cầu đang chờ mạng để gửi`); a.href = 'GuiYeuCau.aspx'; bao.append(a); }
    bao.hidden = !bao.childNodes.length;
    if (!o) return;
    o.replaceChildren(); if (!ds.length) return;
    o.append(the('h2', 'Yêu cầu trên máy này'));
    const ul = the('ul', '', 'tren-may');
    ds.slice().reverse().forEach(x => {
      const li = the('li', '', x.tt), chu = the('div');
      chu.append(the('strong', x.tt === 'xong' ? `${x.ten}: đã gửi, mã ${x.ma}` : x.tt === 'cho' ? `${x.ten}: đang chờ mạng` : `${x.ten}: chưa gửi được`));
      chu.append(the('span', x.tt === 'xong' ? `Viết lúc ${gio(x.luc)}. Dùng mã này cùng số điện thoại để tra cứu.` : x.loi || `Viết lúc ${gio(x.luc)}. Giữ máy còn pin, yêu cầu sẽ tự gửi khi mở lại trang này và có mạng.`));
      li.append(chu);
      if (x.tt === 'cho') { const n = the('button', 'Gửi ngay', 'nut phu'); n.onclick = async () => { n.disabled = true; n.textContent = 'Đang gửi'; await guiHet(); }; li.append(n); }
      if (x.tt === 'sai') { const n = the('button', 'Sửa lại', 'nut phu'); n.onclick = () => { dien(x.o); xoa(x.maGoc); mau.scrollIntoView(); }; li.append(n); }
      if (x.tt === 'xong') { const n = the('button', 'Xóa khỏi máy', 'nut phu'); n.onclick = () => xoa(x.maGoc); li.append(n); }
      ul.append(li);
    });
    o.append(ul);
  }
  const xoa = maGoc => { ghi(doc().filter(x => x.maGoc !== maGoc)); ve(); };
  const dien = cap => {
    mau.reset();
    cap.forEach(([t, v]) => { if (t === 'nhuCau') [...mau.elements.nhuCau].forEach(x => { if (x.value === v) x.checked = true; }); else if (mau.elements[t]) mau.elements[t].value = v; });
  };

  if (mau) {
    const loi = document.getElementById('loiGui'), nut = mau.querySelector('button:not([type=button])');
    const baoLoi = t => { loi.textContent = t; loi.hidden = !t; if (t) loi.scrollIntoView({block: 'center'}); };
    /* Kiểm tra sẵn trong máy, vì lúc mất mạng không hỏi được máy chủ */
    const kiem = f => {
      const n = t => +f.get(t) || 0;
      if (!f.getAll('nhuCau').length) return 'Hãy chọn ít nhất một thứ bạn đang cần.';
      if (!/^0\d{9}$/.test(f.get('sdt').replace(/[\s.]/g, ''))) return 'Số điện thoại phải có 10 chữ số và bắt đầu bằng số 0.';
      if (n('treEm') + n('nguoiGia') > n('soNguoi') || n('nguoiBenh') > n('soNguoi')) return 'Số trẻ em, người già hoặc người bệnh đang nhiều hơn tổng số người.';
      return '';
    };
    mau.addEventListener('submit', async e => {
      const f = new FormData(mau), x = {maGoc: maMoi(), luc: new Date().toISOString(), tt: 'cho', ten: f.get('hoTen').trim(), o: [...f].filter(c => !c[0].startsWith('__'))};
      const sai = kiem(f); if (sai) { e.preventDefault(); baoLoi(sai); return; }
      if (!ghi([...doc(), x])) return;                     // máy không cho lưu: gửi theo cách thường
      e.preventDefault(); baoLoi(''); nut.disabled = true; const cu = nut.textContent; nut.textContent = 'Đang gửi';
      const kq = await gui(x);
      nut.disabled = false; nut.textContent = cu;
      if (kq === 'xong') { location.href = 'TraCuu.aspx?moi=1'; return; }
      if (kq === 'sai') { baoLoi(doc().find(y => y.maGoc === x.maGoc).loi); xoa(x.maGoc); return; }
      mau.reset(); ve(); o.scrollIntoView({block: 'center'});
    });
  }

  addEventListener('online', guiHet); addEventListener('storage', ve);
  document.addEventListener('visibilitychange', () => { if (!document.hidden) guiHet(); });
  setInterval(() => { if (doc().some(x => x.tt === 'cho')) guiHet(); }, 20000);
  ve(); guiHet();
})();
