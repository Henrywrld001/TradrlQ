:root{
--bg:#0f1724; --panel:#0b1220; --muted:#94a3b8; --accent:#06b6d4; --green:#10b981; --red:#ef4444; --border:rgba(255,255,255,0.06);
}
*{ box - sizing:border - box}
body{margin:0; font - family:Inter, system-ui, Segoe UI, Roboto, Arial; color:#e6eef6}


/* Gradient background for app */
.app - bg{
background: linear - gradient(135deg, #0f1724, #1e3a8a, #2563eb, #7c3aed);
background - size: 300 % 300 %;
animation: gradientShift 12s ease infinite;
    min - height:100vh;
}
@keyframes gradientShift
{
0%{ background - position:0 % 50 %}
50%{ background - position:100 % 50 %}
100%{ background - position:0 % 50 %}
}


/* Auth */
.auth - bg{
display: grid; place - items:center; min - height:100vh; background: linear - gradient(135deg,#0f1724,#1e293b,#06b6d4,#7c3aed);background-size:300% 300%;animation:gradientShift 12s ease infinite;}
.auth - card{ background: var(--panel); border: 1px solid var(--border); padding: 24px; border - radius:14px; box - shadow:0 8px 24px rgba(0,0,0,.4); width: min(420px, 92vw)}
.brand{ display: flex; gap: 12px; align - items:center; flex - direction:column; margin - bottom:10px}
.brand.logo{
    width: 56px; height: 56px; border - radius:14px; display: grid; place - items:center; background: linear - gradient(135deg, var(--accent),#7c3aed);font-weight:800;color:#021022}
.muted{ color: var(--muted)}
.tabs{ display: flex; background: rgba(255, 255, 255, 0.04); border - radius:10px; margin: 10px 0}
.tab{
        flex: 1; padding: 10px 12px; background: transparent; color:#e6eef6;border:0;border-radius:10px;cursor:pointer}
.tab.active{ background: rgba(255, 255, 255, 0.08)}
            label{ display: flex; flex - direction:column; gap: 6px; margin: 8px 0; font - size:14px}
            input,select{
            padding: 10px; border - radius:10px; border: 1px solid var(--border); background: transparent; color:#e6eef6}
.btn{ padding: 10px 12px; border - radius:10px; border: 0; font - weight:700; cursor: pointer}
.btn.primary{
                background: linear - gradient(90deg, var(--accent),#7c3aed);color:#021022;margin-top:10px}
.tiny{ font - size:12px}
.hidden{ display: none}


/* App */
.topbar{ display: flex; align - items:center; justify - content:space - between; padding: 14px 18px; border - bottom:1px solid var(--border); background: rgba(0, 0, 0, 0.2)}
.brand.small{ flex - direction:row}
.logo{
                    width: 40px; height: 40px; border - radius:10px; display: grid; place - items:center; background: linear - gradient(135deg, var(--accent),#7c3aed);font-weight:800;color:#021022}
.account -switch { display:flex;align - items:center;gap:10px}
.chip{
                        background: rgba(255, 255, 255, 0.06); padding: 6px 10px; border - radius:10px; color:#dbe7f3}
.btn.ghost{
                            background: rgba(255, 255, 255, 0.06); color:#e6eef6}
.btn.success{
                                background: linear - gradient(90deg,#10b981,#06b6d4);color:#021022}
.btn.danger{
                                    background: linear - gradient(90deg,#ef4444,#f97316);color:#021022}


.grid{ display: grid; grid - template - columns:320px 1fr 420px; gap: 16px; padding: 16px}
                                        @media(max - width:1100px){.grid{ grid - template - columns:1fr; } }
.card{ background: var(--panel); border: 1px solid var(--border); border - radius:14px; padding: 14px; box - shadow:0 8px 24px rgba(0,0,0,.3)}
.pairs.item{ display: flex; justify - content:space - between; align - items:center; padding: 10px; border - radius:10px; margin: 6px 0; cursor: pointer}
.pairs.item:hover{ background: rgba(255, 255, 255, 0.04)}
.sym{ font - weight:800; font - size:18px}
.chart - wrap{ height: 420px; background: rgba(0, 0, 0, 0.2); border - radius:12px; padding: 8px}
.chart - header{ display: flex; justify - content:space - between