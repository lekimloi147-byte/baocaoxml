/* ===== Tên đề tài: từng chữ mờ rồi hiện nổi ===== */
(() => {
  let i = 0;
  ten.innerHTML = ['Quản lý cứu trợ', 'và sơ tán thiên tai'].map(d =>
    '<span class="dong" aria-hidden="true">' + d.split(' ').map(c => `<span class="chu" style="--i:${i++}"><span class="nuoc">${c}</span></span>`).join(' ') + '</span>').join('');
})();

/* ===== Cảnh bão ===== */
(() => {
const cv = document.getElementById('canh'), c = cv.getContext('2d');
const TAU = Math.PI * 2, rnd = (a, b) => a + Math.random() * (b - a);
let W, H, S, mobile, troi, troiYen, mua = [], may = [], hat = [], set = null, setKe = 2.2, t = 0;
const giam = matchMedia('(prefers-reduced-motion:reduce)').matches;
/* Trạng thái bão: cap đọc từ XML; B là sức bão hiện tại; yen chạy 0 → 1 sau khi đăng nhập; e là yen đã làm mượt */
const SUC = [0, .22, .45, .72, 1, 1.28];
let cap = 4, nen = 1, B = 1, yen = 0, dangYen = false, e = 0, chat = 1;
const chuot = {x: 0, y: 0, tx: 0, ty: 0};
/* Mỗi lớp lệch theo chuột một khoảng khác nhau để có chiều sâu */
const lop = (d, ve) => { c.save(); c.translate(-chuot.x * d * S, -chuot.y * d * .35 * S); ve(); c.restore(); };

function doiCo() {
  const d = Math.min(devicePixelRatio || 1, chat < 1 ? 1 : 1.5);
  W = innerWidth; H = innerHeight; mobile = W <= 820;
  cv.width = W * d; cv.height = H * d; c.setTransform(d, 0, 0, d, 0, 0);
  S = mobile ? Math.max(.62, Math.min(.85, W / 560)) : Math.max(.7, Math.min(1.7, Math.min(W / 1280, H / 720)));
  troi = c.createLinearGradient(0, 0, 0, H * .66);
  troi.addColorStop(0, '#07121d'); troi.addColorStop(.45, '#17303f'); troi.addColorStop(.8, '#3c5f69'); troi.addColorStop(1, '#7b9a9b');
  troiYen = c.createLinearGradient(0, 0, 0, H * .66);
  troiYen.addColorStop(0, '#1f6f9f'); troiYen.addColorStop(.5, '#63abc6'); troiYen.addColorStop(.85, '#f3d6a4'); troiYen.addColorStop(1, '#ffe9c4');
  mua = Array.from({length: Math.round(Math.min(660, W * H / 2050))}, () => ({x: rnd(-.2, 1.2) * W, y: Math.random() * H, z: rnd(.35, 1)}));
  may = Array.from({length: 11}, (_, i) => ({x: rnd(-.2, 1.1) * W, y: rnd(-.13, .17) * H, s: rnd(.8, 1.5) * S, v: rnd(9, 26), k: i % mayAnh.length}));
}

/* Mây vẽ sẵn thành ảnh để chạy nhẹ */
const mayAnh = [0, 1, 2].map(() => {
  const m = document.createElement('canvas'); m.width = 620; m.height = 250;
  const g = m.getContext('2d');
  for (let i = 0; i < 46; i++) {
    const a = Math.random() * TAU, r = Math.sqrt(Math.random()), x = 310 + Math.cos(a) * r * 215, y = 125 + Math.sin(a) * r * 50, R = rnd(36, 74);
    const l = 20 + (y < 120 ? 20 : 0) + rnd(0, 10), gr = g.createRadialGradient(x, y, 0, x, y, R);
    gr.addColorStop(0, `rgba(${l},${l + 17},${l + 28},.4)`); gr.addColorStop(1, `rgba(${l},${l + 17},${l + 28},0)`);
    g.fillStyle = gr; g.fillRect(x - R, y - R, 2 * R, 2 * R);
  }
  return m;
});

/* Sóng: đỉnh nhọn, đáy rộng như sóng thật */
const nhon = a => (Math.exp(Math.sin(a)) - 1.27) / 1.2;
const LOP = [
  {y: .600, a: 7,  l: 190, v: .7,  m: ['#4d7079', '#2c505c']},
  {y: .640, a: 14, l: 290, v: .85, m: ['#36606b', '#1c414e']},
  {y: .705, a: 25, l: 430, v: 1,   m: ['#25505d', '#123442']},
  {y: .785, a: 36, l: 590, v: 1.1, m: ['#1b4452', '#0b2735']},   // thuyền nằm trên lớp này
  {y: .865, a: 35, l: 520, v: 1.3, m: ['#143946', '#071c28']},
  {y: .965, a: 38, l: 680, v: 1.5, m: ['#0e2d3a', '#04121b']},
];
const dayY = L => H * (mobile ? L.y - .33 : L.y);
function songY(i, x) {
  const L = LOP[i], k = TAU / (L.l * S), p = i * 1.9;
  return dayY(L) - L.a * S * (.26 + .74 * B) * (nhon(k * x + t * L.v + p) + .34 * Math.sin(k * 2.3 * x + t * L.v * 1.7 + p * 2) + .13 * Math.sin(k * 5.1 * x - t * 2.1 + p));
}
const SONG_YEN = [['#8fced6', '#5fb0c0'], ['#66b9c7', '#3a96ac'], ['#46a7ba', '#25819a'], ['#3097ae', '#176c86'], ['#23869f', '#0f5a73'], ['#1a748e', '#0a485e']];
function veSong(i) {
  const L = LOP[i], b = Math.max(5, 8 * S), pts = [], le = Math.ceil(44 * S / b) * b;
  for (let x = -le; x <= W + le; x += b) pts.push([x, songY(i, x)]);
  const g = c.createLinearGradient(0, dayY(L) - L.a * 2 * S, 0, dayY(L) + 130 * S);
  g.addColorStop(0, L.m[0]); g.addColorStop(1, L.m[1]);
  c.beginPath(); c.moveTo(-le, H + 40); pts.forEach(p => c.lineTo(p[0], p[1])); c.lineTo(W + le, H + 40); c.closePath();
  c.fillStyle = g; c.fill();
  if (e > .01) {
    const n = c.createLinearGradient(0, dayY(L) - 20 * S, 0, dayY(L) + 130 * S); n.addColorStop(0, SONG_YEN[i][0]); n.addColorStop(1, SONG_YEN[i][1]);
    c.globalAlpha = e; c.fillStyle = n; c.fill(); c.globalAlpha = 1;
  }
  /* bọt trắng dày lên ở đỉnh sóng */
  c.lineCap = 'round';
  for (let j = 1; j < pts.length; j++) {
    const cao = (dayY(L) - pts[j][1]) / (L.a * S);
    if (cao < .25) continue;
    const m = Math.min(1, (cao - .25) / 1.1);
    c.strokeStyle = `rgba(222,238,240,${m * (.35 + i * .09)})`; c.lineWidth = (.8 + m * (1 + i * .8)) * S;
    c.beginPath(); c.moveTo(pts[j - 1][0], pts[j - 1][1]); c.lineTo(pts[j][0], pts[j][1]); c.stroke();
    if (i > 2 && m > .55 && Math.random() < .016) hat.push({x: pts[j][0], y: pts[j][1], vx: rnd(-190, -60) * S, vy: rnd(-70, -10) * S, r: rnd(.7, 2) * S, d: rnd(.4, .9), m: '222,238,240'});
  }
  /* vân nước trên thân sóng */
  if (i > 1) {
    c.lineWidth = 1.2 * S;
    for (let n = 1; n < 4; n++) {
      c.strokeStyle = `rgba(150,190,198,${.15 - n * .035})`; c.beginPath();
      pts.forEach((p, j) => { const y = p[1] + n * (13 + i * 2) * S + Math.sin(p[0] * .012 + n * 2 + t) * 5 * S; j ? c.lineTo(p[0], y) : c.moveTo(p[0], y); });
      c.stroke();
    }
  }
}

/* Mũi Sơn Trà và hải đăng */
function veNui() {
  const y = dayY(LOP[0]) + 8 * S, w = Math.min(W * .34, 430 * S);
  c.fillStyle = e > .5 ? '#4b7f7c' : '#2b4a55'; c.beginPath(); c.moveTo(-40 * S, y);
  c.lineTo(-40 * S, y - 60 * S); c.quadraticCurveTo(w * .2, y - 98 * S, w * .38, y - 60 * S);
  c.quadraticCurveTo(w * .56, y - 70 * S, w * .72, y - 33 * S); c.quadraticCurveTo(w * .9, y - 24 * S, w, y); c.fill();
  const x = w * .76, dy = y - 31 * S;
  c.fillStyle = '#b9cccd'; c.fillRect(x - 3 * S, dy - 24 * S, 6 * S, 26 * S);
  const q = Math.sin(t * .55), dai = 620 * S * Math.abs(q), h = q < 0 ? -1 : 1;
  const g = c.createRadialGradient(x, dy - 27 * S, 0, x, dy - 27 * S, Math.max(1, dai));
  g.addColorStop(0, `rgba(255,236,186,${.42 * (1 - e)})`); g.addColorStop(1, 'rgba(255,236,186,0)');
  c.fillStyle = g; c.beginPath(); c.moveTo(x, dy - 27 * S); c.lineTo(x + h * dai, dy - 66 * S); c.lineTo(x + h * dai, dy + 8 * S); c.fill();
  c.fillStyle = '#ffeab5'; c.beginPath(); c.arc(x, dy - 27 * S, (3 + 2 * (1 - Math.abs(q))) * S, 0, TAU); c.fill();
}

/* Sét */
function taoTia(x, y, x2, y2, lech) {
  let p = [[x, y], [x2, y2]];
  for (let k = 0; k < 6; k++) { const q = [p[0]]; for (let i = 1; i < p.length; i++) { const a = p[i - 1], b = p[i]; q.push([(a[0] + b[0]) / 2 + rnd(-lech, lech), (a[1] + b[1]) / 2 + rnd(-lech, lech) * .3], b); } p = q; lech *= .54; }
  return p;
}
function taoSet() {
  const x = rnd(.08, mobile ? .92 : .72) * W, y2 = dayY(LOP[0]) - rnd(0, 40) * S;
  const chinh = taoTia(x, H * .04, x + rnd(-130, 130) * S, y2, 72 * S), nhanh = [];
  for (let i = 0; i < 4; i++) { const g = chinh[Math.floor(rnd(.15, .75) * chinh.length)]; nhanh.push(taoTia(g[0], g[1], g[0] + rnd(-150, 150) * S, g[1] + rnd(50, 130) * S, 30 * S)); }
  set = {x, chinh, nhanh, tuoi: 0}; am.sam();
}
const sang = () => !set ? 0 : Math.max(0, 1 - set.tuoi / .75) ** 1.6;
function veSet() {
  const a = sang(); if (!a) return;
  const g = c.createRadialGradient(set.x, H * .1, 0, set.x, H * .1, W * .55);
  g.addColorStop(0, `rgba(196,222,255,${a * .6})`); g.addColorStop(1, 'rgba(150,190,230,0)');
  c.fillStyle = g; c.fillRect(0, 0, W, H);
  const ve = (p, w, m) => { c.beginPath(); p.forEach((q, i) => i ? c.lineTo(q[0], q[1]) : c.moveTo(q[0], q[1])); c.lineWidth = w * S; c.strokeStyle = m; c.stroke(); };
  c.lineJoin = 'round';
  set.nhanh.forEach(n => { ve(n, 5, `rgba(150,190,255,${a * .2})`); ve(n, 1.2, `rgba(235,244,255,${a * .8})`); });
  ve(set.chinh, 16, `rgba(140,180,255,${a * .14})`); ve(set.chinh, 7, `rgba(170,205,255,${a * .3})`); ve(set.chinh, 2.6, `rgba(255,255,255,${a})`);
}

/* ===== Thuyền ===== */
const lan = {x: 0, y: 0, g: 0, vy: 0, s: 1};
const mep = x => { const u = (x + 150) / 325; return (1 - u) ** 2 * -44 + 2 * u * (1 - u) * -16 + u * u * -80; };
const doan = (x1, y1, x2, y2, w, m) => { c.lineWidth = w; c.strokeStyle = m; c.beginPath(); c.moveTo(x1, y1); c.lineTo(x2, y2); c.stroke(); };
const tron = (x, y, r, m) => { c.fillStyle = m; c.beginPath(); c.arc(x, y, r, 0, TAU); c.fill(); };

/* Tay 2 khúc: góc 0 là duỗi xuống, dương là về phía trước (bên phải) */
function tay(x, y, a1, a2, ao, da) {
  const kx = x + Math.sin(a1) * 12, ky = y + Math.cos(a1) * 12, hx = kx + Math.sin(a2) * 12, hy = ky + Math.cos(a2) * 12;
  doan(x, y, kx, ky, 5.6, ao); doan(kx, ky, hx, hy, 4.4, da); tron(hx, hy, 2.9, da); return [hx, hy];
}
function nguoi(x, o) {
  const p = o.p || 0, da = o.da || '#d79a6b', ao = o.ao || '#3d6f8f', k = o.k || 1;
  const giat = Math.abs(Math.sin(t * 5 + p)) * 2.6;
  c.save(); c.translate(x, mep(x) + 9 - giat); c.scale(k * (o.quay || 1), k);
  c.rotate((-lan.g * .75 + Math.sin(t * 2.6 + p) * .09) * (o.quay || 1) + (o.cui || 0));
  doan(-4, 0, -4, -15, 6.5, '#22313b'); doan(4, 0, 4, -15, 6.5, '#22313b');
  const v = Math.sin(t * 9 + p), V = Math.sin(t * 7.3 + p * 2), vui = e > .55; let h;
  if (vui && (o.kieu === 'tat' || o.kieu === 'phao')) o = {...o, kieu: 'vay', cui: 0};   // hết bão: vẫy mừng
  if (o.kieu === 'vay') tay(-8, -35, -2.5 + v * .4, -2.9 + v * .6, ao, da);
  if (o.kieu === 'bam' || o.kieu === 'phao') tay(-7, -35, -.5 + V * .2, -2.4, ao, da);
  /* thân và áo phao */
  c.fillStyle = ao; c.beginPath(); c.roundRect(-9.5, -39, 19, 26, 5); c.fill();
  c.fillStyle = '#ff7a1a'; c.beginPath(); c.roundRect(-10.5, -39, 21, 23, 5); c.fill();
  c.fillStyle = '#e45f07'; c.fillRect(-1, -38, 2, 21);
  c.fillStyle = '#f6f3d2'; c.fillRect(-10.5, -31, 21, 2.8); c.fillRect(-10.5, -23, 21, 2.8);
  doan(-6, -40, 6, -40, 5, '#ff8f3d');
  /* đầu: quay qua quay lại, mắt mở to, miệng kêu cứu */
  const q = Math.sin(t * 2.1 + p * 1.7) * 2;
  c.save(); c.translate(q * .5, -50);
  tron(0, 0, 8, da);
  if (o.toc === 'dai') { c.fillStyle = '#1b1512'; c.beginPath(); c.arc(0, -1, 8.6, Math.PI * .92, TAU * 1.02); c.fill(); c.beginPath(); c.ellipse(-8 - v, 4, 3, 9, .35 + v * .12, 0, TAU); c.fill(); }
  else { c.fillStyle = '#1b1512'; c.beginPath(); c.arc(0, -1.5, 8.3, Math.PI, TAU); c.fill(); }
  if (o.non) { c.fillStyle = '#d9c48d'; c.beginPath(); c.moveTo(-15, -3); c.lineTo(0, -16); c.lineTo(15, -3); c.quadraticCurveTo(0, 1, -15, -3); c.fill(); doan(-7.5, -9.5, 7.5, -9.5, .7, '#a98f55'); }
  tron(-1.2 + q, .4, 1.9, '#fff'); tron(4.2 + q * .7, .4, 1.9, '#fff'); tron(-.9 + q * 1.2, .5, .9, '#111'); tron(4.5 + q * .85, .5, .9, '#111');
  if (vui) { c.strokeStyle = '#5a1a16'; c.lineWidth = 1.5; c.beginPath(); c.arc(1.6 + q * .8, 2.8, 3, .25, Math.PI - .25); c.stroke(); }
  else { c.fillStyle = '#5a1a16'; c.beginPath(); c.ellipse(1.6 + q * .8, 4.7, 2, 1.5 + Math.abs(v) * 1.2, 0, 0, TAU); c.fill(); }
  c.restore();
  /* tay trước */
  if (o.kieu === 'vay') tay(8, -35, 2.5 - V * .4, 2.9 - V * .6, ao, da);
  if (o.kieu === 'bam') tay(7, -35, 1.5, 2.2, ao, da);
  if (o.kieu === 'om') { tay(-7, -35, .5, 1.5, ao, da); tay(7, -35, .6, 1.2 + v * .08, ao, da); }
  if (o.kieu === 'tat') {
    const u = (t * .75 + p) % 1, a = u < .5 ? .3 : .3 + Math.sin((u - .5) * TAU) * 1.5;
    tay(-7, -33, a * .8 + .2, a + .3, ao, da); h = tay(7, -33, a, a + .3, ao, da);
    c.save(); c.translate(h[0], h[1]); c.rotate(-a); c.fillStyle = '#c8d5d8'; c.beginPath(); c.moveTo(-6, 0); c.lineTo(7, 0); c.lineTo(5, 11); c.lineTo(-4, 11); c.fill(); c.restore();
    if (u > .66 && u < .76) { const w = raNgoai(x + (o.quay || 1) * (h[0] + 5), mep(x) + h[1]); for (let i = 0; i < 2; i++) hat.push({x: w[0], y: w[1], vx: rnd(-190, -90) * S, vy: rnd(-150, -60) * S, r: rnd(1, 2.6) * S, d: .8, m: '190,220,228'}); }
  }
  if (o.kieu === 'phao') {
    h = tay(7, -35, 2.55 + v * .28, 2.8 + v * .42, ao, da);
    doan(h[0], h[1] + 2, h[0] + 1, h[1] - 9, 3, '#b32020');
    const R = 46 + Math.sin(t * 23) * 4, g = c.createRadialGradient(h[0] + 1, h[1] - 11, 0, h[0] + 1, h[1] - 11, R);
    g.addColorStop(0, 'rgba(255,205,180,.95)'); g.addColorStop(.12, 'rgba(255,92,60,.6)'); g.addColorStop(1, 'rgba(255,50,30,0)');
    c.fillStyle = g; c.fillRect(h[0] - R, h[1] - 11 - R, 2 * R + 2, 2 * R); tron(h[0] + 1, h[1] - 11, 3, '#fff3e6');
    if (Math.random() < .5) { const w = raNgoai(x + h[0], mep(x) + h[1] - 4); hat.push({x: w[0], y: w[1], vx: rnd(-150, -50) * S, vy: rnd(-60, 10) * S, r: rnd(.8, 1.8) * S, d: .6, m: '255,150,90'}); }
  }
  c.restore();
}
const raNgoai = (x, y) => { const k = lan.s, a = Math.cos(lan.g), b = Math.sin(lan.g); return [lan.x + (x * a - y * b) * k, lan.y + (x * b + y * a) * k]; };

/* Nước trùm lên phần đáy thuyền, kèm viền bọt quanh mạn */
function veMatNuoc() {
  const s = lan.s, ha = 21 * s, p = [], L = LOP[3];
  for (let x = -60 * S; x <= W + 60 * S; x += 8 * S) p.push([x, songY(3, x) + ha]);
  c.beginPath(); c.moveTo(-60 * S, H + 40); p.forEach(q => c.lineTo(q[0], q[1])); c.lineTo(W + 60 * S, H + 40); c.closePath();
  [[L.m, 1 - e], [SONG_YEN[3], e]].forEach(([m, a]) => { if (a < .01) return; const g = c.createLinearGradient(0, dayY(L) - 20 * S, 0, dayY(L) + 130 * S); g.addColorStop(0, m[0]); g.addColorStop(1, m[1]); c.globalAlpha = a * .86; c.fillStyle = g; c.fill(); });
  c.globalAlpha = 1; c.lineWidth = 2.6 * S; c.strokeStyle = 'rgba(226,240,242,.6)'; c.beginPath();
  p.filter(q => q[0] > lan.x - 136 * s && q[0] < lan.x + 138 * s).forEach((q, i) => { const y = q[1] + Math.sin(q[0] * .09 + t * 5) * 1.6 * S; i ? c.lineTo(q[0], y) : c.moveTo(q[0], y); }); c.stroke();
}

/* Bến cảng trượt vào khi trời yên */
const benX = () => W * (mobile ? .8 : .7) + (1 - e) * W * .5;
function veBen() {
  if (e < .01) return;
  const x = benX(), y = dayY(LOP[3]) - 40 * S, k = S;
  for (let i = 0; i < 12; i++) { const a = x + 14 * k + i * 74 * k; c.fillStyle = '#4c3a2c'; c.fillRect(a, y, 11 * k, 130 * k); }
  c.fillStyle = '#8a6a4b'; c.fillRect(x, y - 4 * k, W, 15 * k); c.fillStyle = '#a98560'; c.fillRect(x, y - 8 * k, W, 6 * k);
  /* lều điểm sơ tán */
  const l = x + 74 * k;
  c.fillStyle = '#f4f1e6'; c.beginPath(); c.moveTo(l, y - 8 * k); c.lineTo(l + 10 * k, y - 66 * k); c.lineTo(l + 168 * k, y - 66 * k); c.lineTo(l + 178 * k, y - 8 * k); c.fill();
  c.fillStyle = '#ff7a1a'; c.beginPath(); c.moveTo(l - 4 * k, y - 62 * k); c.lineTo(l + 89 * k, y - 106 * k); c.lineTo(l + 182 * k, y - 62 * k); c.fill();
  c.fillStyle = '#3a4d52'; c.beginPath(); c.moveTo(l + 70 * k, y - 8 * k); c.lineTo(l + 89 * k, y - 42 * k); c.lineTo(l + 108 * k, y - 8 * k); c.fill();
  c.fillStyle = '#17303f'; c.font = `700 ${13 * k}px "Be Vietnam Pro","Segoe UI",sans-serif`; c.textAlign = 'center'; c.fillText('ĐIỂM SƠ TÁN', l + 89 * k, y - 48 * k); c.textAlign = 'left';
  c.fillStyle = '#2c3a40'; c.fillRect(x + 16 * k, y - 22 * k, 10 * k, 15 * k); c.fillRect(x + 12 * k, y - 25 * k, 18 * k, 5 * k);
}

/* Tàu cứu hộ: chạy tới sau vài giây, quay mũi về phía thuyền dân */
const cuu = {x: 0, y: 0, g: 0};
function veCuuHo() {
  let u = Math.max(0, Math.min(1, (t - 5) / 9)); if (!u) return;
  u = 1 - (1 - u) ** 3;
  const k = S * (mobile ? .62 : .84), r = 70 * k, dich = W * (mobile ? .83 : .605);
  let x = W + 150 * k + (dich - W - 150 * k) * u + Math.sin(t * .31) * W * .008;
  x += (W * .14 - x) * e;
  const a = songY(2, x - r), d = songY(2, x + r);
  cuu.x = x; cuu.y = (a + songY(2, x) * 2 + d) / 4 - 12 * k; cuu.g = Math.atan2(d - a, 2 * r) * .8;
  const nhay = Math.sin(t * 8) > 0, sangDen = (1 - e);
  c.save(); c.translate(cuu.x, cuu.y); c.rotate(cuu.g); c.scale(k, k); c.lineCap = 'round';
  doan(22, -70, 22, -122, 3, '#8fa1a6'); doan(12, -108, 32, -108, 2.5, '#8fa1a6');
  c.fillStyle = '#eef2ef'; c.beginPath(); c.moveTo(-34, -24); c.lineTo(-22, -58); c.lineTo(62, -58); c.lineTo(66, -24); c.fill();
  c.beginPath(); c.moveTo(-12, -56); c.lineTo(-4, -82); c.lineTo(42, -82); c.lineTo(46, -56); c.fill();
  c.fillStyle = '#ffd98a'; for (let i = 0; i < 3; i++) c.fillRect(-2 + i * 15, -76, 11, 11);
  c.fillStyle = '#274654'; for (let i = 0; i < 4; i++) c.fillRect(-18 + i * 20, -49, 12, 10);
  /* hai người cứu hộ ở mũi tàu */
  [-62, -84].forEach((m, i) => { const v = Math.sin(t * 5 + i * 2); doan(m, -22, m, -34, 8, '#203845'); doan(m, -36, m, -46, 11, '#ff7a1a'); doan(m - 5, -44, m - 15, -54 + v * 5, 4, '#d4521a'); tron(m, -56, 6, '#d79a6b'); c.fillStyle = '#f2f4ee'; c.beginPath(); c.arc(m, -57, 7, Math.PI, TAU); c.fill(); });
  const than = () => { c.beginPath(); c.moveTo(-138, -48); c.quadraticCurveTo(-50, -20, 112, -26); c.lineTo(106, 30); c.lineTo(-92, 30); c.quadraticCurveTo(-118, 2, -138, -48); c.closePath(); };
  than(); c.fillStyle = '#f5f7f4'; c.fill(); c.save(); c.clip();
  c.fillStyle = '#ff6a13'; c.beginPath(); c.moveTo(-78, -50); c.lineTo(-48, -50); c.lineTo(-66, 34); c.lineTo(-96, 34); c.fill(); c.fillStyle = '#16506f'; c.fillRect(-140, 12, 260, 24); c.restore();
  c.font = '800 19px "Be Vietnam Pro","Segoe UI",sans-serif'; c.fillStyle = '#16506f'; c.fillText('CỨU HỘ', -32, -3);
  /* đèn xanh đỏ, nhấp chậm để không chói */
  [[2, '235,50,50', nhay], [36, '60,130,255', !nhay]].forEach(([m, mau, bat]) => {
    tron(m, -86, 4.5, `rgba(${mau},${bat ? 1 : .35})`);
    if (bat) { const g = c.createRadialGradient(m, -86, 0, m, -86, 46); g.addColorStop(0, `rgba(${mau},.6)`); g.addColorStop(1, `rgba(${mau},0)`); c.fillStyle = g; c.fillRect(m - 46, -132, 92, 92); }
  });
  tron(-8, -88, 4.5, '#fffbe6'); c.restore();
  /* đèn pha rọi vào thuyền dân */
  if (lan.x && sangDen > .02) {
    const dx = cuu.x - 8 * k, dy = cuu.y - 88 * k, tx = lan.x + 20 * S + Math.sin(t * .8) * 34 * S, ty = lan.y - 50 * lan.s, d = Math.hypot(tx - dx, ty - dy) * 1.25, g = c.createRadialGradient(dx, dy, 0, dx, dy, d), goc = Math.atan2(ty - dy, tx - dx), m = .17;
    g.addColorStop(0, `rgba(255,250,222,${.62 * u * sangDen})`); g.addColorStop(1, 'rgba(255,250,222,0)');
    c.fillStyle = g; c.beginPath(); c.moveTo(dx, dy); c.arc(dx, dy, d, goc - m, goc + m); c.fill();
  }
}

function tinhThuyen(dt) {
  const s = S * (mobile ? .88 : 1.22), r = 105 * s; let x = W * (mobile ? .47 : .345) + Math.sin(t * .23) * W * .035;
  x += (benX() - 178 * s - x) * e * e;                      // cập bến khi trời yên
  const a = songY(3, x - r), b = songY(3, x), d = songY(3, x + r), y = (a + b * 2 + d) / 4 + 11 * s;
  const g = Math.atan2(d - a, 2 * r) * 1.1 + Math.sin(t * 1.7) * .035, m = Math.min(1, dt * 7);
  if (!lan.x) { lan.y = y; lan.g = g; }
  const cu = lan.y; lan.x = x; lan.s = s; lan.y += (y - lan.y) * m; lan.g += (g - lan.g) * m;
  lan.vy = dt ? (lan.y - cu) / dt : 0;
  if (lan.vy > 16 * S) { const n = raNgoai(142, 2); for (let i = 0; i < 4; i++) hat.push({x: n[0] + rnd(-12, 12) * S, y: n[1], vx: rnd(-130, 130) * S, vy: rnd(-250, -70) * S, r: rnd(1, 3.4) * S, d: rnd(.5, 1.1), m: '226,240,242'}); }
}
function veThuyen() {
  c.save(); c.translate(lan.x, lan.y); c.rotate(lan.g); c.scale(lan.s, lan.s); c.lineCap = 'round';
  /* cột buồm, dây, cờ */
  doan(14, -20, 14, -196, 5, '#5b4330');
  doan(14, -190, 166, -80, 1, 'rgba(205,215,212,.65)'); doan(14, -190, -146, -46, 1, 'rgba(205,215,212,.65)');
  c.beginPath();
  for (let i = 0; i <= 12; i++) { const x = 12 - i * 3.8, y = -192 + Math.sin(i * .62 - t * 11) * i * .34; i ? c.lineTo(x, y) : c.moveTo(x, y); }
  for (let i = 12; i >= 0; i--) c.lineTo(12 - i * 3.8, -163 + Math.sin(i * .62 - t * 11) * i * .34);
  c.closePath(); c.fillStyle = '#d3222a'; c.fill();
  const sy = -177.5 + Math.sin(6 * .62 - t * 11) * 2; c.fillStyle = '#ffd92e'; c.beginPath();
  for (let i = 0; i < 10; i++) { const r = i % 2 ? 3.3 : 8.4, a = i * Math.PI / 5 - Math.PI / 2; c.lineTo(-11 + Math.cos(a) * r, sy + Math.sin(a) * r); } c.fill();
  /* cabin */
  c.fillStyle = '#d8dfd6'; c.beginPath(); c.moveTo(-96, -20); c.lineTo(-92, -108); c.lineTo(-28, -108); c.lineTo(-22, -20); c.fill();
  c.fillStyle = '#a9b8b4'; c.fillRect(-94, -62, 69, 5);
  c.fillStyle = '#19699b'; c.beginPath(); c.roundRect(-104, -118, 86, 12, 4); c.fill();
  c.fillStyle = '#ffcf73'; c.beginPath(); c.roundRect(-84, -97, 21, 25, 3); c.roundRect(-55, -97, 21, 25, 3); c.fill();
  /* bóng người nhìn ra cửa sổ */
  tron(-73 + Math.sin(t * 3) * 3, -80, 6, '#5d3b22'); c.fillStyle = '#e8660c'; c.fillRect(-81 + Math.sin(t * 3) * 3, -75, 15, 3);
  /* đèn */
  const gl = c.createRadialGradient(20, -150, 0, 20, -150, 62); gl.addColorStop(0, 'rgba(255,226,150,.75)'); gl.addColorStop(1, 'rgba(255,210,120,0)');
  c.fillStyle = gl; c.fillRect(-42, -212, 124, 124); tron(20, -150, 4.4, '#fff3cf');
  /* người dân */
  nguoi(-122, {kieu: 'tat', p: .4, quay: -1, ao: '#54714c', cui: .16});
  nguoi(-5, {kieu: 'bam', p: 1.2, ao: '#8c4b55', toc: 'dai', da: '#e0aa80'});
  nguoi(38, {kieu: 'vay', p: 2.7, ao: '#2f5d86', non: 1});
  nguoi(71, {kieu: 'om', p: 4.1, ao: '#77568a', toc: 'dai', da: '#e2ae86'});
  nguoi(87, {kieu: 'vay', p: 5.3, k: .7, ao: '#c9b23f', da: '#e6b58d'});
  nguoi(124, {kieu: 'phao', p: 3.3, ao: '#3b6d63'});
  /* thân thuyền */
  const than = () => { c.beginPath(); c.moveTo(-150, -44); c.quadraticCurveTo(12.5, -16, 175, -80); c.quadraticCurveTo(152, -8, 112, 36); c.lineTo(-118, 36); c.quadraticCurveTo(-144, 4, -150, -44); c.closePath(); };
  const g = c.createLinearGradient(0, -70, 0, 36); g.addColorStop(0, '#2b86bb'); g.addColorStop(1, '#0f4468');
  than(); c.fillStyle = g; c.fill(); c.save(); c.clip();
  c.fillStyle = '#a92c22'; c.fillRect(-160, 13, 340, 30);
  c.strokeStyle = 'rgba(8,38,58,.45)'; c.lineWidth = 1.4;
  for (let i = 1; i < 4; i++) { c.beginPath(); c.moveTo(-155, -44 + i * 14); c.quadraticCurveTo(12, -16 + i * 12, 178, -80 + i * 17); c.stroke(); }
  c.restore();
  c.lineWidth = 6; c.strokeStyle = '#eef2e6'; c.beginPath(); c.moveTo(-150, -44); c.quadraticCurveTo(12.5, -16, 175, -80); c.stroke();
  c.lineWidth = 2; c.strokeStyle = '#c93a2b'; c.beginPath(); c.moveTo(-149, -39); c.quadraticCurveTo(12.5, -11, 172, -74); c.stroke();
  /* mắt thuyền truyền thống */
  c.save(); c.translate(128, -33); c.rotate(-.36); c.fillStyle = '#fff'; c.beginPath(); c.ellipse(0, 0, 13, 7, 0, 0, TAU); c.fill(); tron(2, 0, 4.6, '#101820'); c.restore();
  /* lốp xe chống va */
  [-92, -36, 22].forEach(x => { const y = mep(x) + 24; doan(x, mep(x), x, y - 8, 1.6, '#d9d2b8'); c.strokeStyle = '#17191b'; c.lineWidth = 5.5; c.beginPath(); c.arc(x + Math.sin(t * 2 + x) * 1.6, y, 8, 0, TAU); c.stroke(); });
  c.font = '700 13px "Be Vietnam Pro","Segoe UI",sans-serif'; c.fillStyle = '#eef2e6'; c.save(); c.translate(48, -5); c.rotate(-.1); c.fillText('ĐNa', 0, 0); c.restore();
  c.restore();
}

function veMay(dt) {
  const a = sang();
  const day = Math.min(1, .3 + .7 * B) * (1 - e * .88);
  may.forEach(m => {
    const w = 620 * m.s, h = 250 * m.s; m.x += m.v * S * dt * -1.6; if (m.x < -w) { m.x = W + rnd(0, 150); }
    c.globalAlpha = day; c.drawImage(mayAnh[m.k], m.x, m.y - h * (.25 + e * .5), w, h);
  });
  c.globalAlpha = 1;
  if (a > .02) { const g = c.createLinearGradient(0, 0, 0, H * .35); g.addColorStop(0, `rgba(180,205,240,${a * .2})`); g.addColorStop(1, 'rgba(180,205,240,0)'); c.fillStyle = g; c.fillRect(0, 0, W, H * .35); }
}
function veMua(dt) {
  const gio = (.36 + .2 * Math.sin(t * .6) + .09 * Math.sin(t * 1.9)) * (.3 + .7 * B), so = Math.round(mua.length * Math.min(1, B / 1.28) * chat);
  if (B < .02) return;
  [[.35, .55, .8, .2], [.55, .8, 1.1, .3], [.8, 1.01, 1.6, .4]].forEach(([z1, z2, w, a]) => {
    c.beginPath();
    for (let i = 0; i < so; i++) { const g = mua[i]; if (g.z < z1 || g.z >= z2) continue;
      const v = 1150 * g.z * S; g.y += v * dt; g.x -= v * gio * dt;
      if (g.y > H + 20) { g.y = rnd(-80, -10); g.x = rnd(0, 1.45) * W; }
      const d = 27 * g.z * S; c.moveTo(g.x, g.y); c.lineTo(g.x + d * gio, g.y - d);
    }
    c.lineWidth = w; c.strokeStyle = `rgba(205,226,234,${a})`; c.stroke();
  });
  /* vệt gió */
  c.lineWidth = 1.4 * S;
  for (let i = 0; i < 6; i++) {
    const u = (t * (.34 + i * .045) + i * .37) % 1, x = W * 1.25 - u * W * 1.7, y = H * (.3 + i * .085) + Math.sin(t + i * 2) * 14, L = (130 + i * 24) * S;
    c.strokeStyle = `rgba(220,236,240,${.2 * Math.min(1, B) * Math.sin(u * Math.PI)})`; c.beginPath(); c.moveTo(x, y); c.bezierCurveTo(x + L * .35, y - 13 * S, x + L * .65, y + 13 * S, x + L, y - 3 * S); c.stroke();
  }
}
function veHat(dt) {
  if (hat.length > 420) hat.splice(0, hat.length - 420);
  hat = hat.filter(h => (h.d -= dt) > 0);
  hat.forEach(h => { h.vy += 330 * S * dt; h.x += h.vx * dt; h.y += h.vy * dt; tron(h.x, h.y, h.r, `rgba(${h.m},${Math.min(.85, h.d * 1.7)})`); });
}

/* Giọt mưa đọng và chảy trên mặt kính khung đăng nhập */
const kinh = (() => {
  const g = giot.getContext('2d'); let w, h, dong = [], chay = [];
  const anh = document.createElement('canvas'); anh.width = anh.height = 32;
  const a = anh.getContext('2d'), r = a.createRadialGradient(16, 19, 2, 16, 16, 14);
  r.addColorStop(0, 'rgba(190,222,232,.10)'); r.addColorStop(.75, 'rgba(190,222,232,.24)'); r.addColorStop(.94, 'rgba(228,243,248,.6)'); r.addColorStop(1, 'rgba(228,243,248,0)');
  a.fillStyle = r; a.fillRect(0, 0, 32, 32); a.fillStyle = 'rgba(255,255,255,.9)'; a.beginPath(); a.ellipse(11, 10, 3, 2, -.7, 0, TAU); a.fill();
  const ve = (q, o) => { g.globalAlpha = o; g.drawImage(anh, q.x - q.r, q.y - q.r * (q.k || 1), q.r * 2, q.r * 2 * (q.k || 1)); };
  return {
    co() { w = dangnhap.clientWidth; h = dangnhap.clientHeight; if (!w) return; giot.width = w; giot.height = h; dong = Array.from({length: 46}, () => ({x: rnd(0, w), y: rnd(0, h), r: rnd(1.2, 4), d: rnd(4, 20)})); chay = []; },
    ve(dt) {
      if (dangnhap.hidden || !w) return;
      g.clearRect(0, 0, w, h); const m = Math.min(1, B);
      if (dong.length < 80 && Math.random() < m * dt * 14) dong.push({x: rnd(0, w), y: rnd(0, h), r: rnd(1.2, 4), d: rnd(6, 22)});
      if (chay.length < 7 && Math.random() < m * dt * 1.5) chay.push({x: rnd(10, w - 10), y: -6, r: rnd(3.4, 5.6), v: 0, n: 0, k: 1.35, vet: 0});
      dong = dong.filter(q => (q.d -= dt) > 0); dong.forEach(q => ve(q, Math.min(1, q.d) * .8));
      chay = chay.filter(q => q.y < h + 12 && q.r > 1.4);
      chay.forEach(q => {
        if ((q.n -= dt) < 0) { q.v = Math.random() < .35 ? rnd(2, 10) : rnd(50, 190); q.n = rnd(.15, .8); }   // lúc dính lúc trượt
        q.y += q.v * dt; q.x += Math.sin(q.y * .05 + q.r) * q.v * dt * .07; q.vet += q.v * dt;
        if (q.vet > 15) { q.vet = 0; dong.push({x: q.x + rnd(-1, 1), y: q.y - 9, r: rnd(.9, 1.9), d: rnd(1.5, 4)}); q.r -= .06; }
        ve(q, 1);
      });
      g.globalAlpha = 1;
    }
  };
})();

/* Âm thanh tự tạo bằng Web Audio, không cần file. Mặc định tắt */
const am = (() => {
  let x, chinh, mu, so, gi, on, bat = false;
  const nguon = (kieu, f, q) => { const s = x.createBufferSource(), l = x.createBiquadFilter(), v = x.createGain(); s.buffer = on; s.loop = true; l.type = kieu; l.frequency.value = f; l.Q.value = q; v.gain.value = 0; s.connect(l).connect(v).connect(chinh); s.start(0, Math.random() * 2); return {l, v}; };
  const dat = (p, v, n = .3) => p.setTargetAtTime(v, x.currentTime, n);
  return {
    doi() {
      bat = !bat;
      if (!x) {
        x = new AudioContext(); on = x.createBuffer(1, x.sampleRate * 4, x.sampleRate); const d = on.getChannelData(0); for (let i = 0; i < d.length; i++) d[i] = Math.random() * 2 - 1;
        chinh = x.createGain(); chinh.gain.value = 0; chinh.connect(x.destination);
        mu = nguon('highpass', 1800, .4); so = nguon('lowpass', 320, .6); gi = nguon('bandpass', 480, 3.5);
      }
      if (bat) x.resume(); dat(chinh.gain, bat ? .55 : 0, .2); return bat;
    },
    nhip() { if (!bat) return; dat(mu.v.gain, .13 * B); dat(so.v.gain, (.12 + .34 * B) * (.6 + .4 * Math.sin(t * .9))); dat(gi.v.gain, .3 * B * (.55 + .45 * Math.sin(t * .6))); dat(gi.l.frequency, 420 + 190 * Math.sin(t * .6)); },
    sam() {
      if (!bat) return;
      const s = x.createBufferSource(), l = x.createBiquadFilter(), v = x.createGain(), n = x.currentTime + rnd(.25, .9);   // ánh sáng tới trước, tiếng tới sau
      s.buffer = on; l.type = 'lowpass'; l.frequency.setValueAtTime(900, n); l.frequency.exponentialRampToValueAtTime(70, n + 2.6);
      v.gain.setValueAtTime(0, n); v.gain.linearRampToValueAtTime(1.3, n + .05); v.gain.exponentialRampToValueAtTime(.35, n + .5); v.gain.linearRampToValueAtTime(.6, n + .8); v.gain.exponentialRampToValueAtTime(.001, n + 3.2);
      s.connect(l).connect(v).connect(chinh); s.start(n, Math.random()); s.stop(n + 3.3);
    },
    nghi(d) { if (x) d ? x.suspend() : bat && x.resume(); }
  };
})();

function veTroi() {
  c.fillStyle = troi; c.fillRect(0, 0, W, H);
  const nhat = (1 - Math.min(1, B)) * .24 * (1 - e); if (nhat > .01) { c.fillStyle = `rgba(150,184,194,${nhat})`; c.fillRect(0, 0, W, H); }
  if (e < .01) return;
  c.globalAlpha = e; c.fillStyle = troiYen; c.fillRect(0, 0, W, H);
  const x = W * (mobile ? .62 : .52), y = H * (mobile ? .4 : .7) - e * H * (mobile ? .14 : .24), R = 340 * S, g = c.createRadialGradient(x, y, 0, x, y, R);
  g.addColorStop(0, 'rgba(255,246,214,.95)'); g.addColorStop(.14, 'rgba(255,232,170,.6)'); g.addColorStop(1, 'rgba(255,222,150,0)');
  c.fillStyle = g; c.fillRect(x - R, y - R, 2 * R, 2 * R); tron(x, y, 34 * S, '#fff6d8'); c.globalAlpha = 1;
}

function khung(dt) {
  t += dt;
  if (dangYen && yen < 1) { yen = Math.min(1, yen + dt / 3); if (yen === 1) hienXong(); }
  e = yen * yen * (3 - 2 * yen); nen += (SUC[cap] - nen) * Math.min(1, dt * 1.6); B = nen * (1 - e);
  chuot.x += (chuot.tx - chuot.x) * Math.min(1, dt * 4); chuot.y += (chuot.ty - chuot.y) * Math.min(1, dt * 4);
  ten.style.translate = `${chuot.x * 7}px ${chuot.y * 4}px`; dangnhap.style.translate = `${chuot.x * -8}px ${chuot.y * -5}px`;
  am.nhip();
  if (set && (set.tuoi += dt) > .75) set = null;
  if ((setKe -= dt) < 0) { if (B > .6) taoSet(); setKe = rnd(3, 6.5) / Math.min(1, Math.max(.5, B)); }      // thưa để không gây chói mắt
  tinhThuyen(dt);
  veTroi(); lop(5, veSet); lop(9, () => veMay(dt)); lop(4, veNui);
  lop(5, () => veSong(0)); lop(8, () => veSong(1)); lop(12, () => { veCuuHo(); veSong(2); });
  lop(18, () => { veSong(3); veBen(); veThuyen(); veMatNuoc(); });
  lop(25, () => { veSong(4); veHat(dt); }); lop(36, () => veSong(5)); veMua(dt); kinh.ve(dt);
  const a = sang(); ten.style.setProperty('--set', a.toFixed(2));   // tên đề tài lóe sáng cùng tia sét
  if (a > .02) { c.fillStyle = `rgba(200,222,250,${a * .1})`; c.fillRect(0, 0, W, H); }
}

/* ===== Cấp cảnh báo: đọc XML bằng XPath, lấy cấp cao nhất còn hiệu lực ===== */
const TEN_CAP = ['', 'thấp', 'trung bình', 'lớn', 'rất lớn', 'thảm họa'], MAU = ['', '#9ad6f5', '#fff0a3', '#ff9f40', '#ff5a4f', '#c08bf0'];
const xml = new DOMParser().parseFromString(dulieu.textContent.trim(), 'application/xml');
function docCanhBao() {
  const q = xml.evaluate("//canhBao[@hieuLuc='true']", xml, null, XPathResult.ORDERED_NODE_SNAPSHOT_TYPE, null); let cao = null;
  for (let i = 0; i < q.snapshotLength; i++) { const n = q.snapshotItem(i), m = {cap: +n.querySelector('capDo').textContent, loai: n.querySelector('loai').textContent, kv: n.querySelector('khuVuc').textContent}; if (!cao || m.cap > cao.cap) cao = m; }
  canhbao.hidden = !cao; if (!cao) { cap = 1; if (!chay) { nen = SUC[1]; khung(0); } return; }   // không có cảnh báo: biển lặng
  cap = cao.cap; document.body.style.setProperty('--mc', MAU[cap]);
  canhbao.lastElementChild.textContent = `${cao.loai} tại ${cao.kv}: rủi ro cấp ${cap} (${TEN_CAP[cap]})`;
  chon.querySelectorAll('button').forEach((b, i) => b.setAttribute('aria-pressed', i + 1 === cap));
  if (!chay) { nen = SUC[cap]; khung(0); }
}
for (let i = 1; i < 6; i++) {
  const b = document.createElement('button'); b.type = 'button'; b.textContent = i; b.setAttribute('aria-label', 'Cấp ' + i); chon.append(b);
  b.onclick = () => { xml.querySelectorAll('canhBao[hieuLuc=true] capDo').forEach((n, j) => n.textContent = j ? Math.min(i, 2) : i); docCanhBao(); if (!xml.querySelector('canhBao')) cap = i; };   // sửa XML rồi đọc lại
}

/* ===== Đăng nhập (kiểm tra thật phải làm ở phía máy chủ) ===== */
let diToi = null;
dangnhap.addEventListener('submit', async s => {
  s.preventDefault();
  if (dangYen || nutVao.disabled) return;
  nutVao.disabled = true; bao.textContent = '';
  let kq;
  try {
    const tra = await fetch(dangnhap.dataset.url, {method: 'POST', headers: {'X-Requested-With': 'fetch'}, body: new URLSearchParams({tenDangNhap: tk.value, matKhau: mk.value, returnUrl: dangnhap.dataset.den})});
    kq = await tra.json();
  } catch { kq = {ok: false, loi: 'Không kết nối được máy chủ. Hãy kiểm tra mạng rồi thử lại.'}; }
  nutVao.disabled = false;
  if (!kq.ok) {
    bao.textContent = kq.loi; mk.select();
    if (!giam && chay) { dangnhap.animate([0, -11, 10, -8, 6, -3, 0].map(x => ({transform: `translateX(${x}px)`})), {duration: 430, easing: 'ease-out'}); if (!set) { taoSet(); setKe = Math.max(setKe, 3); } }
    return;
  }
  diToi = kq.den; dangYen = true; canhbao.style.opacity = 0; document.body.classList.add('binhyen');
  dangnhap.animate([{opacity: 1}, {opacity: 0, transform: 'translateY(20px)'}], {duration: giam ? 1 : 600, fill: 'forwards'}).onfinish = () => { dangnhap.hidden = true; };
  if (!chay) { yen = 1; khung(0); hienXong(); }
});
/* Bão đã tan: báo ngắn rồi vào trang quản lý */
function hienXong() {
  dangnhap.hidden = true; xong.hidden = false;
  setTimeout(() => document.body.classList.add('roi'), giam ? 0 : 900);
  setTimeout(() => { location.href = diToi; }, giam ? 0 : 1350);
}
/* Bấm nút Quay lại của trình duyệt: tải mới để không kẹt ở màn hình đã mờ */
addEventListener('pageshow', p => { if (p.persisted) location.reload(); });
tieng.onclick = () => tieng.textContent = am.doi() ? 'Tắt âm thanh' : 'Bật âm thanh';
if (matchMedia('(hover:hover)').matches && !giam) addEventListener('pointermove', p => { chuot.tx = p.clientX / W * 2 - 1; chuot.ty = p.clientY / H * 2 - 1; });

/* Máy yếu thì tự giảm độ nét và số hạt mưa */
let dem = 0, tong = 0;
function doTocDo(ms) { if (chat < 1 || ms > 200) return; tong += ms; if (++dem === 120) { if (tong / dem > 27) { chat = .6; doiCo(); } dem = tong = 0; } }

let chay = !giam, truoc = 0;
const nhan = () => dung.textContent = chay ? 'Tạm dừng chuyển động' : 'Bật chuyển động';
function lap(n) { if (!chay) return; doTocDo(n - truoc); const that = Math.min(.5, (n - truoc) / 1000 || 0), dt = Math.min(.06, that); truoc = n;
  if (dangYen && yen < 1) yen = Math.min(.999, yen + Math.max(0, that - dt) / 3);   // máy chậm vẫn xong đúng giờ
  khung(dt); requestAnimationFrame(lap); }
dung.onclick = () => { chay = !chay; nhan(); document.body.classList.toggle('yen', !chay); am.nghi(!chay); if (chay) { truoc = performance.now(); requestAnimationFrame(lap); } };
addEventListener('resize', () => { doiCo(); kinh.co(); if (!chay) khung(0); });
doiCo(); kinh.co(); nhan(); docCanhBao(); nen = SUC[cap]; khung(0); requestAnimationFrame(n => { truoc = n; lap(n); });
})();
