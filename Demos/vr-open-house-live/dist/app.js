'use strict';
(() => {
  const $ = (id) => document.getElementById(id);
  const states = {
    ready: { label: 'พร้อมรับผู้ชม', icon: 'check' },
    live: { label: 'กำลังสาธิต', icon: 'play' },
    paused: { label: 'พักชั่วคราว', icon: 'pause' },
  };
  const schedule = [
    { start: 36000, end: 37200, title: 'Smart Room: จากเซนเซอร์สู่ Dashboard', description: 'สัมผัสการทำงานของเซนเซอร์ และดูข้อมูลเปลี่ยนบน Dashboard ไปพร้อมกัน' },
    { start: 37800, end: 39000, title: 'สำรวจคณะผ่าน VR Virtual Tour', description: 'ลองเดินชมคณะผ่านภาพ 360 และเลือกเส้นทางไปยังห้องที่สนใจ' },
    { start: 39600, end: 40800, title: 'รู้จักหุ่นยนต์และระบบควบคุม', description: 'ทำความรู้จักการควบคุมหุ่นยนต์และตัวอย่างงานวิศวกรรม' },
    { start: 41400, end: 42600, title: 'ถาม–ตอบและแนะแนวโปรเจกต์วิศวกรรม', description: 'พูดคุยเรื่องการเรียนและแนวทางพัฒนาโปรเจกต์กับทีมงาน' },
  ];
  let status, online, seconds, changedAt, lastContact, history, toastTimer, sequence;
  const format = (value, withSeconds = false) => {
    const h = String(Math.floor(value / 3600) % 24).padStart(2, '0');
    const m = String(Math.floor(value / 60) % 60).padStart(2, '0');
    const s = String(value % 60).padStart(2, '0');
    return withSeconds ? `${h}:${m}:${s}` : `${h}:${m}`;
  };
  const icon = (name) => `<svg class="icon small" aria-hidden="true"><use href="#i-${name}"/></svg>`;
  function notify(message) {
    clearTimeout(toastTimer);
    $('toast').textContent = message;
    $('toast').classList.add('visible');
    toastTimer = setTimeout(() => $('toast').classList.remove('visible'), 3200);
  }
  function addEvent(label, kind, detail) {
    history.unshift({ id: ++sequence, time: seconds, label, kind, detail });
    history = history.slice(0, 100);
  }
  function reset(showMessage = true) {
    status = 'live'; online = true; seconds = 36720; changedAt = 36000; lastContact = seconds; sequence = 3;
    history = [
      { id: 3, time: 36720, label: 'เชื่อมต่ออุปกรณ์จำลองแล้ว', kind: 'ready', detail: 'เริ่มต้นเดโม · Room 301' },
      { id: 2, time: 36000, label: 'กำลังสาธิต', kind: 'live', detail: 'ข้อมูลตั้งต้น · เจ้าหน้าที่กดแจ้ง' },
      { id: 1, time: 35400, label: 'พร้อมรับผู้ชม', kind: 'ready', detail: 'ข้อมูลตั้งต้น · เจ้าหน้าที่กดแจ้ง' },
    ];
    render();
    if (showMessage) notify('เริ่มเดโมใหม่แล้ว · คืนเวลา 10:12 และสถานะกำลังสาธิต');
  }
  function render() {
    const state = states[status];
    const current = schedule.find((event) => seconds >= event.start && seconds < event.end);
    const next = schedule.find((event) => event.start > seconds);
    const currentTitle = current?.title || 'ช่วงพักตามตารางกิจกรรม';
    $('demo-time').textContent = format(seconds, true);
    $('next-time').innerHTML = next ? `${format(next.start)} <small>น.</small>` : '—';
    $('next-note').textContent = next ? `อีก ${Math.ceil((next.start - seconds) / 60)} นาทีในเวลาเดโม` : 'ไม่มีรอบถัดไปในกำหนดการ';
    $('connection-label').textContent = online ? 'ออนไลน์' : 'ออฟไลน์';
    $('connection-dot').className = `dot ${online ? 'green' : 'gray'}`;
    $('device-note').textContent = online ? 'เชื่อมต่อ 1 / 1 อุปกรณ์' : `ติดต่อล่าสุด ${format(lastContact, true)} (จำลอง)`;
    $('room-status').className = `pill ${online ? status : 'offline'}`;
    $('room-status').innerHTML = `<span class="dot"></span><span>${online ? '' : 'ล่าสุด: '}${state.label}</span>`;
    $('current-activity').textContent = currentTitle;
    $('current-description').textContent = current?.description || 'เลือกดูรอบถัดไปจากตารางด้านล่าง สถานะหน้างานเป็นข้อมูลที่เจ้าหน้าที่แจ้งแยกต่างหาก';
    $('current-time').textContent = current ? `${format(current.start)}–${format(current.end)} น.` : 'ไม่มีรอบในช่วงนี้';
    $('status-updated').textContent = `${format(changedAt, true)} น.`;
    $('offline-warning').hidden = online;
    $('floor-map').style.setProperty('--map-status', online ? ({ ready: '#287b5c', live: '#356d93', paused: '#946a23' })[status] : '#7d868b');
    $('map-status-label').textContent = `Room 301 · ${online ? state.label : 'ข้อมูลขาดการเชื่อมต่อ'}`;
    $('device-status').textContent = online ? state.label : 'ขาดการเชื่อมต่อ';
    $('device-screen-note').textContent = online ? 'ESP32 SIMULATOR · CONNECTED' : 'OFFLINE · LAST STATE SAVED';
    $('device-led').classList.toggle('offline', !online);
    $('connection-toggle').setAttribute('aria-checked', String(online));
    $('connection-helper').textContent = online ? 'ลองปิดเพื่อดูเมื่อข้อมูลขาดหาย' : 'เปิดอีกครั้งเพื่อส่งสถานะจำลอง';
    $('sim-hint').innerHTML = icon('info') + (online ? 'ทุกการเปลี่ยนค่าเดินเวลาเดโม 5 วินาที' : 'เชื่อมต่ออุปกรณ์จำลองก่อนส่งสถานะ');
    document.querySelectorAll('[data-status]').forEach((button) => {
      const selected = button.dataset.status === status;
      button.disabled = !online;
      button.classList.toggle('selected', selected);
      button.setAttribute('aria-pressed', String(selected));
    });
    $('schedule-rows').innerHTML = schedule.map((event) => {
      const active = event === current, upcoming = event === next, ended = seconds >= event.end;
      const text = active ? 'ช่วงเวลานี้' : upcoming ? 'รอบถัดไป' : ended ? 'ผ่านช่วงเวลาแล้ว' : 'ตามกำหนด';
      return `<tr class="${active ? 'schedule-current' : ''}"><td>${format(event.start)}–${format(event.end)}</td><td>${event.title}</td><td><span class="table-tag ${active ? 'current' : upcoming ? 'next' : ''}">${text}</span></td></tr>`;
    }).join('');
    $('history-list').innerHTML = history.map((entry) => `<li class="history-item"><span class="history-point ${entry.kind}"></span><div class="history-copy"><strong>${entry.label}</strong><small>#${String(entry.id).padStart(2, '0')} · ${entry.detail}</small></div><time>${format(entry.time, true)}</time></li>`).join('');
    $('vr-status').className = `pill ${online ? status : 'offline'}`;
    $('vr-status').innerHTML = `<span class="dot"></span>${online ? '' : 'สถานะล่าสุด: '}${state.label}`;
    $('vr-activity').textContent = currentTitle;
    $('vr-next').textContent = next ? `${format(next.start)} น.` : 'ไม่มีรอบถัดไป';
    $('vr-freshness').textContent = online ? `สถานะจำลอง · อัปเดต ${format(changedAt, true)}` : 'อุปกรณ์ออฟไลน์ · ข้อมูลอาจไม่เป็นปัจจุบัน';
  }
  document.querySelectorAll('[data-status]').forEach((button) => button.addEventListener('click', () => {
    if (!online) return;
    const value = button.dataset.status;
    if (!states[value]) return;
    if (status === value) { notify('สถานะนี้ใช้งานอยู่แล้ว'); return; }
    seconds += 5; status = value; changedAt = seconds; lastContact = seconds;
    addEvent(states[value].label, value, 'กดปุ่ม IoT จำลอง · Room 301');
    render(); notify(`อัปเดตข้อมูลจำลองเป็น “${states[value].label}” แล้ว`);
  }));
  $('connection-toggle').addEventListener('click', () => {
    seconds += 5; online = !online;
    if (online) lastContact = seconds;
    addEvent(online ? 'เชื่อมต่ออุปกรณ์จำลองแล้ว' : 'อุปกรณ์จำลองขาดการเชื่อมต่อ', online ? 'ready' : 'offline', 'ทดลองการเชื่อมต่อ · สถานะกิจกรรมเดิมยังอยู่');
    render(); notify(online ? 'กลับมาออนไลน์แล้ว · ส่งสถานะจำลองได้' : 'ออฟไลน์แล้ว · กำลังแสดงสถานะล่าสุดที่ได้รับ');
  });
  $('reset').addEventListener('click', () => reset());
  function showMap() {
    const map = $('floor-map');
    map.scrollIntoView({ behavior: window.matchMedia('(prefers-reduced-motion: reduce)').matches ? 'instant' : 'smooth', block: 'center' });
    map.classList.remove('highlight');
    requestAnimationFrame(() => map.classList.add('highlight'));
  }
  document.querySelectorAll('[data-show-map]').forEach((button) => button.addEventListener('click', showMap));
  const dialog = $('vr-dialog');
  document.querySelectorAll('[data-open-vr]').forEach((button) => button.addEventListener('click', () => { render(); dialog.showModal(); }));
  $('close-vr').addEventListener('click', () => dialog.close());
  dialog.addEventListener('click', (event) => { if (event.target === dialog) { const bounds = dialog.getBoundingClientRect(); if (event.clientX < bounds.left || event.clientX > bounds.right || event.clientY < bounds.top || event.clientY > bounds.bottom) dialog.close(); } });
  $('vr-map').addEventListener('click', () => { dialog.close(); showMap(); });
  document.querySelectorAll('.nav-link').forEach((link) => link.addEventListener('click', () => {
    document.querySelectorAll('.nav-link').forEach((item) => item.classList.toggle('active', item === link));
  }));
  $('export').addEventListener('click', () => {
    const quote = (value) => `"${String(value).replaceAll('"', '""')}"`;
    const rows = [['ประเภทข้อมูล', 'ห้อง', 'วันที่จำลอง', 'เหตุการณ์', 'เวลาเดโม', 'สถานะหรือเหตุการณ์', 'รายละเอียด'], ...history.map((entry) => ['SIMULATED DEMO', 'Room 301 / P04', '2026-11-09', entry.id, format(entry.time, true), entry.label, entry.detail])];
    const csv = '\ufeff' + rows.map((row) => row.map(quote).join(',')).join('\r\n');
    const url = URL.createObjectURL(new Blob([csv], { type: 'text/csv;charset=utf-8' }));
    const link = document.createElement('a'); link.href = url; link.download = 'room301-demo-history.csv'; document.body.append(link); link.click(); link.remove();
    setTimeout(() => URL.revokeObjectURL(url), 1500);
    notify('ดาวน์โหลดประวัติข้อมูลจำลองเป็น CSV แล้ว');
  });
  reset(false);
})();
