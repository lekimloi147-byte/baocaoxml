/* Bản đồ Leaflet. Không có mạng thì giữ nguyên dòng chữ thay thế. */
(async () => {
  const o = document.getElementById('banDo'); if (!o || !window.L) return;
  let d; try { d = await (await fetch(o.dataset.url)).json(); } catch { return; }
  const mau = ['', '#9ad6f5', '#fff0a3', '#ff9f40', '#ff5a4f', '#c08bf0'];
  const an = s => { const x = document.createElement('i'); x.textContent = s; return x.innerHTML; };
  o.replaceChildren(); o.style.display = 'block';
  const m = L.map(o, {scrollWheelZoom: false}).setView([16.05, 108.2], 12);
  L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {maxZoom: 18, attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'}).addTo(m);
  const hinh = (html, r) => L.divIcon({className: '', html, iconSize: [r, r], iconAnchor: [r / 2, r / 2]});
  d.khuVuc.forEach(k => {
    if (k.cap) { const r = 26 + k.cap * 5; L.marker([k.vi, k.kinh], {icon: hinh(`<div class="vung" style="--m:${mau[k.cap]};background:${mau[k.cap]};width:${r}px;height:${r}px">${k.cap}</div>`, r), title: k.ten}).addTo(m).bindPopup(`<strong>${an(k.ten)}</strong><br>Cấp ${k.cap}: ${an(k.tin)}`); }
    if (k.yeuCau) L.marker([k.vi - .006, k.kinh + .009], {icon: hinh(`<div class="so-yc">${k.yeuCau}</div>`, 24), title: 'Yêu cầu chưa xong'}).addTo(m).bindPopup(`<strong>${an(k.ten)}</strong><br>${k.yeuCau} yêu cầu chưa xong`);
  });
  d.diem.forEach(x => { const con = x.sucChua - x.soNguoi; L.marker([x.vi, x.kinh], {icon: hinh(`<div class="ghim ${x.soNguoi / x.sucChua >= .9 ? 'day' : ''}"></div>`, 18), title: x.ten}).addTo(m).bindPopup(`<strong>${an(x.ten)}</strong><br>${an(x.diaChi)}<br>Còn ${con} trên ${x.sucChua} chỗ`); });
  const b = d.khuVuc.filter(k => k.cap || k.yeuCau).map(k => [k.vi, k.kinh]).concat(d.diem.map(x => [x.vi, x.kinh])); if (b.length > 1) m.fitBounds(b, {padding: [34, 34]});
})();
