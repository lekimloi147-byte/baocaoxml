/* Giữ bản sao các trang người dân để mở được khi mất mạng.
   Trang quản lý, đăng nhập và tra cứu không bao giờ được lưu lại. */
const KHO = 'cuu-tro-1', CHO = 6000;
const TRANG = ['TrangChu.aspx', 'CanhBao.aspx', 'DiemSoTan.aspx', 'GuiYeuCau.aspx'];
const PHU = ['Content/chung.css', 'Content/nguoi-dan.css', 'Content/bieu-tuong.svg', 'Scripts/chung.js', 'Scripts/cho-gui.js', 'Scripts/ban-do.js'];
const goc = new URL('./', self.location), duong = u => u.pathname.slice(goc.pathname.length);

self.addEventListener('install', e => {
  e.waitUntil(caches.open(KHO).then(k => Promise.all([...TRANG, ...PHU].map(x => lay(new Request(new URL(x, goc), {cache: 'reload'}), k, x).catch(() => {})))).then(() => self.skipWaiting()));
});
self.addEventListener('activate', e => {
  e.waitUntil(caches.keys().then(ds => Promise.all(ds.filter(x => x.startsWith('cuu-tro-') && x !== KHO).map(x => caches.delete(x)))).then(() => self.clients.claim()));
});

/* Lấy từ mạng và cất một bản. Lưu kèm giờ để trang báo cho người xem biết bản này cũ bao lâu. */
async function lay(req, kho, ten) {
  const tra = await fetch(req);
  if (tra.ok && !tra.redirected) {
    const h = new Headers(tra.headers); h.set('X-Luu-Luc', new Date().toISOString());
    await kho.put(new URL(ten, goc).href, new Response(await tra.clone().blob(), {status: 200, headers: h}));
  }
  return tra;
}

self.addEventListener('fetch', e => {
  const u = new URL(e.request.url);
  if (e.request.method !== 'GET' || u.origin !== goc.origin || !u.pathname.startsWith(goc.pathname)) return;
  const ten = duong(u), laTrang = e.request.mode === 'navigate' && TRANG.includes(ten);
  if (!laTrang && !PHU.includes(ten)) return;
  e.respondWith((async () => {
    const kho = await caches.open(KHO);
    // Trang có tham số (ví dụ kết quả tìm điểm sơ tán) không cất, nhưng khi mất mạng thì dùng bản chung
    const mang = u.search ? fetch(e.request) : lay(e.request, kho, ten);
    const cham = new Promise((_, loi) => setTimeout(() => loi(new Error('Mạng quá chậm')), CHO));
    try { return await Promise.race([mang, cham]); }
    catch (x) {
      const cu = await kho.match(new URL(ten, goc).href);
      if (!cu) return mang;
      if (!laTrang) return cu;
      const chu = (await cu.text()).replace('<body', `<body data-ban-luu="${cu.headers.get('X-Luu-Luc')}"`);
      return new Response(chu, {headers: {'Content-Type': 'text/html; charset=utf-8'}});
    }
  })());
});
