/* Dashboard: cứ 10 giây hỏi máy chủ một lần, số nào đổi thì chạy tới số mới */
(() => {
  let moi = bonO.dataset.moi;
  let cu = "";
  /* Số liệu đổi thì lấy lại danh sách ưu tiên và biểu đồ, giữ nguyên bản đồ đang xem */
  async function veLai() {
    const t = new DOMParser().parseFromString(await (await fetch("TongQuan.aspx", {redirect: "error"})).text(), "text/html"), moi = t.querySelectorAll(".hai-phan");
    document.querySelectorAll(".hai-phan").forEach((x, i) => moi[i] && x.replaceChildren(...moi[i].childNodes));
  }
  const so = m => +(m || '').slice(2) || 0;
  async function hoi() {
    if (document.hidden) return;
    try {
      const tra = await fetch('TinhHinh.ashx', {redirect: 'error'}), d = await tra.json();
      document.querySelectorAll('[data-so]').forEach(o => {
        const v = d[o.dataset.so]; if (+(o.dataset.gt ?? o.textContent.replace(/\D/g, '')) === v) return;
        if (o.tagName === 'B') { demSo(o, v); const k = o.closest('.o-so'); k.classList.remove('doi-so'); void k.offsetWidth; k.classList.add('doi-so'); } else { o.textContent = v.toLocaleString("vi-VN"); o.dataset.gt = v; }
      });
      const dau = JSON.stringify(d); if (cu && dau !== cu) veLai(); cu = dau;
      const cho = document.getElementById('soCho'); if (+cho.textContent !== d.choDuyet) { cho.textContent = d.choDuyet; cho.hidden = !d.choDuyet; cho.classList.remove('nay'); void cho.offsetWidth; cho.classList.add('nay'); }
      if (so(d.moiNhat) > so(moi)) { moi = d.moiNhat; baoTin(`Yêu cầu mới ${d.moiNhat}: ${d.tinMoi}. Bấm để xem.`, 'YeuCau.aspx?xem=' + d.moiNhat); }
      lucCapNhat.textContent = 'Lần gần nhất: ' + new Date().toLocaleTimeString('vi-VN') + '.';
    } catch { lucCapNhat.textContent = 'Mất kết nối, đang thử lại.'; }
  }
  setInterval(hoi, 10000); document.addEventListener('visibilitychange', hoi); hoi();
})();
