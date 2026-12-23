(function () {
    var side = document.getElementById('sidebar');
    var back = document.getElementById('backdrop');
    document.querySelectorAll('[data-toggle-menu]').forEach(function (b) {
        b.addEventListener('click', function () { side.classList.toggle('open'); back.classList.toggle('open'); });
    });
    if (back) back.addEventListener('click', function () { side.classList.remove('open'); back.classList.remove('open'); });

    var path = location.pathname.toLowerCase();
    if (path.slice(-1) === '/') path += 'default.aspx';
    document.querySelectorAll('.side-nav a').forEach(function (a) {
        if (new URL(a.href).pathname.toLowerCase() === path) a.classList.add('active');
    });

    document.addEventListener('click', function (e) {
        var el = e.target.closest('[data-confirm]');
        if (el && !confirm(el.getAttribute('data-confirm'))) { e.preventDefault(); e.stopImmediatePropagation(); }
    }, true);
})();

window.mgResumen = function () {
    var form = document.querySelector('[data-reserva]');
    if (!form) return;
    var horasSel = form.querySelector('[data-horas]');
    var modo = form.querySelectorAll('[data-modo] input');
    var dir = document.getElementById('bloqueDireccion');
    var delivery = parseFloat(form.getAttribute('data-delivery')) || 0;

    function soles(n) { return 'S/ ' + n.toFixed(2); }

    function calc() {
        var horas = parseInt(horasSel.value, 10) || 1;
        var sub = 0, n = 0, lista = [];
        form.querySelectorAll('[data-item]').forEach(function (row) {
            var inp = row.querySelector('input[type=number]');
            var c = parseInt(inp.value, 10) || 0;
            row.classList.toggle('sel', c > 0);
            if (c > 0) {
                var p = parseFloat(row.getAttribute('data-precio'));
                sub += p * c * horas; n += c;
                lista.push(row.getAttribute('data-nombre') + ' x' + c);
            }
        });
        var esDom = false;
        modo.forEach(function (r) { if (r.checked && r.value === 'Domicilio') esDom = true; });
        if (dir) dir.style.display = esDom ? '' : 'none';
        var d = esDom ? delivery : 0;
        document.getElementById('rsEquipos').textContent = n ? lista.join(', ') : 'Ninguno';
        document.getElementById('rsHoras').textContent = horas + (horas === 1 ? ' hora' : ' horas');
        document.getElementById('rsSub').textContent = soles(sub);
        document.getElementById('rsDel').textContent = soles(d);
        document.getElementById('rsTotal').textContent = soles(sub + d);
    }
    form.addEventListener('input', calc);
    form.addEventListener('change', calc);
    calc();
};
